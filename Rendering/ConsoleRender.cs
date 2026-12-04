namespace ConsoleApp3;

/// <summary>
/// Малює гру в консолі. Розкладає клітинки по екрану, малює панель і повідомлення,
/// а як виглядає сама клітинка, вирішує <see cref="ICellPainter"/>.
/// Лабіринт малюється один раз, а далі на кожному кадрі перемальовуються лише клітинки з істотами
/// (інакше малюнки мерехтіли б). Малювальників кілька, від найчіткішого до найпростішого (останній - символи):
/// гра сама бере перший, що вміщається у вікно, тож зменшили шрифт - і якість зросла.
/// </summary>
public sealed class ConsoleRender : IRender
{
    /// <summary>Скільки рядків зверху займає панель із рахунком (заголовок - у назві вікна, тож тут його немає).</summary>
    private const int MapTop = 1;

    /// <summary>Скільки рядків під лабіринтом: підказка й повідомлення.</summary>
    private const int FooterLines = 2;

    /// <summary>Мінімальна ширина рядків панелі (щоб короткий текст стирав залишки довшого).</summary>
    private const int MinLinW = 60;

    /// <summary>Малювальники від найчіткішого до найпростішого. Останній - запасний (символи), він вміщається майже завжди.</summary>
    private readonly IReadOnlyList<ICellPainter> painters;

    /// <summary>Клітинки, де істот було намальовано на попередньому кадрі (їх треба стерти).</summary>
    private readonly List<Pos> previouslyDrawn = new();

    /// <summary>Малювальник, яким користуємось зараз.</summary>
    private ICellPainter? activePainter;

    /// <summary>Останнє повідомлення для рядка статусу.</summary>
    private string lastMes = "";

    /// <summary>Чи треба перемалювати весь лабіринт.</summary>
    private bool needsFullRedraw = true;

    /// <summary>Відступ зліва, щоб лабіринт був по центру вікна.</summary>
    private int offsetLeft;

    /// <summary>Розмір вікна на попередньому кадрі (щоб помітити зміну).</summary>
    private (int Width, int Height) lastWindowSize;

    /// <summary>
    /// Створює малювальник екрана.
    /// </summary>
    /// <param name="painters">Способи малювання клітинок від найчіткішого до найпростішого (не порожній список).</param>
    public ConsoleRender(IReadOnlyList<ICellPainter> painters)
    {
        ArgumentNullException.ThrowIfNull(painters);

        if (painters.Count == 0)
        {
            throw new ArgumentException("At least one painter is required.", nameof(painters));
        }

        this.painters = painters;
    }

    /// <inheritdoc />
    public void Initialize()
    {
        SafeConsole.Run(() => Console.CursorVisible = false);
        SafeConsole.Run(Console.Clear);
        needsFullRedraw = true;
    }

    /// <inheritdoc />
    public void Shutdown()
    {
        SafeConsole.Run(() => Console.CursorVisible = true);
        SafeConsole.Run(Console.ResetColor);
    }

    /// <inheritdoc />
    public void ShowMessage(string message)
    {
        lastMes = message;
    }

    /// <inheritdoc />
    public void ShowStartScreen(GMap map, Func<bool> startRequested)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(startRequested);

        (int Width, int Height) lastDrawn = (-1, -1);
        bool firstDraw = true;

        while (true)
        {
            bool sizeKnown = SafeConsole.TryGetWindowSize(out int width, out int height);

            // Екран перемальовується лише при зміні розміру вікна: так підказка оновлюється,
            // коли гравець зменшує шрифт або розгортає вікно.
            if (firstDraw || (sizeKnown && (width, height) != lastDrawn))
            {
                DrawStartScreen(map, sizeKnown, width, height);
                lastDrawn = (width, height);
                firstDraw = false;
            }

            if (startRequested())
            {
                break;
            }

            Thread.Sleep(100);
        }

