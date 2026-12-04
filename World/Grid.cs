namespace ConsoleApp3;

/// <summary>
/// Універсальна (узагальнена) двовимірна сітка. Один клас працює з будь-яким типом даних: <c>Grid&lt;CellType&gt;</c> зберігає карту,
/// <c>Grid&lt;int&gt;</c> - відстані при пошуку шляху. Звернення виконується за позицією <see cref="Pos"/>.
/// </summary>
/// <typeparam name="T">Тип значень, що зберігаються в клітинках.</typeparam>
public sealed class Grid<T>
{
    /// <summary>Двовимірний масив значень [рядок, стовпець].</summary>
    private readonly T[,] items;
    
    /// <summary>Кількість рядків.</summary>
    public int Height { get; }
    
    /// <summary>Кількість стовпців.</summary>
    public int Width { get; }

    /// <summary>Створює сітку й заповнює всі клітинки початковим значенням.</summary>
    /// <param name="height">Кількість рядків (більше нуля).</param>
    /// <param name="width">Кількість стовпців (більше нуля).</param>
    /// <param name="initialValue">Значення, яким заповнюється кожна клітинка.</param>
    /// <exception cref="ArgumentOutOfRangeException">Якщо розмір не додатний.</exception>
    public Grid(int height, int width, T initialValue = default!)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);

        Height = height;
        Width = width;
        items = new T[height, width];
        Fill(initialValue);
    }

    /// <summary>
    /// Індексатор: дозволяє писати <c>grid[position]</c> замість <c>grid[position.Row, position.Column]</c>.
    /// </summary>
    /// <param name="position">Позиція клітинки.</param>
    /// <exception cref="ArgumentOutOfRangeException">Якщо позиція за межами сітки.</exception>
    public T this[Pos position]
    {
        get
        {
            EnsureInBounds(position);
            return items[position.Row, position.Column];
        }
        set
        {
            EnsureInBounds(position);
            items[position.Row, position.Column] = value;
        }
    }

    /// <summary>Чи лежить позиція всередині сітки.</summary>
    /// <param name="position">Позиція.</param>
    /// <returns>true, якщо позиція в межах сітки.</returns>
    public bool IsInBounds(Pos position)
    {
        return position.Row >= 0 && position.Row < Height && position.Column >= 0 && position.Column < Width;
    }

    /// <summary>Безпечне читання: за межами сітки повертає запасне значення замість винятку.</summary>
    /// <param name="position">Позиція.</param>
    /// <param name="fallback">Значення для позиції поза сіткою.</param>
    /// <returns>Значення клітинки або запасне значення.</returns>
    public T GetOrDefault(Pos position, T fallback)
    {
        return IsInBounds(position) ? items[position.Row, position.Column] : fallback;
    }

    /// <summary>Заповнює всі клітинки одним значенням.</summary>
    /// <param name="value">Нове значення.</param>
    public void Fill(T value)
    {
        for (int row = 0; row < Height; row++)
        {
            for (int column = 0; column < Width; column++)
            {
                items[row, column] = value;
            }
        }
    }

    /// <summary>Кидає виняток із зрозумілим повідомленням, якщо позиція поза сіткою.</summary>
    private void EnsureInBounds(Pos position)
    {
        if (!IsInBounds(position))
        {
            throw new ArgumentOutOfRangeException(
                nameof(position), $"Position{position} out of zone {Height}x{Width}");
        }
    }
}