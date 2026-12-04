using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace ConsoleApp3;

/// <summary>
/// Власний декодер PNG (без зовнішніх бібліотек, тому працює і з PublishAot).
/// Підтримує всі кольорові типи (сірий, RGB, палітра, сірий+прозорість, RGBA), глибину 1-16 біт,
/// прозорість tRNS. Чергування рядків (interlace) не підтримується.
/// Формат PNG: підпис файлу, потім блоки (chunks): IHDR (заголовок), PLTE (палітра),
/// tRNS (прозорість), IDAT (стиснуті пікселі), IEND (кінець).
/// </summary>
public static class PngDecoder
{
    /// <summary>Перші 8 байтів будь-якого PNG-файлу.</summary>
    private static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    /// <summary>Захист від "бомб": більше пікселів за цю межу не декодуємо.</summary>
    private const long MaxPixels = 100_000_000;

    /// <summary>Параметри з блоку IHDR.</summary>
    private readonly record struct Header(int Width, int Height, int BitDepth, int ColorType, int Interlace)
    {
        /// <summary>Скільки значень (каналів) у одному пікселі.</summary>
        public int Channels => ColorType switch { 0 => 1, 2 => 3, 3 => 1, 4 => 2, _ => 4 };

        /// <summary>Скільки бітів займає піксель.</summary>
        public int BitsPerPixel => Channels * BitDepth;

        /// <summary>Скільки байтів займає рядок пікселів (без байта фільтра).</summary>
        public int Stride => (int)(((long)Width * BitsPerPixel + 7) / 8);
    }

    /// <summary>
    /// Розкодовує PNG із масиву байтів.
    /// </summary>
    /// <param name="data">Усі байти PNG-файлу.</param>
    /// <returns>Розкодоване зображення в форматі RGBA.</returns>
    /// <exception cref="InvalidDataException">Якщо це не PNG, файл пошкоджений або формат не підтримується.</exception>
    public static PngImage Decode(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Length < Signature.Length || !data.AsSpan(0, Signature.Length).SequenceEqual(Signature))
        {
            throw new InvalidDataException("The file is not a PNG image.");
        }

        Header? header = null;
        byte[]? palette = null;
        byte[]? transparency = null;
        using MemoryStream compressed = new MemoryStream();

        // 1. Читаємо блоки: довжина (4 байти) + тип (4 байти) + дані + контрольна сума (4 байти).
        int position = Signature.Length;
        bool ended = false;

