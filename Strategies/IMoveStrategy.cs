namespace ConsoleApp3;

/// <summary>
/// Стратегія вибору напрямку для привида («мозок» привида). Нові поведінки додаються новими класами,
/// а клас <see cref="Unlink"/> при цьому не змінюється (принцип відкритості/закритості).
/// </summary>
public interface IMoveStrategy
{
    /// <summary>Обирає напрямок наступного кроку.</summary>
    /// <param name="map">Лабіринт.</param>
    /// <param name="ownPosition">Де зараз привид.</param>
    /// <param name="currentDirection">Куди привид ішов востаннє.</param>
    /// <param name="threatPosition">Де зараз гравець.</param>
    /// <returns>Обраний напрямок або <see cref="Direct.None"/>, якщо йти нікуди.</returns>
    Direct ChooseDirect(GMap map, Pos ownPosition, Direct currentDirection, Pos threatPosition);
}