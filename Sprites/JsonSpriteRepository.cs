using System.Text;
using System.Text.Json;

namespace ConsoleApp3;

/// <summary>
/// Сховище спрайтів у вигляді JSON-файлів в одній папці (по файлу на спрайт). Використовується як кеш готових спрайтів.
/// Тут відбувається робота з файлами (читання папки, читання й запис файлів)
/// та серіалізація/десеріалізація через System.Text.Json.
/// </summary>
public sealed class JsonSpriteRepository : ISpriteRepository
{
    /// <summary>Папка зі спрайтами.</summary>
    private readonly string directory;

    /// <summary>Створює сховище для вказаної папки.</summary>
    /// <param name="directory">Папка зі спрайтами.</param>
    public JsonSpriteRepository(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        this.directory = directory;
    }

    /// <inheritdoc />
    public IReadOnlyList<Sprite> LoadAll()
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Sprites folder not found: {directory}");
        }

        // LINQ: усі .json-файли папки, відсортовані за іменем, і кожен перетворюється на спрайт.
        List<Sprite> sprites = Directory.EnumerateFiles(directory, "*.json")
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(ReadFile)
            .ToList();

        if (sprites.Count == 0)
        {
            throw new InvalidDataException($"No sprite files (*.json) found in {directory}");
        }

        return sprites;
    }

    /// <summary>Зберігає спрайт у файл "назва.json" (серіалізація).</summary>
    /// <param name="sprite">Спрайт для збереження.</param>
    public void Save(Sprite sprite) => SaveAs(sprite, sprite.Name + ".json");

    /// <summary>Зберігає спрайт у файл із заданим іменем (потрібно кешу, де в імені файлу є розмір спрайта).</summary>
    /// <param name="sprite">Спрайт для збереження.</param>
    /// <param name="fileName">Ім'я файлу (з розширенням).</param>
    public void SaveAs(Sprite sprite, string fileName)
    {
        ArgumentNullException.ThrowIfNull(sprite);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(sprite.ToData(), GameJsonContext.Default.SpriteData);
        File.WriteAllText(Path.Combine(directory, fileName), json, Encoding.UTF8);
    }

    /// <summary>Читає один файл: текст -> десеріалізація в SpriteData -> перевірений Sprite.</summary>
    /// <param name="path">Шлях до JSON-файлу.</param>
    /// <returns>Перевірений спрайт.</returns>
    /// <exception cref="InvalidDataException">Якщо файл не є правильним JSON-спрайтом.</exception>
    public static Sprite ReadFile(string path)
    {
        string fileName = Path.GetFileName(path);

        try
        {
            string json = File.ReadAllText(path, Encoding.UTF8);

            SpriteData data = JsonSerializer.Deserialize(json, GameJsonContext.Default.SpriteData)
                              ?? throw new InvalidDataException("the file is empty");

            return Sprite.FromData(data);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Sprite file '{fileName}' is not valid JSON: {ex.Message}", ex);
        }
        catch (InvalidDataException ex)
        {
            throw new InvalidDataException($"Sprite file '{fileName}': {ex.Message}", ex);
        }
    }
}
