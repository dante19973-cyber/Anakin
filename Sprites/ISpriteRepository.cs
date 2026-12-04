namespace ConsoleApp3;

/// <summary>
/// Абстракція джерела спрайтів. Гра не знає, звідки вони беруться: з PNG-малюнків, з JSON-файлів чи з мережі.
/// </summary>
public interface ISpriteRepository
{
    /// <summary>Завантажує всі спрайти зі сховища.</summary>
    /// <returns>Список спрайтів.</returns>
    /// <exception cref="IOException">Якщо сховище недоступне.</exception>
    /// <exception cref="InvalidDataException">Якщо дані пошкоджені.</exception>
    IReadOnlyList<Sprite> LoadAll();
}
