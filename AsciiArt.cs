namespace CybersecurityAwarenessChatbot;


public static class AsciiArt
{
    // logo made with chatgpt
    public static readonly string Logo = @"
          .----.
         / .--. \
        | |    | |    
        | | () | |    
        | |    | |    
         \ '--' /     
          '----'      
          |    |      
      .---|    |---.  
      |   | __ |   |
      |   |/  \|   |      
      |   |    |   |
      '---'----'---'
";

    public static void Display()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(Logo);
        Console.ResetColor();
    }
}