        // Після стартового екрана ігрове поле малюється з нуля.
        SafeConsole.Run(Console.Clear);
        needsFullRedraw = true;
        lastWindowSize = (0, 0);
    }

    /// <inheritdoc />
    public void Render(Session session)
    {
        GMap map = session.Map;

        if (!PrepareFrame(map, out ICellPainter painter))
        {
            return;
        }

        if (needsFullRedraw)
        {
            DrawStaticLayer(map, painter);
            previouslyDrawn.Clear();
            needsFullRedraw = false;
        }

        DrawEntities(session, painter);
        DrawPanel(session, painter);
    }

    /// <inheritdoc />
    public void ShowResult(Session session, IReadOnlyList<ScoreEntry> topScores, ScoreSummary summary, string? note)
    {
        SafeConsole.Run(Console.ResetColor);
        SafeConsole.Run(Console.Clear);
        needsFullRedraw = true;

        string title = session.State switch
        {
            GState.Won => "Anakin are kill all unlinks",
            GState.Lost => "Unlinks are survive",
            _ => "Game exited"
        };

        Console.WriteLine(title);
        Console.WriteLine($"Score: {session.Anakin.Score}, killed: {session.Anakin.UnlinksKilled}, steps: {session.Anakin.StepsMade}");
        Console.WriteLine();

        if (topScores.Count > 0)
        {
            Console.WriteLine("TOP SCORES");

            // Рядок таблиці формується запитом LINQ: кожному запису відповідає один відформатований рядок.
            IEnumerable<string> lines = topScores.Select((entry, index) =>
                $"{index + 1,2}. {entry.Player,-10} {entry.Score,5}  killed {entry.UnlinksKilled}  steps {entry.Steps,3}  {entry.Result,-4}  {entry.PlayedAt:yyyy-MM-dd HH:mm}");

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Games: {summary.Games}   Wins: {summary.Wins}   Best: {summary.BestScore}   Average: {summary.AverageScore:F0}");

        if (!string.IsNullOrEmpty(note))
        {
            Console.WriteLine();
            Console.WriteLine(note);
        }
    }

    // -------------------------------------------------------------------------------------------
    // Стартовий екран
    // -------------------------------------------------------------------------------------------

    /// <summary>
    /// Текст підказки під лабіринтом: звичайна, якщо вже обрано найчіткіший режим,
    /// інакше пояснення, як отримати чіткіші малюнки.
    /// </summary>
    private string BuildHint(GMap map, ICellPainter current)
    {
        if (painters.Count == 1 || ReferenceEquals(current, painters[0]))
        {
            return "Arrows or WASD-move, Esc-exit";
        }

        ICellPainter best = painters[0];
        string bestSize = $"{RequiredWidth(best, map)}x{RequiredHeight(best, map)}";

        // Символи (останній малювальник) означають, що навіть найменші малюнки не вміщаються.
        if (ReferenceEquals(current, painters[^1]))
        {
            ICellPainter smallestPictures = painters[^2];
            return $"Pictures need {RequiredWidth(smallestPictures, map)}x{RequiredHeight(smallestPictures, map)}: zoom out (Ctrl+wheel) or F11";
        }

        return $"Sharper pictures at {bestSize}: zoom out (Ctrl+wheel)";
    }

    /// <summary>Малює стартовий екран із поясненням, чи вистачає вікна для малюнків і наскільки вони чіткі.</summary>
    private void DrawStartScreen(GMap map, bool sizeKnown, int width, int height)
    {
        SafeConsole.Run(Console.Clear);

        ICellPainter? fitting = sizeKnown ? painters.FirstOrDefault(painter => Fits(painter, map, width, height)) : painters[0];

        int row = 1;
        WriteCentered(GConfig.WindowTitle, row++, ConsoleColor.Yellow);
        row++;
        WriteCentered("Anakin hunts the unlinks. Catch them all before the moves run out.", row++, ConsoleColor.White);
        WriteCentered("Arrows or WASD - move,  Esc - exit", row++, ConsoleColor.Gray);
        row++;

        ICellPainter best = painters[0];

        if (painters.Count == 1)
        {
            WriteCentered("Pictures: off (the game is drawn with symbols)", row++, ConsoleColor.Gray);
        }
        else if (ReferenceEquals(fitting, best))
        {
            WriteCentered("Pictures: on, best quality", row++, ConsoleColor.Green);
        }
        else if (fitting is not null && !ReferenceEquals(fitting, painters[^1]))
        {
            WriteCentered("Pictures: on, medium quality", row++, ConsoleColor.Green);
            WriteCentered($"For the sharpest pictures zoom out until the window is {RequiredWidth(best, map)}x{RequiredHeight(best, map)} (now {width}x{height}).", row++, ConsoleColor.Yellow);
            WriteCentered("Zoom the text out: Ctrl + mouse wheel (or Ctrl + minus). The quality rises by itself.", row++, ConsoleColor.Gray);
        }
        else
        {
            ICellPainter smallestPictures = painters[^2];

            WriteCentered($"Pictures need a window of {RequiredWidth(smallestPictures, map)}x{RequiredHeight(smallestPictures, map)} characters, now it is {width}x{height}.", row++, ConsoleColor.Yellow);
            WriteCentered("Zoom the text out: Ctrl + mouse wheel (or Ctrl + minus), or press F11 for full screen.", row++, ConsoleColor.Yellow);
            WriteCentered("This screen updates by itself, and the pictures switch on as soon as the window is big enough.", row++, ConsoleColor.Gray);
        }

        row++;
        WriteCentered("Press any key to start", row, ConsoleColor.Cyan);
    }

    /// <summary>Пише текст по центру рядка (якщо ширина вікна невідома, вважаємо її 80).</summary>
    private static void WriteCentered(string text, int top, ConsoleColor color)
    {
        int width = SafeConsole.TryGetWindowSize(out int windowWidth, out _) ? windowWidth : 80;
        SafeConsole.WriteAt(Math.Max(0, (width - text.Length) / 2), top, text, color);
    }

    // -------------------------------------------------------------------------------------------
    // Підготовка кадру
    // -------------------------------------------------------------------------------------------

    /// <summary>
    /// Перевіряє розмір вікна, обирає малювальник (спрайти або символи) і рахує відступ.
    /// </summary>
    /// <returns>false, якщо навіть запасний режим не вміщається у вікно.</returns>
    private bool PrepareFrame(GMap map, out ICellPainter painter)
    {
        bool sizeKnown = SafeConsole.TryGetWindowSize(out int width, out int height);

        if (sizeKnown && (width, height) != lastWindowSize)
        {
            lastWindowSize = (width, height);
            needsFullRedraw = true;
            SafeConsole.Run(Console.Clear);
        }

        // Якщо розмір невідомий, довіряємо найчіткішому малювальнику; інакше беремо перший, що вміщається (LINQ).
        ICellPainter? chosen = sizeKnown
            ? painters.FirstOrDefault(painter => Fits(painter, map, width, height))
            : painters[0];

        if (chosen is null)
        {
            ICellPainter smallest = painters[^1];
            SafeConsole.WriteAt(0, 0, $"Enlarge the window to {RequiredWidth(smallest, map)}x{RequiredHeight(smallest, map)}", ConsoleColor.Yellow);
            painter = smallest;
            return false;
        }

        // Режим змінився (вікно збільшили чи зменшили): перемальовуємо все заново.
        if (!ReferenceEquals(chosen, activePainter))
        {
            activePainter = chosen;
            needsFullRedraw = true;
            previouslyDrawn.Clear();
            SafeConsole.Run(Console.Clear);
        }

        offsetLeft = sizeKnown ? Math.Max(0, (width - map.Width * chosen.CellWidth) / 2) : 0;
        painter = chosen;
        return true;
    }

    /// <summary>Чи вміщається гра з цим малювальником у вікно.</summary>
    private static bool Fits(ICellPainter painter, GMap map, int width, int height)
    {
        return width >= RequiredWidth(painter, map) && height >= RequiredHeight(painter, map);
    }

    /// <summary>Мінімальна ширина вікна для цього малювальника (ширина лабіринту, але не менше ширини панелі).</summary>
    private static int RequiredWidth(ICellPainter painter, GMap map) => Math.Max(map.Width * painter.CellWidth, MinLinW);

    /// <summary>Мінімальна висота вікна для цього малювальника (панель, лабіринт і підказка з повідомленням).</summary>
    private static int RequiredHeight(ICellPainter painter, GMap map) => MapTop + map.Height * painter.CellHeight + FooterLines;

    // -------------------------------------------------------------------------------------------
    // Малювання частин екрана
    // -------------------------------------------------------------------------------------------

    /// <summary>Малює незмінну частину: заголовок, стіни, підлогу й підказку.</summary>
    private void DrawStaticLayer(GMap map, ICellPainter painter)
    {
        for (int row = 0; row < map.Height; row++)
        {
            for (int column = 0; column < map.Width; column++)
            {
                int left = CellLeft(column, painter);
                int top = CellTop(row, painter);

                if (map.GetCell(new Pos(row, column)) == CellType.Wall)
                {
                    painter.DrawWall(left, top);
                }
                else
                {
                    painter.DrawFloor(left, top);
                }
            }
        }

        string hint = BuildHint(map, painter);

        SafeConsole.WriteAt(offsetLeft, HintRow(map, painter), hint.PadRight(RequiredWidth(painter, map)));
    }

    /// <summary>Стирає істот попереднього кадру й малює їх на нових місцях.</summary>
    private void DrawEntities(Session session, ICellPainter painter)
    {
        foreach (Pos old in previouslyDrawn)
        {
            painter.DrawFloor(CellLeft(old.Column, painter), CellTop(old.Row, painter));
        }

        previouslyDrawn.Clear();

        // LINQ: пронумеровані активні привиди (номер потрібен, щоб обрати варіант вигляду).
        var activeUnlinks = session.Unlinks
            .Select((unlink, index) => (Unlink: unlink, Index: index))
            .Where(item => item.Unlink.IsActive);

        foreach ((Unlink unlink, int index) in activeUnlinks)
        {
            painter.DrawUnlink(CellLeft(unlink.Position.Column, painter), CellTop(unlink.Position.Row, painter), unlink, index);
            previouslyDrawn.Add(unlink.Position);
        }

        // Anakin малюється останнім, тому лежить "зверху".
        Anakin anakin = session.Anakin;
        painter.DrawAnakin(CellLeft(anakin.Position.Column, painter), CellTop(anakin.Position.Row, painter), anakin, session.MoveCnt);
        previouslyDrawn.Add(anakin.Position);
    }

    /// <summary>Малює рядок із рахунком і рядок повідомлення.</summary>
    private void DrawPanel(Session session, ICellPainter painter)
    {
        int lineWidth = RequiredWidth(painter, session.Map);

        string panel = $"Score:{session.Anakin.Score,-5} Unlinks: {session.GetActUnlink()}/{session.Unlinks.Count} Move: {session.MoveCnt}/{session.MoveLimit}";
        SafeConsole.WriteAt(offsetLeft, 0, panel.PadRight(lineWidth));
        SafeConsole.WriteAt(offsetLeft, HintRow(session.Map, painter) + 1, lastMes.PadRight(lineWidth));
    }

    // -------------------------------------------------------------------------------------------
    // Координати
    // -------------------------------------------------------------------------------------------

    /// <summary>Колонка консолі, з якої починається клітинка.</summary>
    private int CellLeft(int column, ICellPainter painter) => offsetLeft + column * painter.CellWidth;

    /// <summary>Рядок консолі, з якого починається клітинка.</summary>
    private static int CellTop(int row, ICellPainter painter) => MapTop + row * painter.CellHeight;

    /// <summary>Рядок консолі з підказкою (одразу під лабіринтом).</summary>
    private static int HintRow(GMap map, ICellPainter painter) => MapTop + map.Height * painter.CellHeight;
}
