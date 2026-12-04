namespace ConsoleApp3;

/// <summary>
/// Таблиця результатів: завантажує й зберігає партії через <see cref="IScoreRepository"/>
/// та обчислює рейтинг і статистику запитами LINQ. Помилки читання й запису не "валять" гру:
/// методи повертають текст помилки, який можна показати гравцеві.
/// </summary>
public sealed class ScoreBoard
{
    /// <summary>Сховище результатів (агрегація: передається ззовні).</summary>
    private readonly IScoreRepository repository;

    /// <summary>Усі відомі результати в пам'яті.</summary>
    private List<ScoreEntry> entries = new();

    /// <summary>Створює таблицю над сховищем.</summary>
    /// <param name="repository">Сховище результатів.</param>
    public ScoreBoard(IScoreRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        this.repository = repository;
    }

    /// <summary>
    /// Завантажує результати зі сховища.
    /// </summary>
    /// <returns>null, якщо все гаразд, або текст помилки.</returns>
    public string? TryLoad()
    {
        try
        {
            entries = repository.Load().ToList();
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            // Не вдалося прочитати: починаємо з порожньої таблиці, але гра триває.
            entries = new List<ScoreEntry>();
            return $"Could not read scores: {ex.Message}";
        }
    }

    /// <summary>
    /// Додає результат і зберігає таблицю.
    /// </summary>
    /// <param name="entry">Результат партії.</param>
    /// <returns>null, якщо все гаразд, або текст помилки.</returns>
    public string? TryRecord(ScoreEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        entries.Add(entry);

        try
        {
            repository.Save(entries);
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            return $"Could not save score: {ex.Message}";
        }
    }

    /// <summary>
    /// Найкращі партії: за спаданням рахунку, при рівному рахунку - з меншою кількістю кроків,
    /// далі - ранішою датою.
    /// </summary>
    /// <param name="count">Скільки найкращих партій повернути.</param>
    /// <returns>Список найкращих партій (не довший за <paramref name="count"/>).</returns>
    public IReadOnlyList<ScoreEntry> GetTop(int count)
    {
        return entries
            .OrderByDescending(entry => entry.Score)
            .ThenBy(entry => entry.Steps)
            .ThenBy(entry => entry.PlayedAt)
            .Take(Math.Max(0, count))
            .ToList();
    }

    /// <summary>Статистика за всі партії (агрегатні запити LINQ: Count, Max, Average).</summary>
    /// <returns>Кількість партій, перемоги, найкращий і середній рахунок.</returns>
    public ScoreSummary GetSummary()
    {
        if (entries.Count == 0)
        {
            return new ScoreSummary(0, 0, 0, 0);
        }

        return new ScoreSummary(
            entries.Count,
            entries.Count(entry => entry.Result == GState.Won),
            entries.Max(entry => entry.Score),
            entries.Average(entry => entry.Score));
    }

    /// <summary>Чи є виняток очікуваною помилкою сховища (а не помилкою в програмі).</summary>
    private static bool IsStorageError(Exception ex)
    {
        return ex is IOException or UnauthorizedAccessException or InvalidDataException;
    }
}
