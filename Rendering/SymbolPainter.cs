namespace ConsoleApp3;

/// <summary>
/// Запасний малювальник: кожна клітинка - один символ (стіна █, гравець ●, привид ☻).
/// Працює в будь-якому вікні та будь-якій консолі, тому використовується, коли спрайти недоступні
/// або вікно замале для них.
/// </summary>
public sealed class SymbolPainter : ICellPainter
{
    /// <inheritdoc />
    public int CellWidth => 1;

    /// <inheritdoc />
    public int CellHeight => 1;

    /// <inheritdoc />
    public void DrawWall(int left, int top) => SafeConsole.WriteAt(left, top, "█", ConsoleColor.DarkBlue);

    /// <inheritdoc />
    public void DrawFloor(int left, int top) => SafeConsole.WriteAt(left, top, " ", ConsoleColor.Gray);

    /// <inheritdoc />
    public void DrawAnakin(int left, int top, Anakin anakin, int frame)
    {
        SafeConsole.WriteAt(left, top, anakin.Symbol.ToString(), anakin.Color);
    }

    /// <inheritdoc />
    public void DrawUnlink(int left, int top, Unlink unlink, int index)
    {
        SafeConsole.WriteAt(left, top, unlink.Symbol.ToString(), unlink.Color);
    }
}
