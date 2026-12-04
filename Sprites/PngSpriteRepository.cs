namespace ConsoleApp3;

/// <summary>
/// Джерело спрайтів, яке бере звичайні PNG-малюнки з папки й перетворює їх на спрайти під час роботи програми.
/// З кожного малюнка робиться по одному спрайту для кожного рівня якості (розміру). Спершу дивиться в кеш;
/// якщо актуального спрайта там немає, читає файл і розкодовує його один раз (<see cref="PngDecoder"/>),
/// зменшує до потрібних розмірів (<see cref="SpriteConverter"/>) і кладе результат у кеш.
/// </summary>
public sealed class PngSpriteRepository : ISpriteRepository
{
    /// <summary>Папка з PNG-малюнками.</summary>
    private readonly string imagesDirectory;

    /// <summary>Кеш готових спрайтів (агрегація: передається ззовні).</summary>
    private readonly ISpriteCache cache;

    /// <summary>Розміри спрайтів (ширина, висота в під-пікселях), які треба зробити з кожного малюнка.</summary>
    private readonly IReadOnlyList<(int Width, int Height)> sizes;

    /// <summary>Відношення ширини під-пікселя до висоти (передається перетворювачу).</summary>
    private readonly double pixelAspect;

    /// <summary>
    /// Делегат для повідомлень про хід роботи (наприклад, "Converting anakin1.png...").
    /// Хто користується класом, сам вирішує, куди їх виводити; може бути null.
    /// </summary>
    private readonly Action<string>? progress;

    /// <summary>Створює джерело спрайтів.</summary>
    /// <param name="imagesDirectory">Папка з PNG-малюнками.</param>
    /// <param name="cache">Кеш готових спрайтів.</param>
    /// <param name="sizes">Розміри спрайтів (ширина, висота в під-пікселях) для кожного рівня якості.</param>
    /// <param name="pixelAspect">Відношення ширини під-пікселя до висоти.</param>
    /// <param name="progress">Необов'язковий делегат для повідомлень про хід перетворення.</param>
    public PngSpriteRepository(
        string imagesDirectory,
        ISpriteCache cache,
        IReadOnlyList<(int Width, int Height)> sizes,
        double pixelAspect,
        Action<string>? progress = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagesDirectory);
        ArgumentNullException.ThrowIfNull(cache);
        ArgumentNullException.ThrowIfNull(sizes);

        if (sizes.Count == 0)
        {
            throw new ArgumentException("At least one sprite size is required.", nameof(sizes));
        }

        this.imagesDirectory = imagesDirectory;
        this.cache = cache;
        this.sizes = sizes;
        this.pixelAspect = pixelAspect;
        this.progress = progress;
    }

    /// <inheritdoc />
    public IReadOnlyList<Sprite> LoadAll()
    {
        if (!Directory.Exists(imagesDirectory))
        {
            throw new DirectoryNotFoundException($"Images folder not found: {imagesDirectory}");
        }

        // LINQ: усі .png-файли папки за порядком імен; кожен дає по спрайту на кожен розмір (SelectMany "розгортає" списки).
        List<Sprite> sprites = Directory.EnumerateFiles(imagesDirectory, "*.png")
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .SelectMany(LoadOne)
            .ToList();

        if (sprites.Count == 0)
        {
            throw new InvalidDataException($"No PNG images found in {imagesDirectory}");
        }

        return sprites;
    }

    /// <summary>Дає спрайти одного малюнка для всіх розмірів: з кешу або після перетворення.</summary>
    private IReadOnlyList<Sprite> LoadOne(string path)
    {
        string fileName = Path.GetFileName(path);
        string name = Path.GetFileNameWithoutExtension(path);
        DateTime writtenUtc = File.GetLastWriteTimeUtc(path);

        Sprite?[] result = new Sprite?[sizes.Count];
        PngImage? image = null;

        for (int i = 0; i < sizes.Count; i++)
        {
            (int width, int height) = sizes[i];

            if (cache.TryGet(name, width, height, writtenUtc, out Sprite? cached) && cached is not null)
            {
                result[i] = cached;
                continue;
            }

            try
            {
                // PNG розкодовується лише раз, навіть якщо треба зробити кілька розмірів.
                if (image is null)
                {
                    progress?.Invoke($"Converting {fileName}...");
                    image = PngDecoder.Decode(File.ReadAllBytes(path));
                }

                Sprite sprite = SpriteConverter.Convert(image, name, width, height, pixelAspect);
                cache.Put(sprite);
                result[i] = sprite;
            }
            catch (InvalidDataException ex)
            {
                throw new InvalidDataException($"Image '{fileName}': {ex.Message}", ex);
            }
        }

        return result.OfType<Sprite>().ToList();
    }
}
