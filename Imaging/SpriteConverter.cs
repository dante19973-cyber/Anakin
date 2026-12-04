namespace ConsoleApp3;

/// <summary>
/// Перетворює велике зображення на маленький піксельний спрайт. Кроки:
/// 1) обрізати порожнє (прозоре) поле навколо малюнка;
/// 2) вписати малюнок у прямокутник потрібних пропорцій (ширина x висота спрайта з урахуванням форми під-пікселя), зберігши пропорції малюнка;
/// 3) поділити прямокутник на області й з кожної зробити один під-піксель (середній колір з урахуванням прозорості);
/// 4) тонкі яскраво-червоні деталі (світловий меч) зберегти, бо при усередненні вони б зникли;
/// 5) трохи підсилити насиченість і яскравість, бо усереднення тьмянить кольори.
/// </summary>
public static class SpriteConverter
{
    /// <summary>
    /// Створює спрайт заданого розміру з розкодованого зображення.
    /// </summary>
    /// <param name="image">Вихідне зображення.</param>
    /// <param name="name">Назва спрайта (зазвичай ім'я файлу без розширення).</param>
    /// <param name="spriteWidth">Ширина спрайта в під-пікселях (не менше 2, парна).</param>
    /// <param name="spriteHeight">Висота спрайта в під-пікселях (не менше 2, парна).</param>
    /// <param name="pixelAspect">
    /// Відношення ширини під-пікселя до його висоти на екрані (1 - квадратний, 0.5 - удвічі вужчий за висоту).
    /// Завдяки цьому малюнок не розтягується: вузькі під-пікселі беруть вузькі смуги вихідного зображення.
    /// </param>
    /// <returns>Готовий спрайт заданого розміру.</returns>
    /// <exception cref="InvalidDataException">Якщо зображення повністю прозоре.</exception>
    public static Sprite Convert(PngImage image, string name, int spriteWidth, int spriteHeight, double pixelAspect = 1.0)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(name);

