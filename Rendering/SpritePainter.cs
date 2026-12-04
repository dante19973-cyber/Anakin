using System.Text;

namespace ConsoleApp3;

/// <summary>
/// Малює клітинки спрайтами (малюнками) з підвищеною чіткістю. Символи-чверті (▘ ▝ ▖ ▗ ▀ ▄ ▌ ▐ ▚ ▞ ▛ ▜ ▙ ▟ █)
/// ділять один символ консолі на 2x2 під-пікселі, які розфарбовуються двома кольорами
/// (колір символу й колір фону). Тож клітинка шириною 8 символів і висотою 4 рядки показує 16x8 під-пікселів.
/// Для кожного символа програма підбирає найкраще розбиття чотирьох під-пікселів на дві кольорові групи.
/// Кольори задаються escape-послідовностями RGB.
/// </summary>
public sealed class SpritePainter : ICellPainter
{
    /// <summary>Скидання всіх кольорів і стилів.</summary>
    private const string Reset = "\u001b[0m";

    /// <summary>
    /// Символ для кожної з 16 комбінацій чвертей. Біти: 1 - лівий верхній, 2 - правий верхній,
    /// 4 - лівий нижній, 8 - правий нижній (1 означає, що чверть зафарбована кольором символу).
    /// </summary>
    private static readonly char[] QuadrantGlyphs =
    {
        ' ', '▘', '▝', '▀', '▖', '▌', '▞', '▛', '▗', '▚', '▐', '▜', '▄', '▙', '▟', '█'
    };

    /// <summary>Набір спрайтів.</summary>
    private readonly SpriteLibrary library;

    /// <summary>
    /// Готові рядки консолі для кожного спрайта. Спрайти не змінюються, тому колір і символи
    /// обчислюються один раз при створенні, а під час гри рядки лише виводяться на екран.
    /// </summary>
    private readonly Dictionary<Sprite, string[]> renderedSprites;

    /// <summary>Готові рядки стіни (по рядку на кожен рядок клітинки).</summary>
    private readonly string[] wallRows;

    /// <summary>Готовий рядок порожньої підлоги.</summary>
    private readonly string floorRow;

    /// <summary>Створює малювальник над набором спрайтів.</summary>
    /// <param name="library">Набір спрайтів одного рівня якості.</param>
    public SpritePainter(SpriteLibrary library)
    {
        ArgumentNullException.ThrowIfNull(library);
        this.library = library;

        // LINQ: кожен спрайт набору одразу перетворюється на готові рядки.
        renderedSprites = library.AllSprites.ToDictionary(sprite => sprite, RenderSprite);
        wallRows = BuildWallRows();
        floorRow = BuildSolidRow(GConfig.FloorColor);
    }

    /// <inheritdoc />
    public int CellWidth => library.CellWidth;

    /// <inheritdoc />
    public int CellHeight => library.CellHeight;

    /// <inheritdoc />
    public void DrawWall(int left, int top)
    {
        for (int row = 0; row < wallRows.Length; row++)
        {
            SafeConsole.WriteAt(left, top + row, wallRows[row]);
        }
    }

    /// <inheritdoc />
    public void DrawFloor(int left, int top)
    {
        for (int row = 0; row < CellHeight; row++)
        {
            SafeConsole.WriteAt(left, top + row, floorRow);
        }
    }

    /// <inheritdoc />
    public void DrawAnakin(int left, int top, Anakin anakin, int frame)
    {
        // Кадр змінюється раз на AnimationTicks тактів: Anakin "розмахує мечем".
        int step = frame / Math.Max(1, GConfig.AnimationTicks);
        DrawSprite(left, top, library.GetAnakinFrame(step));
    }

    /// <inheritdoc />
    public void DrawUnlink(int left, int top, Unlink unlink, int index)
    {
        DrawSprite(left, top, library.GetUnlinkVariant(index));
    }

    /// <summary>Виводить заздалегідь підготовлені рядки спрайта.</summary>
    private void DrawSprite(int left, int top, Sprite sprite)
    {
        string[] rows = renderedSprites[sprite];

        for (int row = 0; row < rows.Length; row++)
        {
            SafeConsole.WriteAt(left, top + row, rows[row]);
        }
    }

