namespace CybersecurityAwarenessChatbot;

public static class UIHelper
{
    private const int DefaultTypingDelay = 25;
    private const int DividerWidth = 60;


    public static void PrintDivider(ConsoleColor color = ConsoleColor.DarkCyan)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(new string('=', DividerWidth));
        Console.ResetColor();
    }

    public static void PrintThinDivider(ConsoleColor color = ConsoleColor.DarkGray)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(new string('-', DividerWidth));
        Console.ResetColor();
    }

    
    public static void TypeWrite(string message,
                                 ConsoleColor color = ConsoleColor.White,
                                 int delay = DefaultTypingDelay)
    {
        Console.ForegroundColor = color;
        foreach (char c in message)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
        Console.WriteLine();
        Console.ResetColor();
    }

    public static void PrintColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintBlankLine() => Console.WriteLine();

   
    public static void PrintBotLabel()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("  [BOT] ");
        Console.ResetColor();
    }

    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"  [!] {message}");
        Console.ResetColor();
    }
}
