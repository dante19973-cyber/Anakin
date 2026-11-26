using System.Text;

namespace ConsoleApp3;

public static class Program
{
    public static int Main()
    {
        int exitCode = 0;
        try
        {
            PrepCons();
            if (Console.IsInputRedirected)
            {
                return 1;
            }

            Game game = new Game(
                new ConsoleRender(),
                new InputRead(),
                new BuiltLevelProv(), () => new FleeMove());
            game.Run();
        }
        catch (InvalidDataException ex)
        {
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine($"Level error:{ex.Message}");
            exitCode = -1;
        }
        catch (Exception ex)
        {
            Console.ResetColor();
            RestoreCursor();
            Console.WriteLine();
            Console.WriteLine("Unexpected error:");
            Console.WriteLine(ex);
            exitCode = -1;
        }

        WeitForKey();
        return exitCode;
    }

    private static void WeitForKey()
    {
        if (Console.IsInputRedirected)
        {
            return;
        }

        try
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to close the window");
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
            Console.ReadKey(true);
        }
        catch (InvalidOperationException)
        {
 
        }
    }

    private static void RestoreCursor()
    {
        try
        {
            Console.CursorVisible = true;
        }
        catch (IOException)
        {

        }
        catch (PlatformNotSupportedException)
        {
            
        }
    }

    private static void PrepCons()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = GConfig.WindowTitle;
        }
        catch (IOException)
        {
            
        }
        catch(PlatformNotSupportedException)

        {
            
        }
    }
}
