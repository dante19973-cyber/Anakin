namespace ConsoleApp3;

/// <summary>
/// Узагальнені методи розширення для списків: вибір випадкового елемента та вибір елемента по колу.
/// Працюють з будь-яким типом елементів (напрямки, імена, кольори тощо).
/// </summary>
public static class ListExtensions
{
    /// <summary>Повертає випадковий елемент списку.</summary>
    /// <typeparam name="T">Тип елементів списку.</typeparam>
    /// <param name="items">Список, з якого вибираємо.</param>
    /// <param name="random">Генератор випадкових чисел.</param>
    /// <returns>Випадково обраний елемент.</returns>
    /// <exception cref="InvalidOperationException">Якщо список порожній.</exception>
    public static T PickRandom<T>(this IReadOnlyList<T> items, Random random)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(random);
        if (items.Count == 0)
        {
            throw new InvalidOperationException("List with out elements");
        }

        return items[random.Next(items.Count)];
    }

    /// <summary>
    /// Повертає елемент за індексом «по колу»: після останнього знову береться перший.
    /// Корисно, коли привидів більше, ніж імен чи кольорів у налаштуваннях.
    /// </summary>
    /// <typeparam name="T">Тип елементів списку.</typeparam>
    /// <param name="items">Список, з якого вибираємо.</param>
    /// <param name="index">Індекс; може бути більшим за розмір списку або від'ємним.</param>
    /// <returns>Елемент списку з індексом, приведеним до діапазону списку.</returns>
    /// <exception cref="InvalidOperationException">Якщо список порожній.</exception>
    public static T GetCycle<T>(this IReadOnlyList<T> items, int index)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new InvalidOperationException("List with out elements");
        }

        int wrapped = ((index % items.Count) + items.Count) % items.Count;
        return items[wrapped];
    }
}