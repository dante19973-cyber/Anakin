namespace ConsoleApp3;

/// <summary>
/// Набір спрайтів гри: кадри Anakin і варіанти привидів. Розбирає список спрайтів за іменами
/// (LINQ), перевіряє, що вони однакового розміру, і видає потрібний спрайт за номером кадру чи привида.
/// </summary>
public sealed class SpriteLibrary
{
    /// <summary>Кадри анімації Anakin (спрайти, назва яких починається з одного з <see cref="GConfig.AnakinSpritePrefixes"/>).</summary>
    public IReadOnlyList<Sprite> AnakinFrames { get; }

    /// <summary>Варіанти привидів (спрайти, назва яких починається з одного з <see cref="GConfig.UnlinkSpritePrefixes"/>).</summary>
    public IReadOnlyList<Sprite> UnlinkVariants { get; }

    /// <summary>Усі спрайти набору (кадри Anakin і варіанти привидів).</summary>
    public IEnumerable<Sprite> AllSprites => AnakinFrames.Concat(UnlinkVariants);

    /// <summary>Скільки символів консолі займає одна клітинка лабіринту по ширині (символ = 2 під-пікселі).</summary>
    public int CellWidth { get; }

    /// <summary>Скільки рядків консолі займає одна клітинка по висоті (рядок = 2 під-пікселі).</summary>
    public int CellHeight { get; }

    /// <summary>
    /// Створює набір із завантажених спрайтів.
    /// </summary>
    /// <param name="sprites">Усі завантажені спрайти (зайві ігноруються).</param>
    /// <exception cref="InvalidDataException">Якщо немає потрібних спрайтів або розміри відрізняються.</exception>
    public SpriteLibrary(IEnumerable<Sprite> sprites)
    {
        ArgumentNullException.ThrowIfNull(sprites);
        List<Sprite> all = sprites.ToList();

        AnakinFrames = SelectByPrefixes(all, GConfig.AnakinSpritePrefixes);
        UnlinkVariants = SelectByPrefixes(all, GConfig.UnlinkSpritePrefixes);

        if (AnakinFrames.Count == 0)
        {
            throw new InvalidDataException($"No sprites named {DescribePrefixes(GConfig.AnakinSpritePrefixes)} were found.");
        }

        if (UnlinkVariants.Count == 0)
        {
            throw new InvalidDataException($"No sprites named {DescribePrefixes(GConfig.UnlinkSpritePrefixes)} were found.");
        }

        // LINQ: розміри всіх використовуваних спрайтів без повторів; має лишитись рівно один розмір.
        List<(int Width, int Height)> sizes = AnakinFrames.Concat(UnlinkVariants)
            .Select(sprite => (sprite.Width, sprite.Height))
            .Distinct()
            .ToList();

        if (sizes.Count != 1)
        {
            string found = string.Join(", ", sizes.Select(size => $"{size.Width}x{size.Height}"));
            throw new InvalidDataException($"All sprites must have the same size, but found: {found}.");
        }

        CellWidth = sizes[0].Width / 2;
        CellHeight = sizes[0].Height / 2;
    }

    /// <summary>Кадр Anakin за номером такту (кадри чергуються по колу).</summary>
    /// <param name="frame">Номер кадру (береться по колу).</param>
    /// <returns>Спрайт Anakin для цього кадру.</returns>
    public Sprite GetAnakinFrame(int frame) => AnakinFrames.GetCycle(frame);

    /// <summary>Варіант привида за його номером (варіанти беруться по колу).</summary>
    /// <param name="index">Номер привида (береться по колу).</param>
    /// <returns>Спрайт привида.</returns>
    public Sprite GetUnlinkVariant(int index) => UnlinkVariants.GetCycle(index);

    /// <summary>Вибирає спрайти, назва яких починається з будь-якого із заданих префіксів, і впорядковує за назвою.</summary>
    private static IReadOnlyList<Sprite> SelectByPrefixes(IEnumerable<Sprite> sprites, IReadOnlyCollection<string> prefixes)
    {
        return sprites
            .Where(sprite => prefixes.Any(prefix => sprite.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(sprite => sprite.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>Текст для повідомлення про помилку: 'anakin*' або 'unlink*' / 'unglin*'.</summary>
    private static string DescribePrefixes(IEnumerable<string> prefixes)
    {
        return string.Join(" / ", prefixes.Select(prefix => $"'{prefix}*'"));
    }
}
