namespace ConsoleApp3;

/// <summary>
/// Усі налаштування гри в одному місці, щоб у коді не було "магічних чисел".
/// </summary>
public static class GConfig
{
    /// <summary>Назва вікна консолі.</summary>
    public const string WindowTitle = "ORDER 66";

    /// <summary>Скільки тактів дається на гру.</summary>
    public const int MaxTicks = 500;

    /// <summary>Пауза між кадрами (мс).</summary>
    public const int TickDelayMs = 150;

    /// <summary>Скільки натискань напрямку може чекати в черзі.</summary>
    public const int MaxQueuedMoves = 2;

    /// <summary>Привид робить крок раз на стільки тактів.</summary>
    public const int UnlinkMoveIntervalTicks = 2;

    /// <summary>Очки за спійманого привида.</summary>
    public const int UnlinkCatchPoints = 100;

    /// <summary>Символ Anakin у запасному (символьному) режимі.</summary>
    public const char AnakinSymbol = '●';

    /// <summary>Символ привида у запасному (символьному) режимі.</summary>
    public const char UnlinkSymbol = '☻';

    /// <summary>Колір Anakin у запасному режимі.</summary>
    public const ConsoleColor AnakinColor = ConsoleColor.Yellow;

    /// <summary>Імена привидів.</summary>
    public static readonly string[] UnlinkNames = { "Blinky", "Pinky", "Inky", "Clyde" };

    /// <summary>Кольори привидів у запасному режимі.</summary>
    public static readonly ConsoleColor[] UnlinkColors =
    {
        ConsoleColor.Red, ConsoleColor.Magenta, ConsoleColor.Cyan, ConsoleColor.Green
    };

    // ---- Спрайти (малюнки замість символів) ----

    /// <summary>Чи використовувати малюнки. Якщо false - гра завжди малює символами.</summary>
    public const bool UseSprites = true;

    /// <summary>Папка з PNG-малюнками відносно папки програми (її копіює збірка).</summary>
    public const string ImagesFolder = "Assets/Images";

    /// <summary>Малюнки, назва файлу яких починається з цього, - кадри анімації Anakin (anakin1.png, anakin2.png).</summary>
    public static readonly string[] AnakinSpritePrefixes = { "anakin" };

    /// <summary>
    /// Малюнки привидів. Допустимі обидва написання, бо файли можуть називатися і unlink1.png, і unglin1.png.
    /// </summary>
    public static readonly string[] UnlinkSpritePrefixes = { "unlink", "unglin" };

    /// <summary>
    /// Рівні якості спрайтів від найкращого до найгіршого: (ширина, висота) в під-пікселях.
    /// Один символ консолі містить 2x2 під-пікселі (символи-чверті), тож клітинка лабіринту
    /// займає ширина/2 символів по ширині й висота/2 рядків по висоті.
    /// Гра сама бере найвищий рівень, що вміщається у вікно: зменшили шрифт - якість зросла.
    /// </summary>
    public static readonly (int Width, int Height)[] SpriteTiers = { (16, 8), (12, 6), (8, 4) };

    /// <summary>
    /// Відношення ширини під-пікселя до його висоти на екрані. Символ консолі приблизно вдвічі вищий за ширину,
    /// а під-піксель - це чверть символа (половина по ширині й по висоті), тому він вдвічі вужчий за свою висоту.
    /// </summary>
    public const double SpritePixelAspect = 0.5;

    /// <summary>Версія алгоритму перетворення. Змінили алгоритм - збільште число, і старий кеш буде проігноровано.</summary>
    public const int SpriteCacheVersion = 2;

    /// <summary>Назва підпапки кешу спрайтів у папці даних користувача.</summary>
    public const string SpriteCacheFolderName = "SpriteCache";

    // ---- Параметри перетворення малюнка на спрайт ----

    /// <summary>Піксель вважається непрозорим, якщо його прозорість (0-255) вища за це значення.</summary>
    public const int AlphaThreshold = 16;

    /// <summary>Блок стає пікселем спрайта, якщо малюнок займає не менше такої частки блока (0-1).</summary>
    public const double CoverageThreshold = 0.35;

    /// <summary>Тонкі яскраво-червоні деталі (меч) зберігаються, якщо займають не менше такої частки блока.</summary>
    public const double RedCoverageMin = 0.04;

    /// <summary>У скільки разів підсилюється насиченість кольорів.</summary>
    public const double SaturationBoost = 1.35;

    /// <summary>У скільки разів підсилюється яскравість кольорів.</summary>
    public const double BrightnessBoost = 1.08;

    /// <summary>Скільки тактів показується один кадр анімації Anakin.</summary>
    public const int AnimationTicks = 3;

    /// <summary>Колір підлоги (під прозорими пікселями спрайтів).</summary>
    public static readonly Rgb FloorColor = new Rgb(10, 10, 16);

    /// <summary>Світліша половина стіни.</summary>
    public static readonly Rgb WallLight = new Rgb(48, 70, 190);

    /// <summary>Темніша половина стіни.</summary>
    public static readonly Rgb WallDark = new Rgb(26, 38, 112);

    // ---- Результати ----

    /// <summary>Скільки найкращих партій показувати.</summary>
    public const int ScoresTop = 5;

    /// <summary>Назва папки програми в папці даних користувача (там лежать результати й кеш).</summary>
    public const string UserDataFolderName = "ORDER66";

    /// <summary>Назва файлу з результатами.</summary>
    public const string ScoresFileName = "scores.json";
}
