namespace ConsoleApp3;

/// <summary>
/// Кеш спрайтів у вигляді JSON-файлів у папці (десеріалізація при читанні, серіалізація при записі).
/// Розмір спрайта й версія алгоритму входять в ім'я файлу (anakin1.16x8.v2.json), тому спрайти різних
/// розмірів не плутаються, а після зміни алгоритму старий кеш просто ігнорується.
/// Запис вважається чинним, лише якщо він новіший за вихідний малюнок.
/// </summary>
public sealed class JsonSpriteCache : ISpriteCache
{
    /// <summary>Папка з файлами кешу.</summary>
    private readonly string directory;

    /// <summary>Створює кеш у вказаній папці.</summary>
    /// <param name="directory">Папка для файлів кешу.</param>
    public JsonSpriteCache(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        this.directory = directory;
    }

    /// <summary>Ім'я файлу кешу для спрайта заданого розміру.</summary>
    private static string FileNameFor(string name, int width, int height) => $"{name}.{width}x{height}.v{GConfig.SpriteCacheVersion}.json";

    /// <inheritdoc />
    public bool TryGet(string name, int width, int height, DateTime sourceWrittenUtc, out Sprite? sprite)
    {
        sprite = null;
        string path = Path.Combine(directory, FileNameFor(name, width, height));

        try
        {
            // Кеш відсутній або застарів (малюнок змінили пізніше) - спрайт треба перетворити заново.
            if (!File.Exists(path) || File.GetLastWriteTimeUtc(path) < sourceWrittenUtc)
            {
                return false;
            }

            Sprite cached = JsonSpriteRepository.ReadFile(path);

            if (cached.Width != width || cached.Height != height || cached.Name != name)
            {
                return false;
            }

            sprite = cached;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // Пошкоджений кеш не є помилкою: просто перетворимо малюнок і перезапишемо файл.
            return false;
        }
    }

    /// <inheritdoc />
    public void Put(Sprite sprite)
    {
        ArgumentNullException.ThrowIfNull(sprite);

        try
        {
            new JsonSpriteRepository(directory).SaveAs(sprite, FileNameFor(sprite.Name, sprite.Width, sprite.Height));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Кеш недоступний для запису: гра працює й без нього.
        }
    }
}