        while (!ended && position + 8 <= data.Length)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(position, 4));
            string type = Encoding.ASCII.GetString(data, position + 4, 4);
            int dataStart = position + 8;

            if (length < 0 || (long)dataStart + length + 4 > data.Length)
            {
                throw new InvalidDataException("The PNG file is truncated.");
            }

            switch (type)
            {
                case "IHDR":
                    header = ParseHeader(data.AsSpan(dataStart, length));
                    break;
                case "PLTE":
                    palette = data.AsSpan(dataStart, length).ToArray();
                    break;
                case "tRNS":
                    transparency = data.AsSpan(dataStart, length).ToArray();
                    break;
                case "IDAT":
                    compressed.Write(data, dataStart, length);
                    break;
                case "IEND":
                    ended = true;
                    break;
            }

            // Контрольну суму (4 байти після даних) пропускаємо: пошкоджені дані виявить розпакування.
            position = dataStart + length + 4;
        }

        if (header is null)
        {
            throw new InvalidDataException("The PNG file has no header (IHDR).");
        }

        if (compressed.Length == 0)
        {
            throw new InvalidDataException("The PNG file has no image data (IDAT).");
        }

        Header h = header.Value;

        // 2. Розпаковуємо: для кожного рядка йде 1 байт фільтра + байти пікселів.
        int rowSize = h.Stride + 1;
        long expectedLong = (long)rowSize * h.Height;

        if (expectedLong > int.MaxValue)
        {
            throw new InvalidDataException("The image is too large.");
        }

        byte[] raw = new byte[expectedLong];
        compressed.Position = 0;

        try
        {
            using ZLibStream inflater = new ZLibStream(compressed, CompressionMode.Decompress);
            inflater.ReadExactly(raw);
        }
        catch (EndOfStreamException)
        {
            throw new InvalidDataException("The PNG image data is incomplete.");
        }

        // 3. Знімаємо фільтри (кожен рядок записано як різниця з сусідніми пікселями).
        Unfilter(raw, h);

        // 4. Перетворюємо будь-який формат пікселів на RGBA.
        byte[] rgba = ToRgba(raw, h, palette, transparency);
        return new PngImage(h.Width, h.Height, rgba);
    }

    /// <summary>Розбирає й перевіряє заголовок IHDR.</summary>
    private static Header ParseHeader(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < 13)
        {
            throw new InvalidDataException("The PNG header is damaged.");
        }

        int width = BinaryPrimitives.ReadInt32BigEndian(bytes.Slice(0, 4));
        int height = BinaryPrimitives.ReadInt32BigEndian(bytes.Slice(4, 4));
        int bitDepth = bytes[8];
        int colorType = bytes[9];
        int compression = bytes[10];
        int filter = bytes[11];
        int interlace = bytes[12];

        if (width <= 0 || height <= 0 || (long)width * height > MaxPixels)
        {
            throw new InvalidDataException($"Unsupported image size {width}x{height}.");
        }

        if (compression != 0 || filter != 0)
        {
            throw new InvalidDataException("Unknown PNG compression or filter method.");
        }

        if (interlace != 0)
        {
            throw new InvalidDataException("Interlaced PNG is not supported. Save the image without interlacing.");
        }

        // Допустимі поєднання кольорового типу й глибини за специфікацією PNG.
        bool valid = colorType switch
        {
            0 => bitDepth is 1 or 2 or 4 or 8 or 16,
            2 => bitDepth is 8 or 16,
            3 => bitDepth is 1 or 2 or 4 or 8,
            4 => bitDepth is 8 or 16,
            6 => bitDepth is 8 or 16,
            _ => false
        };

        if (!valid)
        {
            throw new InvalidDataException($"Unsupported PNG format (color type {colorType}, depth {bitDepth}).");
        }

        return new Header(width, height, bitDepth, colorType, interlace);
    }

    /// <summary>Знімає фільтри PNG (None, Sub, Up, Average, Paeth) прямо в масиві.</summary>
    private static void Unfilter(byte[] raw, Header h)
    {
        int stride = h.Stride;
        int rowSize = stride + 1;

        // Відстань до "лівого сусіда" в байтах: цілий піксель, але не менше одного байта.
        int bpp = Math.Max(1, (h.BitsPerPixel + 7) / 8);

        for (int y = 0; y < h.Height; y++)
        {
            int rowStart = y * rowSize;
            byte filter = raw[rowStart];
            int row = rowStart + 1;
            int prev = y > 0 ? rowStart - stride : -1;   // початок попереднього рядка або -1, якщо його немає

            switch (filter)
            {
                case 0:
                    break;

                case 1:   // Sub: різниця з лівим пікселем
                    for (int i = bpp; i < stride; i++)
                    {
                        raw[row + i] += raw[row + i - bpp];
                    }
                    break;

                case 2:   // Up: різниця з пікселем зверху
                    if (prev >= 0)
                    {
                        for (int i = 0; i < stride; i++)
                        {
                            raw[row + i] += raw[prev + i];
                        }
                    }
                    break;

                case 3:   // Average: різниця із середнім лівого й верхнього
                    for (int i = 0; i < stride; i++)
                    {
                        int left = i >= bpp ? raw[row + i - bpp] : 0;
                        int up = prev >= 0 ? raw[prev + i] : 0;
                        raw[row + i] += (byte)((left + up) / 2);
                    }
                    break;

                case 4:   // Paeth: різниця з найближчим із трьох сусідів
                    for (int i = 0; i < stride; i++)
                    {
                        int left = i >= bpp ? raw[row + i - bpp] : 0;
                        int up = prev >= 0 ? raw[prev + i] : 0;
                        int upLeft = prev >= 0 && i >= bpp ? raw[prev + i - bpp] : 0;
                        raw[row + i] += (byte)Paeth(left, up, upLeft);
                    }
                    break;

                default:
                    throw new InvalidDataException($"Unknown PNG row filter {filter}.");
            }
        }
    }

    /// <summary>Предиктор Paeth: вибирає з лівого, верхнього й лівого верхнього той, що ближче до їхньої суми.</summary>
    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int pa = Math.Abs(p - a);
        int pb = Math.Abs(p - b);
        int pc = Math.Abs(p - c);

        if (pa <= pb && pa <= pc)
        {
            return a;
        }

        return pb <= pc ? b : c;
    }

    /// <summary>Перетворює розфільтровані рядки на RGBA (по 4 байти на піксель).</summary>
    private static byte[] ToRgba(byte[] raw, Header h, byte[]? palette, byte[]? transparency)
    {
        int width = h.Width;
        int stride = h.Stride;
        int rowSize = stride + 1;
        byte[] rgba = new byte[(long)width * h.Height * 4];

        // Найпоширеніший випадок (RGBA, 8 біт) - просто копіюємо рядки.
        if (h.ColorType == 6 && h.BitDepth == 8)
        {
            for (int y = 0; y < h.Height; y++)
            {
                Buffer.BlockCopy(raw, y * rowSize + 1, rgba, y * width * 4, width * 4);
            }

            return rgba;
        }

        if (h.ColorType == 3 && palette is null)
        {
            throw new InvalidDataException("The PNG file has no palette (PLTE).");
        }

        // Колір, який у файлі оголошено прозорим (tRNS для сірого та RGB).
        int[]? key = ReadColorKey(h, transparency);

        for (int y = 0; y < h.Height; y++)
        {
            ReadOnlySpan<byte> row = raw.AsSpan(y * rowSize + 1, stride);

            for (int x = 0; x < width; x++)
            {
                int offset = (y * width + x) * 4;

                switch (h.ColorType)
                {
                    case 0:   // сірий
                    {
                        int v = Sample(row, x, h.BitDepth);
                        byte g = Scale(v, h.BitDepth);
                        rgba[offset] = g;
                        rgba[offset + 1] = g;
                        rgba[offset + 2] = g;
                        rgba[offset + 3] = key is not null && v == key[0] ? (byte)0 : (byte)255;
                        break;
                    }

                    case 2:   // RGB
                    {
                        int r = Sample(row, x * 3, h.BitDepth);
                        int g = Sample(row, x * 3 + 1, h.BitDepth);
                        int b = Sample(row, x * 3 + 2, h.BitDepth);
                        rgba[offset] = Scale(r, h.BitDepth);
                        rgba[offset + 1] = Scale(g, h.BitDepth);
                        rgba[offset + 2] = Scale(b, h.BitDepth);
                        rgba[offset + 3] = key is not null && r == key[0] && g == key[1] && b == key[2] ? (byte)0 : (byte)255;
                        break;
                    }

                    case 3:   // палітра
                    {
                        int index = Sample(row, x, h.BitDepth);

                        if (index * 3 + 2 >= palette!.Length)
                        {
                            throw new InvalidDataException("A pixel refers to a missing palette color.");
                        }

                        rgba[offset] = palette[index * 3];
                        rgba[offset + 1] = palette[index * 3 + 1];
                        rgba[offset + 2] = palette[index * 3 + 2];
                        rgba[offset + 3] = transparency is not null && index < transparency.Length ? transparency[index] : (byte)255;
                        break;
                    }

                    case 4:   // сірий + прозорість
                    {
                        byte g = Scale(Sample(row, x * 2, h.BitDepth), h.BitDepth);
                        rgba[offset] = g;
                        rgba[offset + 1] = g;
                        rgba[offset + 2] = g;
                        rgba[offset + 3] = Scale(Sample(row, x * 2 + 1, h.BitDepth), h.BitDepth);
                        break;
                    }

                    default:  // 6: RGBA (16 біт)
                    {
                        rgba[offset] = Scale(Sample(row, x * 4, h.BitDepth), h.BitDepth);
                        rgba[offset + 1] = Scale(Sample(row, x * 4 + 1, h.BitDepth), h.BitDepth);
                        rgba[offset + 2] = Scale(Sample(row, x * 4 + 2, h.BitDepth), h.BitDepth);
                        rgba[offset + 3] = Scale(Sample(row, x * 4 + 3, h.BitDepth), h.BitDepth);
                        break;
                    }
                }
            }
        }

        return rgba;
    }

    /// <summary>Читає "прозорий колір" з tRNS для сірого (1 значення) та RGB (3 значення).</summary>
    private static int[]? ReadColorKey(Header h, byte[]? transparency)
    {
        if (transparency is null)
        {
            return null;
        }

        if (h.ColorType == 0 && transparency.Length >= 2)
        {
            return new int[] { BinaryPrimitives.ReadUInt16BigEndian(transparency) };
        }

        if (h.ColorType == 2 && transparency.Length >= 6)
        {
            return new[]
            {
                (int)BinaryPrimitives.ReadUInt16BigEndian(transparency.AsSpan(0, 2)),
                (int)BinaryPrimitives.ReadUInt16BigEndian(transparency.AsSpan(2, 2)),
                (int)BinaryPrimitives.ReadUInt16BigEndian(transparency.AsSpan(4, 2))
            };
        }

        return null;
    }

    /// <summary>Читає значення з номером index із рядка. Підтримує глибину 1, 2, 4, 8 і 16 біт.</summary>
    private static int Sample(ReadOnlySpan<byte> row, int index, int bitDepth)
    {
        switch (bitDepth)
        {
            case 8:
                return row[index];

            case 16:
                return (row[index * 2] << 8) | row[index * 2 + 1];

            default:
            {
                // Кілька значень в одному байті (старші біти - лівіші пікселі).
                int bitOffset = index * bitDepth;
                int shift = 8 - bitDepth - (bitOffset % 8);
                return (row[bitOffset / 8] >> shift) & ((1 << bitDepth) - 1);
            }
        }
    }

    /// <summary>Приводить значення будь-якої глибини до діапазону 0-255.</summary>
    private static byte Scale(int value, int bitDepth)
    {
        return bitDepth switch
        {
            8 => (byte)value,
            16 => (byte)(value >> 8),
            _ => (byte)(value * 255 / ((1 << bitDepth) - 1))
        };
    }
}
