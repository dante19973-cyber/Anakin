namespace ConsoleApp3;

/// <summary>
/// Абстракція постачальника лабіринтів. Гра не знає, звідки береться карта: з коду, з файлу чи з мережі.
/// </summary>
public interface ILevelProv
{
    /// <summary>Повертає свіжий лабіринт для нової гри.</summary>
    /// <returns>Новий лабіринт.</returns>
    /// <exception cref="InvalidDataException">Якщо опис лабіринту некоректний.</exception>
    GMap Load();
}