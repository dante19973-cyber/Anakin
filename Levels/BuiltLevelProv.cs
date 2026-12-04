namespace ConsoleApp3;

/// <summary>Постачальник вбудованого лабіринту: карта зберігається прямо в коді.</summary>
public sealed class BuiltLevelProv: ILevelProv
{
    /// <summary>Назва вбудованого лабіринту.</summary>
    private const string LevelName = "First";
    
    /// <summary>Текстовий опис лабіринту: «#» - стіна, пробіл - прохід, «A» - старт гравця, «U» - старт привида.</summary>
    private static readonly string[] Layout=
    {
        "#####################",
        "#U        #        U#",
        "# ### ### # ### ### #",
        "#                   #",
        "# ### # ##### # ### #",
        "#     #       #     #",
        "##### # ##### # #####",
        "#         A         #",
        "##### # ##### # #####",
        "#     #       #     #",
        "# ### # ##### # ### #",
        "#                   #",
        "# ### ### # ### ### #",
        "#U        #        U#",
        "#####################"
    };

    /// <inheritdoc />
    public GMap Load() => new GMap(LevelName, Layout);
}