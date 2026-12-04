using System.Runtime.InteropServices;

namespace ConsoleApp3;

/// <summary>
/// Вмикає в консолі Windows підтримку "віртуального терміналу": без неї кольори RGB
/// (escape-послідовності) виводяться як сміття. В інших системах вони підтримуються за замовчуванням.
/// </summary>
public static class VirtualTerminal
{
    /// <summary>Код стандартного виведення для <c>GetStdHandle</c>.</summary>
    private const int StdOutputHandle = -11;
    /// <summary>Прапорець режиму консолі, що вмикає обробку escape-послідовностей (кольорів).</summary>
    private const uint EnableVirtualTerminalProcessing = 0x0004;

    /// <summary>Системна функція Windows: дескриптор стандартного потоку.</summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    /// <summary>Системна функція Windows: читає режими консолі.</summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    /// <summary>Системна функція Windows: встановлює режими консолі.</summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    /// <summary>
    /// Намагається ввімкнути кольори RGB у консолі.
    /// </summary>
    /// <returns>true, якщо кольори доступні.</returns>
    public static bool TryEnable()
    {
        if (!OperatingSystem.IsWindows())
        {
            return true;
        }

        try
        {
            IntPtr handle = GetStdHandle(StdOutputHandle);

            if (handle == IntPtr.Zero || handle == new IntPtr(-1))
            {
                return false;
            }

            if (!GetConsoleMode(handle, out uint mode))
            {
                return false;
            }

            // Режим уже ввімкнено (наприклад, у Windows Terminal) - нічого міняти не треба.
            if ((mode & EnableVirtualTerminalProcessing) != 0)
            {
                return true;
            }

            return SetConsoleMode(handle, mode | EnableVirtualTerminalProcessing);
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }
}