    /// <summary>Перетворює спрайт на рядки консолі: кожен символ - 2x2 під-пікселі.</summary>
    private static string[] RenderSprite(Sprite sprite)
    {
        int columns = sprite.Width / 2;
        int rows = sprite.Height / 2;
        string[] result = new string[rows];
        StringBuilder builder = new StringBuilder();

        for (int row = 0; row < rows; row++)
        {
            builder.Clear();

            for (int column = 0; column < columns; column++)
            {
                // Прозорі під-пікселі замінюємо кольором підлоги.
                Rgb topLeft = sprite.GetPixel(column * 2, row * 2) ?? GConfig.FloorColor;
                Rgb topRight = sprite.GetPixel(column * 2 + 1, row * 2) ?? GConfig.FloorColor;
                Rgb bottomLeft = sprite.GetPixel(column * 2, row * 2 + 1) ?? GConfig.FloorColor;
                Rgb bottomRight = sprite.GetPixel(column * 2 + 1, row * 2 + 1) ?? GConfig.FloorColor;

                AppendQuadrantCell(builder, topLeft, topRight, bottomLeft, bottomRight);
            }

            builder.Append(Reset);
            result[row] = builder.ToString();
        }

        return result;
    }

    /// <summary>
    /// Додає один символ: серед 16 способів розбити чотири під-пікселі на дві групи обирає той,
    /// де колір кожної групи (середній) найменше відрізняється від справжніх кольорів під-пікселів.
    /// </summary>
    private static void AppendQuadrantCell(StringBuilder builder, Rgb topLeft, Rgb topRight, Rgb bottomLeft, Rgb bottomRight)
    {
        Rgb[] colors = { topLeft, topRight, bottomLeft, bottomRight };

        int bestMask = 0;
        double bestError = double.MaxValue;
        Rgb bestForeground = topLeft;
        Rgb bestBackground = topLeft;

        for (int mask = 0; mask < 16; mask++)
        {
            Rgb foreground = AverageOf(colors, mask, wanted: true);
            Rgb background = AverageOf(colors, mask, wanted: false);
            double error = 0;

            for (int i = 0; i < 4; i++)
            {
                bool inForeground = (mask >> i & 1) == 1;
                error += SquaredDistance(colors[i], inForeground ? foreground : background);
            }

            if (error < bestError)
            {
                bestError = error;
                bestMask = mask;
                bestForeground = foreground;
                bestBackground = background;
            }
        }

        AppendColors(builder, bestForeground, bestBackground);
        builder.Append(QuadrantGlyphs[bestMask]);
    }

    /// <summary>Середній колір тих під-пікселів, чий біт у масці дорівнює wanted (якщо таких немає - колір усіх чотирьох).</summary>
    private static Rgb AverageOf(Rgb[] colors, int mask, bool wanted)
    {
        int count = 0, r = 0, g = 0, b = 0;

        for (int i = 0; i < 4; i++)
        {
            if (((mask >> i & 1) == 1) == wanted)
            {
                count++;
                r += colors[i].R;
                g += colors[i].G;
                b += colors[i].B;
            }
        }

        if (count == 0)
        {
            return AverageOf(colors, 15, wanted: true);
        }

        return new Rgb((byte)(r / count), (byte)(g / count), (byte)(b / count));
    }

    /// <summary>Квадрат відстані між двома кольорами (чим менше, тим кольори схожіші).</summary>
    private static double SquaredDistance(Rgb first, Rgb second)
    {
        double dr = first.R - second.R, dg = first.G - second.G, db = first.B - second.B;
        return dr * dr + dg * dg + db * db;
    }

    /// <summary>Рядки стіни: верхня половина клітинки світліша, нижня темніша (ефект цегляної кладки).</summary>
    private string[] BuildWallRows()
    {
        string[] rows = new string[CellHeight];

        for (int row = 0; row < CellHeight; row++)
        {
            Rgb color = row < CellHeight / 2 ? GConfig.WallLight : GConfig.WallDark;
            rows[row] = BuildSolidRow(color);
        }

        return rows;
    }

    /// <summary>Один рядок клітинки, залитий суцільним кольором фону.</summary>
    private string BuildSolidRow(Rgb color)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append("\u001b[48;2;").Append(color.R).Append(';').Append(color.G).Append(';').Append(color.B).Append('m');
        builder.Append(' ', CellWidth);
        builder.Append(Reset);
        return builder.ToString();
    }

    /// <summary>Додає escape-послідовності: колір символу (38) і колір фону (48) у форматі RGB.</summary>
    private static void AppendColors(StringBuilder builder, Rgb foreground, Rgb background)
    {
        builder.Append("\u001b[38;2;").Append(foreground.R).Append(';').Append(foreground.G).Append(';').Append(foreground.B).Append('m');
        builder.Append("\u001b[48;2;").Append(background.R).Append(';').Append(background.G).Append(';').Append(background.B).Append('m');
    }
}
