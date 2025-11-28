using FinalProject.Interfaces;
using FinalProject.Services;
using FinalProject.ConsoleApps;
class Program
{
    static void Main()
    {
        IWordService wordService = new WordService();
        IPhraseService phraseService = new PhraseService();

        WordConsoleApp wordApp = new WordConsoleApp(wordService);
        PhraseConsoleApp phraseApp = new PhraseConsoleApp(phraseService);

        bool running = true;

        while (running)
        {
            Console.WriteLine("--- Language Learning App ---");
            Console.WriteLine("1. Word Module (vocabulary)");
            Console.WriteLine("2. Phrase Module (useful sentences)");
            Console.WriteLine("3. Exit");
            Console.Write("Enter an option: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    wordApp.Run();
                    break;
                case "2":
                    phraseApp.Run();
                    break;
                case "3":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Wrong Option");
                    break;
            }

            Console.WriteLine();
        }
    }
}
