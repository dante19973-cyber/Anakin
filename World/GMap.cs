namespace ConsoleApp3;

/// <summary>
/// Лабіринт: сітка клітинок (стіни та проходи) і стартові позиції гравця та привидів.
/// Клас відповідає лише за карту: він нічого не знає про малювання чи правила гри.
/// </summary>
public sealed class GMap
{
    /// <summary>Символ стіни в текстовому описі рівня.</summary>
    private const char WallChar = '#';
    /// <summary>Символ старту гравця в текстовому описі рівня.</summary>
    private const char PlayerSpawnChar = 'A';
    /// <summary>Символ старту привида в текстовому описі рівня.</summary>
    private const char UnlinkSpawnChar = 'U';
    /// <summary>Сітка клітинок (композиція: належить лише цій карті).</summary>
    private readonly Grid<CellType> cells;
    /// <summary>Стартові позиції привидів.</summary>
    private readonly List<Pos> unlinkSpawns = new();
    /// <summary>Кількість стовпців.</summary>
    public int Width { get; }
    /// <summary>Кількість рядків.</summary>
    public int Height { get; }
    /// <summary>Назва лабіринту.</summary>
    public string LevelName { get; }
    /// <summary>Стартова позиція гравця.</summary>
    public Pos PlayerSpawn { get; }
    /// <summary>Стартові позиції привидів (тільки для читання).</summary>
    public IReadOnlyList<Pos> UnlinkSpawns => unlinkSpawns;
    /// <summary>Створює лабіринт із текстового опису: «#» - стіна, пробіл - прохід, «A» - гравець, «U» - привид.</summary>
    /// <param name="levelName">Назва лабіринту.</param>
    /// <param name="lines">Рядки карти; усі однакової довжини.</param>
    /// <exception cref="InvalidDataException">Якщо опис карти некоректний (порожній, невідомий символ, немає гравця чи привидів, недосяжні клітинки).</exception>
    public GMap(string levelName, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(levelName);
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count == 0 || lines[0].Length == 0)
        {
            throw new InvalidDataException("The maze layout is empty.");
        }
        LevelName = levelName;
        Height = lines.Count;
        Width = lines[0].Length;
        cells = new Grid<CellType>(Height,Width,CellType.Empty);
        bool playerFound = false;
        Pos playerSpawn = new Pos(0, 0);

        for (int row = 0; row < Height; row++)
        {
            string line = lines[row];
            if (line.Length != Width)
            {
                throw new InvalidDataException($"Row {row + 1} has length {line.Length}, expected {Width}.");
            }
            for (int column = 0; column < Width; column++)
            {
                char symbol = line[column];
                Pos current = new Pos(row, column);

                switch (symbol)
                {
                    case WallChar:
                        cells[current] = CellType.Wall;
                        break;

                    case ' ':
                        cells[current] = CellType.Empty;
                        break;

                    case PlayerSpawnChar:
                        if (playerFound)
                        {
                            throw new InvalidDataException("The maze has more than one player position ('A').");
                        }
                        playerFound = true;
                        playerSpawn = current;
                        cells[current] = CellType.Empty;
                        break;

                    case UnlinkSpawnChar:
                        unlinkSpawns.Add(current);
                        cells[current] = CellType.Empty;
                        break;

                    default:
                        throw new InvalidDataException($"Unknown symbol '{symbol}' (row {row + 1}, column {column + 1}).");
                }
            }
        }

        if (!playerFound)
        {
            throw new InvalidDataException("The maze has no player position ('A').");
        }

        if (unlinkSpawns.Count == 0)
        {
            throw new InvalidDataException("The maze has no unlinks ('U').");
        }

        PlayerSpawn = playerSpawn;
        EnsureAllCellsReachable();
    }

    /// <summary>Чи лежить позиція всередині лабіринту.</summary>
    /// <param name="position">Позиція.</param>
    /// <returns>true, якщо позиція в межах карти.</returns>
    public bool IsInBounds(Pos position) => cells.IsInBounds(position);
    /// <summary>Чи можна стати на цю клітинку (вона в межах карти й не є стіною).</summary>
    /// <param name="position">Позиція.</param>
    /// <returns>true, якщо клітинка прохідна.</returns>
    public bool IsWalkable(Pos position)=> GetCell(position)== CellType.Empty;

    /// <summary>Тип клітинки. Для позиції поза картою вважається, що там стіна.</summary>
    /// <param name="position">Позиція.</param>
    /// <returns>Тип клітинки.</returns>
    public CellType GetCell(Pos position) => cells.GetOrDefault(position, CellType.Wall);
    
    /// <summary>Скільки сусідніх клітинок (вгору, вниз, вліво, вправо) вільні для руху.</summary>
    /// <param name="position">Позиція.</param>
    /// <returns>Число від 0 до 4.</returns>
    public int CountWalkableNeighbors(Pos position)
    {
        return DirectExtensions.MovingDirect.Count(direction => IsWalkable(position.Move(direction)));
    }
    /// <summary>
    /// Довжина найкоротшого шляху від початкової клітинки до кожної іншої (пошук у ширину, BFS). Стіни й недосяжні клітинки мають значення -1.
    /// </summary>
    /// <param name="origin">Клітинка, від якої рахуємо відстані.</param>
    /// <returns>Сітка відстаней.</returns>
    public Grid<int> CalculateDistancesFrom(Pos origin)
    {
        Grid<int> distances = new Grid<int>(Height, Width, -1);
        if (!IsWalkable(origin))
        {
            return distances;
        }

        Queue<Pos> queue = new Queue<Pos>();
        distances[origin] = 0;
        queue.Enqueue(origin);

        while (queue.Count > 0)
        {
            Pos current = queue.Dequeue();
            int currentDistance = distances[current];

            foreach (Direct direction in DirectExtensions.MovingDirect)
            {
                Pos next = current.Move(direction); 
                if (IsWalkable(next) && distances[next] == -1)
                {
                    distances[next] = currentDistance + 1;
                    queue.Enqueue(next);
                }
            }
        }
        return distances;
    }

    /// <summary>
    /// Перевіряє, що з позиції гравця можна дійти до будь-якої вільної клітинки (інакше гру неможливо виграти).
    /// </summary>
    private void EnsureAllCellsReachable()
    {
        Grid<int> distances = CalculateDistancesFrom(PlayerSpawn);

        for (int row = 0; row < Height; row++)
        {
            for (int column = 0; column < Width; column++)
            {
                Pos position = new(row, column);
                if (cells[position] == CellType.Empty && distances[position] == -1)
                {
                    throw new InvalidDataException(
                        $"Cell (row {row + 1}, column {column + 1}) is unreachable.");
                }
            }
        }
    }
}
