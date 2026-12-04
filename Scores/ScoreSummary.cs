namespace ConsoleApp3;

/// <summary>
/// Підсумкова статистика за всі зіграні партії. Структура: невеликий набір чисел,
/// який обчислюється запитами LINQ і лише показується.
/// </summary>
public readonly struct ScoreSummary
{
    /// <summary>Скільки партій зіграно.</summary>
    public int Games { get; }

    /// <summary>Скільки з них виграно.</summary>
    public int Wins { get; }

    /// <summary>Найкращий рахунок.</summary>
    public int BestScore { get; }

    /// <summary>Середній рахунок.</summary>
    public double AverageScore { get; }

    /// <summary>Створює статистику з готових значень.</summary>
    /// <param name="games">Скільки партій зіграно.</param>
    /// <param name="wins">Скільки виграно.</param>
    /// <param name="bestScore">Найкращий рахунок.</param>
    /// <param name="averageScore">Середній рахунок.</param>
    public ScoreSummary(int games, int wins, int bestScore, double averageScore)
    {
        Games = games;
        Wins = wins;
        BestScore = bestScore;
        AverageScore = averageScore;
    }
}
