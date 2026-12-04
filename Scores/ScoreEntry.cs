using System.Text.Json.Serialization;

namespace ConsoleApp3;

/// <summary>
/// Запис про одну зіграну партію (рядок таблиці рекордів). Це record: незмінний об'єкт-дані,
/// який зручно серіалізувати в JSON і порівнювати за значеннями полів.
/// </summary>
/// <param name="Player">Ім'я гравця.</param>
/// <param name="Score">Рахунок.</param>
/// <param name="UnlinksKilled">Скільки привидів спіймано.</param>
/// <param name="Steps">Скільки кроків зроблено.</param>
/// <param name="Result">Чим закінчилась партія (перемога чи поразка); у файлі зберігається словом, а не числом.</param>
/// <param name="PlayedAt">Коли зіграно.</param>
public sealed record ScoreEntry(
    string Player,
    int Score,
    int UnlinksKilled,
    int Steps,
    [property: JsonConverter(typeof(JsonStringEnumConverter<GState>))] GState Result,
    DateTime PlayedAt);
