using System.Media;

namespace CybersecurityAwarenessChatbot;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Cybersecurity Awareness Chatbot";

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ── 1. greeting 
        PlayGreeting();

        // ── 2. logo 
        AsciiArt.Display();

        // ── 3. welcome banner 
        UIHelper.PrintDivider();
        UIHelper.PrintColored("  Welcome to the Cybersecurity Awareness Chatbot!", ConsoleColor.White);
        UIHelper.PrintDivider();
        UIHelper.PrintBlankLine();

        //  4. Collect u name 
        UIHelper.TypeWrite("  Please enter your name to get started:", ConsoleColor.Yellow, 20);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  >> ");
        string? userName = Console.ReadLine()?.Trim();
        Console.ResetColor();

        if (string.IsNullOrWhiteSpace(userName))
        {
            userName = "User";
        }

        UIHelper.PrintBlankLine();
        UIHelper.PrintDivider();
        UIHelper.TypeWrite($"  Hello, {userName}! I'm your Cybersecurity Awareness Assistant.", ConsoleColor.Cyan, 20);
        UIHelper.TypeWrite("  Type 'exit' at any time to quit.", ConsoleColor.DarkGray, 15);
        UIHelper.PrintDivider();
        UIHelper.PrintBlankLine();

        // chatb loop
        Chatbot chatbot = new Chatbot();

        while (true)
        {
            // user prompt
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  {userName} >> ");
            Console.ResetColor();

            string? userInput = Console.ReadLine();
            UIHelper.PrintBlankLine();

            if (userInput?.Trim().ToLower() == "exit")
            {
                UIHelper.PrintDivider();
                UIHelper.TypeWrite($"  Goodbye, {userName}! Stay safe and secure online.", ConsoleColor.Cyan, 20);
                UIHelper.PrintDivider();
                break;
            }

            // shvwing responses
            string response = chatbot.GetResponse(userInput ?? string.Empty, userName);

            UIHelper.PrintBotLabel();           // writes "  [BOT] " inline (no newline)
            UIHelper.TypeWrite(response, ConsoleColor.Green, 15);

            UIHelper.PrintBlankLine();
            UIHelper.PrintThinDivider();
            UIHelper.PrintBlankLine();
        }
    }

// helps
    private static void PlayGreeting()
    {
        try
        {
            
            string wavPath = "GreetingVoice.wav";

            if (File.Exists(wavPath))
            {
                using SoundPlayer player = new SoundPlayer(wavPath);
                player.PlaySync();   // blocks until the WAV file has finished playing
            }
            else
            {
                UIHelper.PrintWarning("greeting.wav not found — skipping audio greeting.");
                UIHelper.PrintBlankLine();
            }
        }
        catch (Exception ex)
        {
            UIHelper.PrintWarning($"Could not play greeting sound: {ex.Message}");
            UIHelper.PrintBlankLine();
        }
    }
}