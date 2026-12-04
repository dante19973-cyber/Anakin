namespace ConsoleApp3;

/// <summary>
/// Дані спрайта в тому вигляді, в якому вони лежать у JSON-файлі (DTO - об'єкт для перенесення даних).
/// Саме цей клас серіалізується й десеріалізується; готовий до малювання спрайт
/// (<see cref="Sprite"/>) будується вже з нього й перевіряє дані.
/// </summary>
/// <remarks>
/// Приклад файлу:
/// { "name": "anakin1", "width": 2, "height": 2,
///   "rows": [ "#FF0000 -", "#C19671 #8D6238" ] }
/// Кожен рядок - це піксельний рядок: кольори "#RRGGBB" через пробіл, а "-" означає прозорий піксель.
/// </remarks>
public sealed class SpriteData
{
    /// <summary>Назва спрайта (за нею гра відрізняє кадри Anakin від варіантів привидів).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ширина в пікселях.</summary>
    public int Width { get; set; }

    /// <summary>Висота в пікселях (парна: символ "▀" малює одразу два пікселі).</summary>
    public int Height { get; set; }

    /// <summary>Піксельні рядки зверху вниз.</summary>
    public string[] Rows { get; set; } = Array.Empty<string>();
}
