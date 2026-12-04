namespace ConsoleApp3;

/// <summary>Напрямок руху по лабіринту.</summary>
public enum Direct
{
    /// <summary>Стоїть на місці.</summary>
    None,
    /// <summary>Вгору.</summary>
    Up,
    /// <summary>Вниз.</summary>
    Down,
    /// <summary>Вліво.</summary>
    Left,
    /// <summary>Вправо.</summary>
    Right
}
/// <summary>Допоміжні методи для роботи з напрямками.</summary>
public static class DirectExtensions
{
    /// <summary>Усі напрямки, у яких можна рухатись (без <see cref="Direct.None"/>).</summary>
    public static readonly Direct[] MovingDirect =
    {
        Direct.Up, Direct.Down, Direct.Left, Direct.Right
    };

    /// <summary>Повертає протилежний напрямок (вгору - вниз, вліво - вправо).</summary>
    /// <param name="direction">Напрямок, для якого шукаємо протилежний.</param>
    /// <returns>Протилежний напрямок; для <see cref="Direct.None"/> - <see cref="Direct.None"/>.</returns>
    public static Direct Opposite(this Direct direction)
    {
        return direction switch
        {
            Direct.Up => Direct.Down,
            Direct.Down => Direct.Up,
            Direct.Left => Direct.Right,
            Direct.Right => Direct.Left,
            _ => Direct.None
        };
    }
}
