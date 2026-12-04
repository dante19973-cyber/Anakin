namespace ConsoleApp3;

/// <summary>
/// Кеш готових спрайтів. Перетворення великого малюнка на спрайт займає час,
/// тому результат зберігається й при наступних запусках береться з кешу.
/// </summary>
public interface ISpriteCache
{
    /// <summary>
    /// Шукає спрайт у кеші.
    /// </summary>
    /// <param name="name">Назва спрайта.</param>
    /// <param name="width">Ширина спрайта в пікселях.</param>
    /// <param name="height">Висота спрайта в пікселях.</param>
    /// <param name="sourceWrittenUtc">Коли востаннє змінювали вихідний малюнок: старіший кеш недійсний.</param>
    /// <param name="sprite">Знайдений спрайт.</param>
    /// <returns>true, якщо в кеші є актуальний спрайт.</returns>
    bool TryGet(string name, int width, int height, DateTime sourceWrittenUtc, out Sprite? sprite);

    /// <summary>Кладе спрайт у кеш. Помилка запису не є критичною: наступного разу малюнок просто перетворюється знову.</summary>
    /// <param name="sprite">Спрайт, який треба зберегти.</param>
    void Put(Sprite sprite);
}
