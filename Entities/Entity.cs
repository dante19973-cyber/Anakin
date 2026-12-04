namespace ConsoleApp3;

/// <summary>
/// Базовий клас для всіх рухомих об'єктів гри (гравець <see cref="Anakin"/> і привиди <see cref="Unlink"/>).
/// Містить спільні дані (позиція, напрямок, вигляд) і спільний рух по лабіринту.
/// Клас абстрактний: створити «просто сутність» не можна, лише одного з її нащадків.
/// </summary>
public abstract class Entity
{
    /// <summary>Поточна позиція.</summary>
    public Pos Position { get; private set; }
    /// <summary>Позиція на початку такту; потрібна, щоб помітити, що гравець і привид помінялись місцями.</summary>
    public Pos PrevPosition { get; private set; }
    /// <summary>Стартова позиція.</summary>
    public Pos StartPosition { get; }
    /// <summary>Напрямок, у якому сутність рухалась востаннє.</summary>
    public Direct CurrentDirection { get; protected set; }
    /// <summary>Символ, яким сутність малюється в символьному режимі.</summary>
    public char Symbol { get; }
    /// <summary>Колір символу в символьному режимі.</summary>
    public ConsoleColor Color { get; }
    /// <summary>Чи бере сутність участь у грі (спійманий привид стає неактивним).</summary>
    public bool IsActive { get; protected set; }
    /// <summary>
    /// Створює сутність на стартовій позиції. Конструктор захищений: його викликають лише нащадки через <c>base(...)</c>.
    /// </summary>
    /// <param name="startPosition">Стартова позиція.</param>
    /// <param name="symbol">Символ для символьного режиму.</param>
    /// <param name="color">Колір символу.</param>
    protected Entity(Pos startPosition, char symbol, ConsoleColor color)
    {
        StartPosition = startPosition;
        Position = startPosition;
        PrevPosition = startPosition;
        Symbol = symbol;
        Color = color;
        CurrentDirection = Direct.None;
        IsActive = true;
    }
    
    /// <summary>Запам'ятовує поточну позицію як позицію на початок такту.</summary>
    public void RememberPosition()
    {
        PrevPosition = Position;
    }
    
    /// <summary>Повертає сутність на стартову позицію.</summary>
    public void ResetToStart()
    {
        Position = StartPosition;
        PrevPosition = StartPosition;
        CurrentDirection = Direct.None;
    }
    
    /// <summary>Чи може сутність зробити крок у заданому напрямку (там немає стіни).</summary>
    /// <param name="map">Лабіринт.</param>
    /// <param name="direction">Напрямок кроку.</param>
    /// <returns>true, якщо крок можливий.</returns>
    protected bool CanMove(GMap map, Direct direction)
    {
        return direction != Direct.None && map.IsWalkable(Position.Move(direction));
    }
    
    /// <summary>Робить один крок у заданому напрямку, якщо шлях вільний.</summary>
    /// <param name="map">Лабіринт.</param>
    /// <param name="direction">Напрямок кроку.</param>
    /// <returns>true, якщо крок зроблено; false, якщо шлях заблоковано.</returns>
    protected bool TryStep(GMap map, Direct direction)
    {
        if (!CanMove(map, direction))
        {
            return false;
        }

        Position = Position.Move(direction);
        CurrentDirection = direction;
        return true;
    }
}
