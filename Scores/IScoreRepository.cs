namespace ConsoleApp3;

/// <summary>
/// Абстракція сховища результатів. ScoreBoard залежить від неї, а не від конкретного файлу.
/// </summary>
public interface IScoreRepository
{
    /// <summary>Читає всі збережені результати (порожній список, якщо їх ще немає).</summary>
    /// <returns>Список збережених результатів.</returns>
    /// <exception cref="IOException">Якщо сховище недоступне.</exception>
    /// <exception cref="InvalidDataException">Якщо дані пошкоджені.</exception>
    IReadOnlyList<ScoreEntry> Load();

    /// <summary>Записує повний список результатів.</summary>
    /// <param name="entries">Повний список результатів.</param>
    /// <exception cref="IOException">Якщо запис неможливий.</exception>
    void Save(IReadOnlyList<ScoreEntry> entries);
}
