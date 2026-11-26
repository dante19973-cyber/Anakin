using System.Text;

namespace ConsoleApp3;

/// <summary>
/// Точка входу. Тут "збирається" програма: створюються конкретні класи й передаються в Game
/// як інтерфейси (композиційний корінь).
/// </summary>
public static class Program
{
    /// <summary>
    /// Запускає гру: збирає об'єкти й передає керування в <see cref="Game"/>. Усі помилки перехоплює, щоб програма не завершувалась зі стеком викликів.
    /// </summary>
    /// <returns>0 при нормальному завершенні та -1 при помилці.</returns>
    public static int Main()
    {
        int exitCode = 0;
        try
        {
            PrepCons();
            if (Console.IsInputRedirected)
            {
                return 1;
            }

            Game game = new Game(
                CreateRenderer(),
                new InputRead(),
                new BuiltLevelProv(),
                () => new FleeMove(),
                new ScoreBoard(new JsonScoreRepository(AppPaths.ScoresFile)));
            game.Run();
        }
        catch (InvalidDataException ex)
        {
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine($"Level error:{ex.Message}");
            exitCode = -1;
        }
        catch (Exception ex)
        {
            Console.ResetColor();
            RestoreCursor();
            Console.WriteLine();
            Console.WriteLine("Unexpected error:");
            Console.WriteLine(ex);
            exitCode = -1;
        }

        WeitForKey();
        return exitCode;
    }

    /// <summary>
    /// Збирає малювальник екрана. Спрайти робляться з PNG-малюнків просто під час запуску
    /// (при першому запуску це займає кілька секунд, далі спрайти беруться з кешу).
    /// Якщо щось не вийшло (немає папки з малюнками, пошкоджений файл, консоль без кольорів),
    /// гра не падає, а малює символами.
    /// </summary>
    private static ConsoleRender CreateRenderer()
    {
        // Список від найчіткішого малювальника до найпростішого. Символи завжди в кінці як запасний варіант.
        List<ICellPainter> painters = new List<ICellPainter>();
        string? notice = null;

        if (GConfig.UseSprites)
        {
            if (!VirtualTerminal.TryEnable())
            {
                notice = "Sprites are off: this console does not support colors.";
            }
            else
            {
                try
                {
                    // Делегат-лямбда: репозиторій повідомляє про хід перетворення, а куди це виводити, вирішуємо тут.
                    Action<string> progress = message => Console.WriteLine(message);

                    ISpriteRepository repository = new PngSpriteRepository(
                        AppPaths.ImagesFolder,
                        new JsonSpriteCache(AppPaths.SpriteCacheFolder),
                        GConfig.SpriteTiers,
                        GConfig.SpritePixelAspect,
                        progress);

                    IReadOnlyList<Sprite> sprites = repository.LoadAll();

                    // LINQ: для кожного рівня якості беремо спрайти саме цього розміру й будуємо малювальник.
                    painters.AddRange(GConfig.SpriteTiers.Select(tier =>
                        new SpritePainter(new SpriteLibrary(
                            sprites.Where(sprite => sprite.Width == tier.Width && sprite.Height == tier.Height)))));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
                {
                    painters.Clear();
                    notice = $"Sprites are off: {ex.Message}";
                }
            }
        }

        painters.Add(new SymbolPainter());

        ConsoleRender renderer = new ConsoleRender(painters);

        if (notice is not null)
        {
            renderer.ShowMessage(notice);
        }

        return renderer;
    }

    /// <summary>Чекає натискання клавіші, щоб вікно не закрилось одразу після завершення.</summary>
    private static void WeitForKey()
    {
        if (Console.IsInputRedirected)
        {
            return;
        }

        try
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to close the window");
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
            Console.ReadKey(true);
        }
        catch (InvalidOperationException)
        {
        }
    }

    /// <summary>Повертає видимість курсора; помилку консолі ігноруємо.</summary>
    private static void RestoreCursor()
    {
        try
        {
            Console.CursorVisible = true;
        }
        catch (IOException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }

    /// <summary>Встановлює назву вікна та кодування UTF-8 (для кирилиці й символів гри).</summary>
    private static void PrepCons()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = GConfig.WindowTitle;
        }
        catch (IOException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }
}
