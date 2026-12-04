namespace ConsoleApp3;
/// <summary>
/// Координата клітинки лабіринту (рядок і стовпець). Це структура (тип-значення): вона мала, незмінна й створюється постійно.
/// Завдяки <c>Equals</c> і <c>GetHashCode</c> позицію можна використовувати як ключ у <c>Dictionary</c>.
/// </summary>
public readonly struct Pos : IEquatable<Pos>
{
    /// <summary>Номер рядка (зверху вниз, від 0).</summary>
    public int Row { get; }

    /// <summary>Номер стовпця (зліва направо, від 0).</summary>
    public int Column { get; }

    /// <summary>Створює позицію за номером рядка й стовпця.</summary>
    /// <param name="row">Номер рядка.</param>
    /// <param name="column">Номер стовпця.</param>
    public Pos(int row, int column)
    {
        Row = row;
        Column = column;
    }

    /// <summary>
    /// Повертає нову позицію, зсунуту на одну клітинку в заданому напрямку. Саму структуру не змінює, бо вона незмінна.
    /// </summary>
    /// <param name="direction">Напрямок зсуву.</param>
    /// <returns>Зсунута позиція; для <see cref="Direct.None"/> - та сама.</returns>
    public Pos Move(Direct direction)
    {
        return direction switch
        {
            Direct.Up => new Pos(Row - 1, Column),
            Direct.Down => new Pos(Row + 1, Column),
            Direct.Left => new Pos(Row, Column - 1),
            Direct.Right => new Pos(Row, Column + 1),
            _ => this
        };
    }
    /// <summary>Порівняння з іншою позицією за значенням (рядок і стовпець збігаються).</summary>
    /// <param name="other">Позиція, з якою порівнюємо.</param>
    /// <returns>true, якщо позиції однакові.</returns>
    public bool Equals(Pos other) => Row == other.Row && Column == other.Column;

    /// <summary>Порівняння з довільним об'єктом.</summary>
    /// <param name="obj">Об'єкт для порівняння.</param>
    /// <returns>true, якщо це позиція з тими самими координатами.</returns>
    public override bool Equals(object? obj) => obj is Pos other && Equals(other);

    /// <summary>Хеш-код, узгоджений з <c>Equals</c>: однакові позиції дають однаковий хеш (потрібно для словників).</summary>
    /// <returns>Хеш-код позиції.</returns>
    public override int GetHashCode() => HashCode.Combine(Row, Column);

    /// <summary>Оператор рівності.</summary>
    /// <param name="left">Перша позиція.</param>
    /// <param name="right">Друга позиція.</param>
    /// <returns>true, якщо позиції однакові.</returns>
    public static bool operator ==(Pos left, Pos right) => left.Equals(right);

    /// <summary>Оператор нерівності.</summary>
    /// <param name="left">Перша позиція.</param>
    /// <param name="right">Друга позиція.</param>
    /// <returns>true, якщо позиції різні.</returns>
    public static bool operator !=(Pos left, Pos right) => !left.Equals(right);

    /// <summary>Текстове подання для відлагодження, наприклад «(3, 7)».</summary>
    /// <returns>Рядок виду «(рядок, стовпець)».</returns>
    public override string ToString() => $"({Row}, {Column})";
}
