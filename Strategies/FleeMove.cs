namespace ConsoleApp3;
/// <summary>
/// Стратегія втечі: привид намагається опинитись якомога далі від гравця (за довжиною шляху лабіринтом, а не по прямій)
/// і віддає перевагу клітинкам із запасними виходами, щоб не потрапляти в глухі кути. Трохи випадковості робить поведінку менш передбачуваною.
/// </summary>
public sealed class FleeMove: IMoveStrategy
{
    /// <summary>Ймовірність випадкового кроку замість розумного (0.0 - 1.0).</summary>
    private const double DefRandomMoveC = 0.10;
    /// <summary>Вага відстані до гравця в оцінці клітинки.</summary>
    private const double DistWeight = 10.0;
    /// <summary>Вага кількості виходів із клітинки (чим більше виходів, тим важче загнати в кут).</summary>
    private const double ExitWeight = 3.0;
    /// <summary>Невеликий бонус за продовження руху прямо (менше «тремтіння» на місці).</summary>
    private const double MomentumB = 1.0;
    /// <summary>Генератор випадкових чисел.</summary>
    private readonly Random random;
    /// <summary>Ймовірність випадкового кроку (обмежена діапазоном 0-1).</summary>
    private readonly double randomMoveChance;
    /// <summary>Створює стратегію зі стандартними налаштуваннями.</summary>
    public FleeMove()
        : this(new Random(), DefRandomMoveC)
    {
    }
    /// <summary>
    /// Створює стратегію із власним генератором і ймовірністю випадкового кроку (зручно для тестів із фіксованим зерном).
    /// </summary>
    /// <param name="random">Генератор випадкових чисел.</param>
    /// <param name="randomMoveChance">Ймовірність випадкового кроку (0-1).</param>
    /// <exception cref="ArgumentNullException">Якщо генератор не заданий.</exception>
    public FleeMove(Random random, double randomMoveChance)
    {
        ArgumentNullException.ThrowIfNull(random);
        
        this.random = random;
        this.randomMoveChance = Math.Clamp(randomMoveChance, 0.0, 1.0);
    }
    /// <inheritdoc />
    public Direct ChooseDirect(GMap map, Pos ownPosition, Direct currentDirection, Pos threatPosition)
    {
        List<Direct> options = DirectExtensions.MovingDirect
            .Where(direction => map.IsWalkable(ownPosition.Move(direction))).ToList();
        
        if (options.Count == 0)
        {
            return Direct.None;
        }

        if (random.NextDouble() < randomMoveChance)
        {
            return options.PickRandom(random);
        }

        Grid<int> distancesFromThreat = map.CalculateDistancesFrom(threatPosition);

        return options.MaxBy(direction =>
            ScoreDirection(map, distancesFromThreat, ownPosition, direction, currentDirection));
    }

    /// <summary>
    /// Оцінює один варіант кроку: чим більша оцінка, тим кращий напрямок для втечі (далі від гравця, більше виходів, трохи випадковості).
    /// </summary>
    private double ScoreDirection(
        GMap map,
        Grid<int> distancesFromThreat,
        Pos ownPosition,
        Direct direction,
        Direct currentDirection)
    {
        Pos next = ownPosition.Move(direction);
        return distancesFromThreat[next] * DistWeight +
               map.CountWalkableNeighbors(next) * ExitWeight +
               (direction == currentDirection ? MomentumB : 0.0) +
               random.NextDouble();
    }
}