        if (spriteWidth < 2 || spriteWidth % 2 != 0 || spriteHeight < 2 || spriteHeight % 2 != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spriteWidth), "Sprite width and height must be even numbers, at least 2.");
        }

        if (pixelAspect <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pixelAspect), "Pixel aspect must be positive.");
        }

        ReadOnlySpan<byte> pixels = image.Pixels;
        int width = image.Width;

        // 1. Рамка навколо непрозорих пікселів.
        int minX = image.Width, minY = image.Height, maxX = -1, maxY = -1;

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (pixels[(y * width + x) * 4 + 3] > GConfig.AlphaThreshold)
                {
                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }
        }

        if (maxX < 0)
        {
            throw new InvalidDataException("The image is completely transparent.");
        }

        int cropWidth = maxX - minX + 1;
        int cropHeight = maxY - minY + 1;

        // 2. Розмір області вихідного зображення, що відповідає одному під-пікселю. Обираємо так, щоб малюнок
        //    вміщувався і по ширині, і по висоті; ширина області = висота * pixelAspect. Малюнок стоїть по центру.
        double blockHeight = Math.Max((double)cropHeight / spriteHeight, cropWidth / (spriteWidth * pixelAspect));
        double blockWidth = blockHeight * pixelAspect;
        double offsetX = (blockWidth * spriteWidth - cropWidth) / 2;
        double offsetY = (blockHeight * spriteHeight - cropHeight) / 2;

        // 3-5. Кожна область стає одним під-пікселем спрайта.
        Rgb?[,] result = new Rgb?[spriteHeight, spriteWidth];

        for (int by = 0; by < spriteHeight; by++)
        {
            for (int bx = 0; bx < spriteWidth; bx++)
            {
                // Межі області в координатах обрізаного малюнка (за межами малюнка - порожнє поле).
                int x0 = Math.Max(0, (int)Math.Round(bx * blockWidth - offsetX));
                int x1 = Math.Min(cropWidth, (int)Math.Round((bx + 1) * blockWidth - offsetX));
                int y0 = Math.Max(0, (int)Math.Round(by * blockHeight - offsetY));
                int y1 = Math.Min(cropHeight, (int)Math.Round((by + 1) * blockHeight - offsetY));

                result[by, bx] = ConvertBlock(pixels, width, minX, minY, x0, x1, y0, y1, blockWidth * blockHeight);
            }
        }

        return new Sprite(name, result);
    }

    /// <summary>Обчислює один під-піксель спрайта за прямокутною областю вихідного зображення.</summary>
    private static Rgb? ConvertBlock(
        ReadOnlySpan<byte> pixels, int width, int minX, int minY,
        int x0, int x1, int y0, int y1, double area)
    {
        double sumAlpha = 0, sumR = 0, sumG = 0, sumB = 0;
        long redCount = 0;

        for (int y = y0; y < y1; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                int index = ((minY + y) * width + minX + x) * 4;
                int r = pixels[index], g = pixels[index + 1], b = pixels[index + 2];
                double alpha = pixels[index + 3] / 255.0;

                // Піксель впливає на колір пропорційно до своєї непрозорості.
                sumAlpha += alpha;
                sumR += r * alpha;
                sumG += g * alpha;
                sumB += b * alpha;

                if (r > 200 && g < 80 && b < 80 && alpha > 0.8)
                {
                    redCount++;
                }
            }
        }

        // Тонкий яскраво-червоний меч: навіть мала частка області робить під-піксель червоним.
        if (redCount / area >= GConfig.RedCoverageMin)
        {
            return new Rgb(255, 0, 0);
        }

        // Мало вмісту в області - під-піксель прозорий.
        if (sumAlpha <= 0 || sumAlpha / area < GConfig.CoverageThreshold)
        {
            return null;
        }

        return Boost(sumR / sumAlpha, sumG / sumAlpha, sumB / sumAlpha);
    }

    /// <summary>Підсилює насиченість і яскравість кольору (складові 0-255), щоб спрайт не вийшов тьмяним.</summary>
    private static Rgb Boost(double r, double g, double b)
    {
        (double h, double s, double v) = RgbToHsv(r / 255.0, g / 255.0, b / 255.0);

        s = Math.Min(1.0, s * GConfig.SaturationBoost);
        v = Math.Min(1.0, v * GConfig.BrightnessBoost);

        (double r2, double g2, double b2) = HsvToRgb(h, s, v);
        return new Rgb(ToByte(r2), ToByte(g2), ToByte(b2));
    }

    /// <summary>Перетворює значення 0-1 на байт 0-255 із округленням і обмеженням діапазону.</summary>
    private static byte ToByte(double value) => (byte)Math.Clamp((int)Math.Round(value * 255.0), 0, 255);

    /// <summary>RGB (0-1) у відтінок-насиченість-яскравість (HSV).</summary>
    private static (double H, double S, double V) RgbToHsv(double r, double g, double b)
    {
        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double delta = max - min;

        double h = 0;

        if (delta > 0)
        {
            if (max == r)
            {
                h = ((g - b) / delta) % 6;
            }
            else if (max == g)
            {
                h = (b - r) / delta + 2;
            }
            else
            {
                h = (r - g) / delta + 4;
            }

            h /= 6;

            if (h < 0)
            {
                h += 1;
            }
        }

        double s = max == 0 ? 0 : delta / max;
        return (h, s, max);
    }

    /// <summary>HSV у RGB (0-1).</summary>
    private static (double R, double G, double B) HsvToRgb(double h, double s, double v)
    {
        double scaled = h * 6;
        int sector = (int)Math.Floor(scaled) % 6;
        double f = scaled - Math.Floor(scaled);
        double p = v * (1 - s);
        double q = v * (1 - s * f);
        double t = v * (1 - s * (1 - f));

        return sector switch
        {
            0 => (v, t, p),
            1 => (q, v, p),
            2 => (p, v, t),
            3 => (p, q, v),
            4 => (t, p, v),
            _ => (v, p, q)
        };
    }
}
