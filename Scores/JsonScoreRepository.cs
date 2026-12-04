using System.Text;
using System.Text.Json;

namespace ConsoleApp3;

/// <summary>
/// Зберігає результати в JSON-файлі: десеріалізація при читанні, серіалізація при записі.
/// </summary>
public sealed class JsonScoreRepository : IScoreRepository
{
    /// <summary>Повний шлях до файлу результатів.</summary>
    private readonly string filePath;

    /// <summary>Створює сховище для вказаного файлу.</summary>
    /// <param name="filePath">Повний шлях до файлу результатів.</param>
    public JsonScoreRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        this.filePath = filePath;
    }

    /// <inheritdoc />
    public IReadOnlyList<ScoreEntry> Load()
    {
        // Перший запуск: файлу ще немає - це не помилка.
        if (!File.Exists(filePath))
        {
            return new List<ScoreEntry>();
        }

        try
        {
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            List<ScoreEntry>? entries = JsonSerializer.Deserialize(json, GameJsonContext.Default.ListScoreEntry);

            // У пошкодженому файлі можуть бути порожні елементи: відкидаємо їх запитом LINQ.
            return entries?.Where(entry => entry is not null).ToList() ?? new List<ScoreEntry>();
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Scores file is damaged: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public void Save(IReadOnlyList<ScoreEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(entries.ToList(), GameJsonContext.Default.ListScoreEntry);

        // Спершу пишемо у тимчасовий файл, потім підміняємо: якщо запис обірветься,
        // старий файл з результатами лишиться цілим.
        string tempPath = filePath + ".tmp";
        File.WriteAllText(tempPath, json, Encoding.UTF8);
        File.Move(tempPath, filePath, overwrite: true);
    }
}
