namespace ConsoleApp3;

/// <summary>
/// Ігровий цикл: створює партію, підписується на її події, читає команди, оновлює гру й малює кадри.
/// Після партії записує результат у таблицю рекордів і показує підсумок.
/// Усі залежності приходять через конструктор як інтерфейси, делегат-фабрика та ScoreBoard.
/// </summary>
public sealed class Game
{
    /// <summary>Екран: усе, що бачить гравець.</summary>
    private readonly IRender renderer;
    /// <summary>Джерело команд гравця (клавіатура).</summary>
    private readonly IInputReader inpReader;
    /// <summary>Постачальник лабіринтів.</summary>
    private readonly ILevelProv levelProv;

    /// <summary>Фабрика стратегій руху: при кожному виклику створює НОВУ стратегію (по одній на привида).</summary>
    private readonly Func<IMoveStrategy> strategyFact;

    /// <summary>Таблиця результатів (читання/запис файлу, серіалізація, LINQ).</summary>
    private readonly ScoreBoard scoreBoard;

    /// <summary>Створює гру з потрібними залежностями.</summary>
    /// <param name="renderer">Екран.</param>
    /// <param name="inpReader">Джерело команд гравця.</param>
    /// <param name="levelProv">Постачальник лабіринтів.</param>
    /// <param name="strategyFact">Фабрика стратегій руху привидів.</param>
    /// <param name="scoreBoard">Таблиця результатів.</param>
    public Game(
        IRender renderer,
        IInputReader inpReader,
        ILevelProv levelProv,
        Func<IMoveStrategy> strategyFact,
        ScoreBoard scoreBoard)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(inpReader);
        ArgumentNullException.ThrowIfNull(levelProv);
        ArgumentNullException.ThrowIfNull(strategyFact);
        ArgumentNullException.ThrowIfNull(scoreBoard);

        this.renderer = renderer;
        this.inpReader = inpReader;
        this.levelProv = levelProv;
        this.strategyFact = strategyFact;
        this.scoreBoard = scoreBoard;
    }

    /// <summary>Запускає одну партію від початку й до кінця та показує результат.</summary>
    /// <exception cref="InvalidDataException">Якщо лабіринт некоректний (екран при цьому ще не змінено).</exception>
    public void Run()
    {
        // Результати попередніх партій. Помилка читання не зупиняє гру, лише потрапляє в повідомлення.
        string? loadError = scoreBoard.TryLoad();

        // Партія створюється ДО підготовки екрана: зламана карта не залишить консоль у дивному стані.
        Session session = CreateSes();

        session.UnlinkKilled += (unlik, points) => renderer.ShowMessage($"{unlik.Name} killed +{points}");
        session.StateChanged += state => renderer.ShowMessage(state switch
        {
            GState.Won => "All unlinks are killed!",
            GState.Lost => "Time is up!",
            _ => string.Empty
        });

        renderer.Initialize();

        try
        {
            // Метод-посилання inpReader.TryReadKey передається як делегат Func<bool>.
            renderer.ShowStartScreen(session.Map, inpReader.TryReadKey);
            renderer.Render(session);

            while (session.State == GState.Start)
            {
                (Direct direction, bool exit) = inpReader.Read();

                if (exit)
                {
                    session.Quit();
                    break;
                }

                session.Move(direction);
                renderer.Render(session);
                Thread.Sleep(GConfig.TickDelayMs);
            }
        }
        finally
        {
            renderer.Shutdown();
        }

        string? saveError = RecordResult(session);

        // OfType<string>() відкидає null, тож лишаються лише справжні повідомлення про проблеми.
        string[] problems = new[] { loadError, saveError }.OfType<string>().ToArray();
        string? note = problems.Length == 0 ? null : string.Join(" ", problems);

        renderer.ShowResult(session, scoreBoard.GetTop(GConfig.ScoresTop), scoreBoard.GetSummary(), note);
    }

    /// <summary>Записує результат партії (лише якщо вона дограна до перемоги чи поразки).</summary>
    /// <returns>Текст помилки збереження або null.</returns>
    private string? RecordResult(Session session)
    {
        if (session.State is not (GState.Won or GState.Lost))
        {
            return null;
        }

        ScoreEntry entry = new ScoreEntry(
            session.Anakin.PlayerName,
            session.Anakin.Score,
            session.Anakin.UnlinksKilled,
            session.Anakin.StepsMade,
            session.State,
            DateTime.Now);

        return scoreBoard.TryRecord(entry);
    }

    /// <summary>Створює партію: завантажує лабіринт, ставить гравця й привидів на старт.</summary>
    private Session CreateSes()
    {
        GMap map = levelProv.Load();
        Anakin anakin = new Anakin(map.PlayerSpawn, "Player");

        List<Unlink> unlinks = map.UnlinkSpawns
            .Select((spawn, index) => new Unlink(
                GConfig.UnlinkNames.GetCycle(index),
                spawn,
                GConfig.UnlinkColors.GetCycle(index),
                strategyFact(),
                GConfig.UnlinkMoveIntervalTicks,
                GConfig.UnlinkCatchPoints))
            .ToList();

        return new Session(map, anakin, unlinks, GConfig.MaxTicks);
    }
}
