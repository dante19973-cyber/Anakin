namespace ConsoleApp3;

/// <summary>
/// "Безпечні" операції з консоллю. Не всі консолі підтримують усі дії, а розмір вікна може змінитись
/// просто під час гри, тому помилки консолі перехоплюються тут, і гра від них не падає.
/// </summary>
public static class SafeConsole
{
    /// <summary>Пише текст у заданому місці екрана. Помилки консолі (вихід за межі вікна) ігноруються.</summary>
    /// <param name="left">Колонка консолі.</param>
    /// <param name="top">Рядок консолі.</param>
    /// <param name="text">Текст для виводу.</param>
    public static void WriteAt(int left, int top, string text)
    {
        try
        {
            Console.SetCursorPosition(left, top);
            Console.Write(text);
        }
        catch (ArgumentOutOfRangeException)
        {
            // Вікно стало меншим, ніж потрібно: цей кадр пропускаємо, наступний перевірить розмір.
        }
        catch (IOException)
        {
        }
    }

    /// <summary>Те саме, але кольоровим текстом (колір скидається після запису).</summary>
    /// <param name="left">Колонка консолі.</param>
    /// <param name="top">Рядок консолі.</param>
    /// <param name="text">Текст для виводу.</param>
    /// <param name="color">Колір тексту.</param>
    public static void WriteAt(int left, int top, string text, ConsoleColor color)
    {
        try
        {
            Console.SetCursorPosition(left, top);
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
        catch (ArgumentOutOfRangeException)
        {
        }
        catch (IOException)
        {
        }
    }

    /// <summary>Отримує розмір вікна. Повертає false, якщо консоль цього не дозволяє (наприклад, вивід перенаправлено).</summary>
    /// <param name="width">Ширина вікна в символах (0, якщо невідома).</param>
    /// <param name="height">Висота вікна в рядках (0, якщо невідома).</param>
    /// <returns>true, якщо розмір вікна вдалося визначити.</returns>
    public static bool TryGetWindowSize(out int width, out int height)
    {
        try
        {
            width = Console.WindowWidth;
            height = Console.WindowHeight;
            return width > 0 && height > 0;
        }
        catch (IOException)
        {
            width = 0;
            height = 0;
            return false;
        }
        catch (PlatformNotSupportedException)
        {
            width = 0;
            height = 0;
            return false;
        }
    }

    /// <summary>Виконує дію з консоллю й ігнорує типові помилки.</summary>
    /// <param name="action">Дія з консоллю, яку треба виконати.</param>
    public static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is IOException
                                   or PlatformNotSupportedException
                                   or UnauthorizedAccessException
                                   or ArgumentOutOfRangeException
                                   or InvalidOperationException)
        {
            // Консоль не підтримує операцію - для гри це не критично.
        }
    }
}
