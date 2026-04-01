namespace CybersecurityAwarenessChatbot;

public class Chatbot
{
   
    public string GetResponse(string input, string userName)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return "Please enter something so I can assist you.";
        }

        string normalized = input.Trim().ToLower();

        if (normalized == "how are you")
        {
            return $"I'm running at full capacity, {userName}! " +
                   "Always ready to help you stay safe online.";
        }

        if (normalized is "what's your purpose" or "what is your purpose")
        {
            return $"My purpose is to raise cybersecurity awareness, {userName}. " +
                   "I educate users on password safety, phishing attacks, " +
                   "and safe browsing practices so you can protect yourself in the digital world.";
        }

        if (normalized == "what can i ask you about")
        {
            return $"Here are the cybersecurity topics you can ask me about, {userName}:\n\n" +
                   "  - Password Safety  : Creating and managing strong passwords\n" +
                   "  - Phishing         : Identifying and avoiding phishing scams\n" +
                   "  - Safe Browsing    : Tips for staying secure while online\n\n" +
                   "  You can also ask:  'how are you'  |  'what's your purpose'";
        }

        if (normalized.Contains("password"))
        {
            return $"Here are essential password safety tips, {userName}:\n\n" +
                   "  * Use at least 12 characters — mix letters, numbers, and symbols\n" +
                   "  * Never reuse the same password across different accounts\n" +
                   "  * Use a trusted password manager (e.g. Bitwarden, 1Password)\n" +
                   "  * Enable Two-Factor Authentication (2FA) wherever possible\n" +
                   "  * Avoid using personal information such as birthdays or names\n" +
                   "  * Change passwords immediately if you suspect a breach";
        }

        if (normalized.Contains("phishing"))
        {
            return $"Phishing is one of the most common cyber threats, {userName}. Stay protected:\n\n" +
                   "  * Always verify the sender's email address — watch for misspellings\n" +
                   "  * Hover over links to preview the real destination before clicking\n" +
                   "  * Be wary of urgent messages that pressure you into acting fast\n" +
                   "  * Never share passwords, PINs, or card details over email\n" +
                   "  * Look out for poor grammar and generic greetings like 'Dear User'\n" +
                   "  * Report suspicious emails to your IT team or email provider";
        }

        if (normalized.Contains("browsing") || normalized.Contains("browse"))
        {
            return $"Safe browsing habits are critical, {userName}. Here's what to do:\n\n" +
                   "  * Always look for 'https://' and the padlock icon in the address bar\n" +
                   "  * Avoid downloading files from unverified or suspicious websites\n" +
                   "  * Keep your browser, OS, and all plugins up to date\n" +
                   "  * Use a reputable antivirus or anti-malware solution\n" +
                   "  * Avoid public Wi-Fi for banking or sensitive tasks — use a VPN\n" +
                   "  * Clear your browser cache and cookies regularly";
        }

        return "I didn't quite understand that. Could you rephrase?\n" +
               "  (Try: 'password safety'  |  'phishing'  |  'safe browsing'  |  'what can I ask you about')";
    }
}