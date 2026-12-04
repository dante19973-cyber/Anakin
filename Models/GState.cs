namespace ConsoleApp3;

/// <summary>Стан гри.</summary>
public enum GState
{
    /// <summary>Гра триває.</summary>
    Start,
    /// <summary>Усіх привидів спіймано.</summary>
    Won,
    /// <summary>Такти закінчились, а привиди лишились.</summary>
    Lost,
    /// <summary>Гравець вийшов із гри достроково.</summary>
    Quit

}