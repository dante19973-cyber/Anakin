namespace ConsoleApp3;

/// <summary>
/// Усі шляхи до файлів і папок програми в одному місці.
/// Дані, які програма створює сама (результати, кеш спрайтів), лежать у папці даних користувача,
/// бо туди запис дозволений завжди, на відміну від папки з програмою.
/// Малюнки ж лежать поруч із програмою: їх туди копіює збірка.
/// </summary>
public static class AppPaths
{
    /// <summary>
    /// Папка даних програми для поточного користувача.
    /// DoNotVerify потрібен, бо без нього в деяких системах (Linux) для ще не створеної папки
    /// повертається порожній рядок, і файли опинилися б у поточній папці.
    /// </summary>
    public static string UserDataFolder
    {
        get
        {
            string root = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData,
                Environment.SpecialFolderOption.DoNotVerify);

            // Якщо система все ж не дала шляху, зберігаємо дані поруч із програмою.
            if (string.IsNullOrEmpty(root))
            {
                root = AppContext.BaseDirectory;
            }

            return Path.Combine(root, GConfig.UserDataFolderName);
        }
    }

    /// <summary>Файл з таблицею результатів.</summary>
    public static string ScoresFile => Path.Combine(UserDataFolder, GConfig.ScoresFileName);

    /// <summary>Папка з кешем готових спрайтів.</summary>
    public static string SpriteCacheFolder => Path.Combine(UserDataFolder, GConfig.SpriteCacheFolderName);

    /// <summary>Папка з PNG-малюнками (поруч із програмою). AppContext.BaseDirectory - папка, де лежить exe.</summary>
    public static string ImagesFolder => Path.Combine(AppContext.BaseDirectory, GConfig.ImagesFolder);
}
