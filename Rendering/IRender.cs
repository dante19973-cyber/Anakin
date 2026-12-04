namespace ConsoleApp3;

/// <summary>
/// Абстракція "екрана": усе, що бачить гравець. Game залежить від цього інтерфейсу, а не від консолі.
/// </summary>
public interface IRender
{
    /// <summary>Готує екран до гри (ховає курсор, очищає вікно).</summary>
    void Initialize();

    /// <summary>
    /// Стартовий екран: правила, керування й підказка про розмір вікна. Чекає, доки <paramref name="startRequested"/>
    /// не поверне true (гравець натиснув клавішу). Поки чекає, стежить за розміром вікна й оновлює підказку.
    /// </summary>
    /// <param name="map">Лабіринт (від нього залежить, яке вікно потрібне).</param>
    /// <param name="startRequested">Делегат-перевірка: чи вже можна починати.</param>
    void ShowStartScreen(GMap map, Func<bool> startRequested);

    /// <summary>Малює один кадр гри.</summary>
    /// <param name="session">Поточна партія.</param>
    void Render(Session session);

    /// <summary>Запам'ятовує повідомлення для рядка статусу.</summary>
    /// <param name="message">Текст повідомлення.</param>
    void ShowMessage(string message);

    /// <summary>
    /// Показує екран результату: підсумок партії, таблицю найкращих партій і статистику.
    /// </summary>
    /// <param name="session">Завершена партія.</param>
    /// <param name="topScores">Найкращі партії.</param>
    /// <param name="summary">Статистика за всі партії.</param>
    /// <param name="note">Повідомлення про проблеми зі збереженням (або null).</param>
    void ShowResult(Session session, IReadOnlyList<ScoreEntry> topScores, ScoreSummary summary, string? note);

    /// <summary>Повертає екран у звичайний стан (курсор, колір).</summary>
    void Shutdown();
}
