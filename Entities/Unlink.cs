namespace ConsoleApp3;
/// <summary>
/// Привид: тікає від гравця. Спосіб вибору напрямку не зашитий у клас, а береться зі стратегії
/// <see cref="IMoveStrategy"/>, яку можна замінити.
/// </summary>
public sealed class Unlink : Entity
{
    /// <summary>Лічильник тактів від останнього кроку (щоб привид рухався повільніше за гравця).</summary>
    private int ticksLastMove;
    /// <summary>Ім'я привида.</summary>
    public string Name { get; }
    /// <summary>Поточна стратегія руху (агрегація: об'єкт приходить ззовні й живе незалежно).</summary>
    public IMoveStrategy MovementStrategy { get; private set; }
    /// <summary>Привид робить крок раз на стільки тактів.</summary>
    public int MoveIntTicks { get; }
    /// <summary>Очки за спіймання цього привида.</summary>
    public int PointsValue { get; }

 
    /// <summary>Створює привида.</summary>
    /// <param name="name">Ім'я.</param>
    /// <param name="startPosition">Стартова позиція.</param>
    /// <param name="color">Колір у символьному режимі.</param>
    /// <param name="moveStrategy">Стратегія вибору напрямку.</param>
    /// <param name="moveIntTicks">Раз на скільки тактів привид робить крок (мінімум 1).</param>
    /// <param name="pointsValue">Очки за його спіймання.</param>
    /// <exception cref="ArgumentNullException">Якщо ім'я чи стратегія не задані.</exception>
    public Unlink(
        string name,
        Pos startPosition,
        ConsoleColor color,
        IMoveStrategy moveStrategy,
        int moveIntTicks,
        int pointsValue)
        : base(startPosition, GConfig.UnlinkSymbol, color)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(moveStrategy);
        
        Name = name;
        MovementStrategy = moveStrategy;
        
        MoveIntTicks = Math.Max(1, moveIntTicks);
        PointsValue = pointsValue;
        ticksLastMove = 0;
    }
    /// <summary>Замінює стратегію руху під час гри.</summary>
    /// <param name="moveStrategy">Нова стратегія.</param>
    public void SetStrategy(IMoveStrategy moveStrategy)
    {
        ArgumentNullException.ThrowIfNull(moveStrategy);
        MovementStrategy = moveStrategy;
    }
    
    /// <summary>Оновлює привида за один такт: чекає свою чергу, питає стратегію про напрямок і робить крок.</summary>
    /// <param name="map">Лабіринт.</param>
    /// <param name="anakinPos">Де зараз гравець (від кого тікати).</param>
    public void Update(GMap map, Pos anakinPos)
    {
        if (!IsActive)
        {
            return;
        }

        ticksLastMove++;

        if (ticksLastMove < MoveIntTicks)
        {
            return;
        }

        ticksLastMove = 0;

        Direct chosen = MovementStrategy.ChooseDirect(map, Position, CurrentDirection, anakinPos);
        TryStep(map, chosen);
    }
    /// <summary>Привида спіймано: він більше не бере участі в грі.</summary>
    public void Kill()
    {
        IsActive = false;
    }
}