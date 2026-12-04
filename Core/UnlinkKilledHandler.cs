namespace ConsoleApp3;

/// <summary>Делегат: описує сигнатуру методів, які можуть підписатись на подію вбивства привида.</summary>
/// <param name="unlink">Привид, якого щойно спіймали.</param>
/// <param name="points">Скільки очок отримано за нього.</param>
public delegate void UnlinkKilledHandler(Unlink unlink,int points);
