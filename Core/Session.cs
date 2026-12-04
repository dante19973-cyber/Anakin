namespace ConsoleApp3;

/// <summary>
/// Одна партія гри: лабіринт, гравець, привиди та правила (рух, зіткнення, перемога чи поразка).
/// Клас нічого не знає про консоль чи клавіатуру, а про важливі події повідомляє підписникам через події.
/// Агрегує карту, гравця та привидів: вони створюються поза класом і передаються в конструктор.
/// </summary>
public class Session
{
    /// <summary>
    /// Подія: гравець спіймав привида. Сесія лише піднімає її, а що з нею робити (показати текст, зіграти звук), вирішують підписники.
    /// </summary>
    public event UnlinkKilledHandler? UnlinkKilled;
    /// <summary>
    /// Подія: стан гри змінився (перемога, поразка, вихід). Тип - вбудований делегат <c>Action&lt;GState&gt;</c>.
    /// </summary>
    public event Action<GState>? StateChanged;
    /// <summary>Лабіринт партії.</summary>
    public GMap Map { get; }
    /// <summary>Гравець.</summary>
    public Anakin Anakin { get; }
    /// <summary>Усі привиди (і спіймані, і ні).</summary>
    public IReadOnlyList<Unlink> Unlinks { get; }
    /// <summary>Поточний стан партії.</summary>
    public GState State { get; private set; }
    /// <summary>Скільки тактів уже минуло.</summary>
    public int MoveCnt { get; private set; }
    /// <summary>Скільки тактів дається на партію.</summary>
    public int MoveLimit { get; }

    /// <summary>Створює партію.</summary>
    /// <param name="map">Лабіринт.</param>
    /// <param name="anakin">Гравець.</param>
    /// <param name="unlinks">Привиди.</param>
    /// <param name="moveLimit">Ліміт тактів: коли він вичерпаний, партія програна.</param>
    /// <exception cref="ArgumentNullException">Якщо карта, гравець чи список привидів не задані.</exception>
    public Session(GMap map, Anakin anakin, IReadOnlyList<Unlink> unlinks, int moveLimit)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(anakin);
        ArgumentNullException.ThrowIfNull(unlinks);

        Map = map;
        Anakin = anakin;
        Unlinks = unlinks;
        MoveLimit = moveLimit;
        MoveCnt = 0;
        State = GState.Start;
    }

    /// <summary>Один такт гри: рух гравця, рух привидів, перевірка зіткнень і умов завершення.</summary>
    /// <param name="direction">Новий напрямок від гравця або <see cref="Direct.None"/>, якщо клавішу не натиснуто.</param>
    public void Move(Direct direction)
    {
        if (State != GState.Start)
        {
            return;
        }

        MoveCnt++;

        Anakin.RememberPosition();
        ForEachActiveUnlink(unlink => unlink.RememberPosition());

        if (direction != Direct.None)
        {
            Anakin.SetRDirection(direction);
        }
        Anakin.Update(Map);

        ForEachActiveUnlink(unlink => unlink.Update(Map, Anakin.Position));

        ResCollision();
        EvState();
    }

    /// <summary>Гравець вийшов із гри: переводить партію в стан <see cref="GState.Quit"/>, якщо вона ще триває.</summary>
    public void Quit()
    {
        if (State == GState.Start)
        {
            SetState(GState.Quit);
        }
    }

    /// <summary>Скільки привидів іще не спіймано.</summary>
    /// <returns>Кількість активних привидів.</returns>
    public int GetActUnlink() => Unlinks.Count(unlink => unlink.IsActive);

    /// <summary>
    /// Ловить усіх привидів, з якими гравець зіткнувся на цьому такті, і піднімає подію <see cref="UnlinkKilled"/>.
    /// </summary>
    private void ResCollision()
    {
        ForEachActiveUnlink(unlink =>
        {
            if (HasCollided(unlink))
            {
                Anakin.KillUnlink(unlink);
                
                UnlinkKilled?.Invoke(unlink, unlink.PointsValue);
            }
        });
    }

    /// <summary>
    /// Чи зіткнулись гравець і привид: це або одна й та сама клітинка, або обмін місцями (інакше вони б «проскочили» один крізь одного).
    /// </summary>
    private bool HasCollided(Unlink unlink)
    {
        bool sameCell = Anakin.Position == unlink.Position;
        bool swapPlace = unlink.Position == Anakin.PrevPosition && Anakin.Position == unlink.PrevPosition;
        return sameCell || swapPlace;
    }

    /// <summary>Перевіряє умови завершення: перемога, коли привидів не лишилось; поразка, коли закінчились такти.</summary>
    private void EvState()
    {
        if (GetActUnlink() == 0)
        {
            SetState(GState.Won);
        }
        else if (MoveCnt >= MoveLimit)
        {
            SetState(GState.Lost);
        }
    }
    /// <summary>
    /// Єдине місце, де змінюється стан: так подія <see cref="StateChanged"/> піднімається при кожній зміні й не піднімається, якщо стан не змінився.
    /// </summary>
    private void SetState(GState state)
    {
        if (State == state)
        {
            return;
        }
        State = state;
        StateChanged?.Invoke(state);
    }

    /// <summary>Виконує задану дію для кожного активного привида (делегат передається як значення).</summary>
    private void ForEachActiveUnlink(Action<Unlink> action)
    {
        foreach (Unlink unlink in Unlinks)
        {
            if (unlink.IsActive)
            {
                action(unlink);
            }
        }
    }
}
