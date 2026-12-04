namespace ConsoleApp3;

/// <summary>
/// Гравець: Anakin полює на привидів. Рухається безперервно в обраному напрямку, доки не впреться в стіну.
/// Успадковує спільну поведінку від <see cref="Entity"/>.
/// </summary>
public sealed class Anakin : Entity
{
    /// <summary>Ім'я гравця (потрібне для таблиці результатів).</summary>
    public string PlayerName { get; }
    /// <summary>Рахунок гравця.</summary>
    public int Score { get; private set; }
    /// <summary>Скільки привидів уже спіймано.</summary>
    public int UnlinksKilled { get; private set; }
    /// <summary>
    /// Напрямок, який гравець попросив повернути. Виконується, щойно там з'явиться прохід, тож повертати можна трохи заздалегідь.
    /// </summary>
    public Direct RequestedDirect{ get; private set; }
    /// <summary>Скільки кроків зроблено (статистика).</summary>
    public int StepsMade { get; private set; }
    /// <summary>Створює гравця на стартовій позиції.</summary>
    /// <param name="startPosition">Де гравець з'являється.</param>
    /// <param name="playerName">Ім'я гравця.</param>
    /// <exception cref="ArgumentNullException">Якщо ім'я не задано.</exception>
    public Anakin(Pos startPosition, string playerName)
        : base(startPosition, GConfig.AnakinSymbol, GConfig.AnakinColor)
    {
        ArgumentNullException.ThrowIfNull(playerName);

        PlayerName = playerName;
        Score = 0;
        UnlinksKilled = 0;
        RequestedDirect = Direct.None;
        StepsMade = 0;
    }

    /// <summary>Запам'ятовує бажаний напрямок руху (за натисканням клавіші).</summary>
    /// <param name="direction">Бажаний напрямок.</param>
    public void SetRDirection(Direct direction)
    {
        RequestedDirect = direction;
    }
    /// <summary>
    /// Оновлює гравця за один такт: спершу пробує повернути в бажаний бік, а якщо не вийшло, іде далі в поточному напрямку.
    /// </summary>
    /// <param name="map">Лабіринт.</param>
    public void Update(GMap map)
    {
        if (RequestedDirect != Direct.None && TryStep(map, RequestedDirect))
        {
            RequestedDirect = Direct.None;
            StepsMade++;
            return;
        }

        if (TryStep(map, CurrentDirection))
        {
            StepsMade++;
        }
    }

    /// <summary>Ловить привида: той вибуває з гри, а гравець отримує очки.</summary>
    /// <param name="unlink">Привид, якого спіймано.</param>
    /// <exception cref="ArgumentNullException">Якщо привид не заданий.</exception>
    public void KillUnlink(Unlink unlink)
    {
        ArgumentNullException.ThrowIfNull(unlink);

        unlink.Kill();
        UnlinksKilled++;
        Score += unlink.PointsValue;
    }
}
