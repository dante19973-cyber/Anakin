namespace ConsoleApp3;

/// <summary>
/// Готовий до малювання спрайт: двовимірна сітка кольорів, де null означає прозорий піксель.
/// Створюється з <see cref="SpriteData"/> (десеріалізація) і може бути перетворений назад (серіалізація).
/// </summary>
public sealed class Sprite
{
    /// <summary>Пікселі [рядок, стовпець]; null - прозорий піксель.</summary>
    private readonly Rgb?[,] pixels;

    /// <summary>Назва спрайта.</summary>
    public string Name { get; }

    /// <summary>Ширина в пікселях.</summary>
    public int Width { get; }

    /// <summary>Висота в пікселях.</summary>
    public int Height { get; }

    /// <summary>
    /// Створює спрайт із готової сітки пікселів.
    /// </summary>
    /// <param name="name">Назва спрайта.</param>
    /// <param name="pixels">Сітка кольорів [рядок, стовпець]; null - прозорий піксель.</param>
    /// <exception cref="InvalidDataException">Якщо розміри некоректні.</exception>
    public Sprite(string name, Rgb?[,] pixels)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(pixels);

        int height = pixels.GetLength(0);
        int width = pixels.GetLength(1);

        if (name.Length == 0)
        {
            throw new InvalidDataException("Sprite has no name.");
        }

        // Один символ консолі містить 2x2 під-пікселі, тож і ширина, і висота мають бути парними.
        if (width <= 0 || height <= 0 || width % 2 != 0 || height % 2 != 0)
        {
            throw new InvalidDataException($"Sprite '{name}' has invalid size {width}x{height} (width and height must be even).");
        }

        Name = name;
        Width = width;
        Height = height;
        this.pixels = pixels;
    }

    /// <summary>Повертає піксель або null (прозорий / поза межами).</summary>
    /// <param name="x">Номер стовпця.</param>
    /// <param name="y">Номер рядка.</param>
    /// <returns>Колір або null (прозорий піксель чи координати поза спрайтом).</returns>
    public Rgb? GetPixel(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        return pixels[y, x];
    }

    /// <summary>
    /// Десеріалізація: будує спрайт із даних JSON, перевіряючи кожен піксель.
    /// </summary>
    /// <param name="data">Дані, прочитані з JSON.</param>
    /// <returns>Перевірений спрайт.</returns>
    /// <exception cref="InvalidDataException">Якщо дані пошкоджені.</exception>
    public static Sprite FromData(SpriteData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Width <= 0 || data.Height <= 0 || data.Rows.Length != data.Height)
        {
            throw new InvalidDataException(
                $"Sprite '{data.Name}': expected {data.Height} rows, found {data.Rows.Length}.");
        }

        Rgb?[,] pixels = new Rgb?[data.Height, data.Width];

        for (int y = 0; y < data.Height; y++)
        {
            string[] tokens = data.Rows[y].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length != data.Width)
            {
                throw new InvalidDataException(
                    $"Sprite '{data.Name}', row {y + 1}: expected {data.Width} pixels, found {tokens.Length}.");
            }

            for (int x = 0; x < data.Width; x++)
            {
                if (tokens[x] == "-")
                {
                    pixels[y, x] = null;
                }
                else if (Rgb.TryParse(tokens[x], out Rgb color))
                {
                    pixels[y, x] = color;
                }
                else
                {
                    throw new InvalidDataException(
                        $"Sprite '{data.Name}', row {y + 1}, pixel {x + 1}: '{tokens[x]}' is not a color like #RRGGBB.");
                }
            }
        }

        return new Sprite(data.Name, pixels);
    }

    /// <summary>Серіалізація: перетворює спрайт назад у дані для запису в JSON.</summary>
    /// <returns>Дані для запису в JSON.</returns>
    public SpriteData ToData()
    {
        string[] rows = Enumerable.Range(0, Height)
            .Select(y => string.Join(' ', Enumerable.Range(0, Width)
                .Select(x => pixels[y, x]?.ToString() ?? "-")))
            .ToArray();

        return new SpriteData { Name = Name, Width = Width, Height = Height, Rows = rows };
    }
}
