namespace ConsoleApp3;

/// <summary>
/// Абстракція "малювальника клітинок": як саме виглядає одна клітинка лабіринту.
/// Є дві реалізації: <see cref="SpritePainter"/> (малюнки) і <see cref="SymbolPainter"/> (символи).
/// <see cref="ConsoleRender"/> лише розкладає клітинки по екрану й не знає, чим вони намальовані.
/// </summary>
public interface ICellPainter
{
    /// <summary>Скільки символів консолі займає клітинка по ширині.</summary>
    int CellWidth { get; }

    /// <summary>Скільки рядків консолі займає клітинка по висоті.</summary>
    int CellHeight { get; }

    /// <summary>Малює стіну в клітинці з лівим верхнім кутом (left, top) у координатах консолі.</summary>
    /// <param name="left">Колонка консолі лівого верхнього кута клітинки.</param>
    /// <param name="top">Рядок консолі лівого верхнього кута клітинки.</param>
    void DrawWall(int left, int top);

    /// <summary>Малює порожню підлогу (стирає те, що було в клітинці).</summary>
    /// <param name="left">Колонка консолі лівого верхнього кута клітинки.</param>
    /// <param name="top">Рядок консолі лівого верхнього кута клітинки.</param>
    void DrawFloor(int left, int top);

    /// <summary>Малює гравця. <paramref name="frame"/> - номер такту, за ним обирається кадр анімації.</summary>
    /// <param name="left">Колонка консолі лівого верхнього кута клітинки.</param>
    /// <param name="top">Рядок консолі лівого верхнього кута клітинки.</param>
    /// <param name="anakin">Гравець.</param>
    /// <param name="frame">Номер такту (за ним обирається кадр анімації).</param>
    void DrawAnakin(int left, int top, Anakin anakin, int frame);

    /// <summary>Малює привида. <paramref name="index"/> - його номер у списку, за ним обирається варіант вигляду.</summary>
    /// <param name="left">Колонка консолі лівого верхнього кута клітинки.</param>
    /// <param name="top">Рядок консолі лівого верхнього кута клітинки.</param>
    /// <param name="unlink">Привид.</param>
    /// <param name="index">Номер привида в списку (за ним обирається варіант вигляду).</param>
    void DrawUnlink(int left, int top, Unlink unlink, int index);
}
