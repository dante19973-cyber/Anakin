namespace ConsoleApp3;

/// <summary>
/// Розкодоване зображення: ширина, висота й пікселі у форматі RGBA (по 4 байти на піксель:
/// червоний, зелений, синій, прозорість). Піксель (x, y) починається з байта (y * Width + x) * 4.
/// </summary>
public sealed class PngImage
{
    /// <summary>Байти пікселів RGBA.</summary>
    private readonly byte[] rgba;

    /// <summary>Ширина в пікселях.</summary>
    public int Width { get; }

    /// <summary>Висота в пікселях.</summary>
    public int Height { get; }

    /// <summary>Пікселі RGBA тільки для читання.</summary>
    public ReadOnlySpan<byte> Pixels => rgba;

    /// <summary>Створює зображення з готових байтів RGBA.</summary>
    /// <param name="width">Ширина в пікселях.</param>
    /// <param name="height">Висота в пікселях.</param>
    /// <param name="rgba">Байти пікселів RGBA (по 4 на піксель).</param>
    /// <exception cref="InvalidDataException">Якщо розмір масиву не відповідає розмірам зображення.</exception>
    public PngImage(int width, int height, byte[] rgba)
    {
        ArgumentNullException.ThrowIfNull(rgba);

        if (width <= 0 || height <= 0 || rgba.LongLength != (long)width * height * 4)
        {
            throw new InvalidDataException("Image data does not match its size.");
        }

        Width = width;
        Height = height;
        this.rgba = rgba;
    }
}
