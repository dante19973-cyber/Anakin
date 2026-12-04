using System.Globalization;

namespace ConsoleApp3;

/// <summary>
/// Колір у форматі RGB (червоний, зелений, синій; кожна складова 0-255).
/// Це структура: маленьке незмінне значення, яких у спрайті десятки, тому клас був би зайвим навантаженням.
/// </summary>
public readonly struct Rgb : IEquatable<Rgb>
{
    /// <summary>Червона складова.</summary>
    public byte R { get; }

    /// <summary>Зелена складова.</summary>
    public byte G { get; }

    /// <summary>Синя складова.</summary>
    public byte B { get; }

    /// <summary>Створює колір зі складових.</summary>
    /// <param name="r">Червона складова.</param>
    /// <param name="g">Зелена складова.</param>
    /// <param name="b">Синя складова.</param>
    public Rgb(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    /// <summary>
    /// Розбирає колір із тексту виду "#RRGGBB" (наприклад, "#FF8800").
    /// </summary>
    /// <param name="text">Рядок виду «#RRGGBB».</param>
    /// <param name="color">Розібраний колір (якщо розбір вдався).</param>
    /// <returns>true, якщо текст має правильний формат.</returns>
    public static bool TryParse(string? text, out Rgb color)
    {
        color = default;

        if (text is null || text.Length != 7 || text[0] != '#')
        {
            return false;
        }

        // Кожні дві шістнадцяткові цифри - одна складова кольору.
        if (byte.TryParse(text.AsSpan(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r)
            && byte.TryParse(text.AsSpan(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g)
            && byte.TryParse(text.AsSpan(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
        {
            color = new Rgb(r, g, b);
            return true;
        }

        return false;
    }

    /// <summary>Порівняння за значенням.</summary>
    /// <param name="other">Колір, з яким порівнюємо.</param>
    /// <returns>true, якщо всі складові збігаються.</returns>
    public bool Equals(Rgb other) => R == other.R && G == other.G && B == other.B;

    /// <summary>Порівняння з довільним об'єктом.</summary>
    /// <param name="obj">Об'єкт для порівняння.</param>
    /// <returns>true, якщо це такий самий колір.</returns>
    public override bool Equals(object? obj) => obj is Rgb other && Equals(other);

    /// <summary>Хеш-код, узгоджений з <c>Equals</c>.</summary>
    /// <returns>Хеш-код кольору.</returns>
    public override int GetHashCode() => HashCode.Combine(R, G, B);

    /// <summary>Оператор рівності.</summary>
    /// <param name="left">Перший колір.</param>
    /// <param name="right">Другий колір.</param>
    /// <returns>true, якщо кольори однакові.</returns>
    public static bool operator ==(Rgb left, Rgb right) => left.Equals(right);

    /// <summary>Оператор нерівності.</summary>
    /// <param name="left">Перший колір.</param>
    /// <param name="right">Другий колір.</param>
    /// <returns>true, якщо кольори різні.</returns>
    public static bool operator !=(Rgb left, Rgb right) => !left.Equals(right);

    /// <summary>Текстове подання "#RRGGBB" (зворотне до <see cref="TryParse"/>).</summary>
    /// <returns>Рядок виду «#RRGGBB».</returns>
    public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";
}
