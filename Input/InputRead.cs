namespace ConsoleApp3;

/// <summary>
/// Читає команди з клавіатури: стрілки або WASD - рух, Esc - вихід. Натискання складаються в чергу, тож швидка послідовність
/// «вгору, вліво» не втрачається: за один такт виконується одна команда, решта чекає.
/// </summary>
public sealed class InputRead : IInputReader
{
    /// <summary>Таблиця відповідності клавіш напрямкам (замість довгого <c>switch</c>).</summary>
    private static readonly Dictionary<ConsoleKey, Direct> Bindings = new()
    {
        [ConsoleKey.UpArrow] = Direct.Up,
        [ConsoleKey.W] = Direct.Up,
        [ConsoleKey.DownArrow] = Direct.Down,
        [ConsoleKey.S] = Direct.Down,
        [ConsoleKey.LeftArrow] = Direct.Left,
        [ConsoleKey.A] = Direct.Left,
        [ConsoleKey.RightArrow] = Direct.Right,
        [ConsoleKey.D] = Direct.Right
    };

    /// <summary>Черга напрямків, які гравець уже натиснув, але ще не виконано.</summary>
    private readonly Queue<Direct> pendingMoves = new();
    /// <summary>Останній доданий у чергу напрямок (щоб утримання клавіші не забивало чергу копіями).</summary>
    private Direct lastQueued = Direct.None;

    /// <inheritdoc />
    public (Direct Direction, bool Quit) Read()
    {
        while (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Escape)
            {
                return (Direct.None, true);
            }

            if (Bindings.TryGetValue(key, out Direct direction))
            {
                Enqueue(direction);
            }
        }

        return (TakeNext(), false);
    }

    /// <inheritdoc />
    public bool TryReadKey()
    {
        try
        {
            if (!Console.KeyAvailable)
            {
                return false;
            }

            Console.ReadKey(true);
            return true;
        }
        catch (InvalidOperationException)
        {
            // Клавіатура недоступна (ввід перенаправлено): не чекаємо вічно.
            return true;
        }
        catch (IOException)
        {
            return true;
        }
    }

    /// <summary>
    /// Додає напрямок у чергу: повтор попереднього ігнорується, а коли черга повна, найстаріша команда витісняється новішою.
    /// </summary>
    private void Enqueue(Direct direction)
    {
        if (direction == lastQueued)
        {
            return;
        }

        if (pendingMoves.Count >= GConfig.MaxQueuedMoves)
        {
            pendingMoves.Dequeue();
        }

        pendingMoves.Enqueue(direction);
        lastQueued = direction;
    }

    /// <summary>Бере найстарішу команду з черги або повертає <see cref="Direct.None"/>, якщо черга порожня.</summary>
    private Direct TakeNext()
    {
        Direct next = pendingMoves.TryDequeue(out Direct direction) ? direction : Direct.None;

        if (pendingMoves.Count == 0)
        {
            lastQueued = Direct.None;
        }

        return next;
    }
}
