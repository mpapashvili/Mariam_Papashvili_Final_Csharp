using FinalProject.Interfaces;
using FinalProject.Models;

namespace FinalProject.ConsoleApps
{
    public class PhraseConsoleApp
    {
        private IPhraseService _service;

        public PhraseConsoleApp(IPhraseService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("--- Phrase Management ---");
                Console.WriteLine("1. Add Phrase");
                Console.WriteLine("2. Get All Phrases");
                Console.WriteLine("3. View Phrase Details (by Id)");
                Console.WriteLine("4. Show Phrases by Language");
                Console.WriteLine("5. Search Phrase (text contains)");
                Console.WriteLine("6. Update Phrase");
                Console.WriteLine("7. Delete Phrase");
                Console.WriteLine("8. Back");
                Console.Write("Enter an option: ");

                string input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        AddPhrase();
                        break;
                    case "2":
                        GetAllPhrases();
                        break;
                    case "3":
                        GetPhraseById();
                        break;
                    case "4":
                        ShowPhrasesByLanguage();
                        break;
                    case "5":
                        SearchPhrasesByText();
                        break;
                    case "6":
                        UpdatePhrase();
                        break;
                    case "7":
                        DeletePhrase();
                        break;
                    case "8":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Wrong Option");
                        break;
                }

                Console.WriteLine();
            }
        }

        private void AddPhrase()
        {
            Console.Write("Enter phrase text (foreign): ");
            string text = Console.ReadLine();

            Console.Write("Enter translation: ");
            string translation = Console.ReadLine();

            Console.Write("Enter language: ");
            string language = Console.ReadLine();

            Console.Write("Enter level (e.g. A1, A2, B1): ");
            string level = Console.ReadLine();

            _service.Create(new Phrase
            {
                ForeignSentence = text,
                Translation = translation,
                Language = language,
                Level = level
            });
        }

        private void GetAllPhrases()
        {
            List<Phrase> phrases = _service.GetAll();

            if (phrases.Count == 0)
            {
                Console.WriteLine("No phrases found.");
                return;
            }

            foreach (Phrase item in phrases)
            {
                Console.WriteLine(item.GetInfo());
            }
        }

        private void GetPhraseById()
        {
            Console.Write("Enter Id: ");
            int id = int.Parse(Console.ReadLine());

            try
            {
                Phrase phrase = _service.Get(id);
                Console.WriteLine(phrase.GetInfo());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowPhrasesByLanguage()
        {
            Console.Write("Enter language: ");
            string language = Console.ReadLine();

            List<Phrase> allPhrases = _service.GetAll();

            List<Phrase> filtered = allPhrases.FindAll(x =>
                x.Language != null &&
                x.Language.ToLower() == language.ToLower()
            );

            if (filtered.Count == 0)
            {
                Console.WriteLine("No phrases found for this language.");
                return;
            }

            Console.WriteLine($"Phrases in {language}:");
            foreach (Phrase item in filtered)
            {
                Console.WriteLine(item.GetInfo());
            }
        }


        private void SearchPhrasesByText()
        {
            Console.Write("Enter keyword to search: ");
            string keyword = Console.ReadLine().ToLower();

            List<Phrase> all = _service.GetAll();

            List<Phrase> filtered = all.FindAll(x => x.ForeignSentence != null && x.ForeignSentence.ToLower().Contains(keyword)
            );

            if (filtered.Count == 0)
            {
                Console.WriteLine("No matching phrases found.");
                return;
            }

            Console.WriteLine("Matching phrases:");
            foreach (var item in filtered)
            {
                Console.WriteLine(item.GetInfo());
            }
        }

        private void UpdatePhrase()
        {
            Console.Write("Enter Id to update: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("New phrase text (foreign): ");
            string text = Console.ReadLine();

            Console.Write("New translation (English): ");
            string translation = Console.ReadLine();

            Console.Write("New language: ");
            string language = Console.ReadLine();

            Console.Write("New level: ");
            string level = Console.ReadLine();

            _service.Update(id, new Phrase
            {
                ForeignSentence = text,
                Translation = translation,
                Language = language,
                Level = level
            });
        }

        private void DeletePhrase()
        {
            Console.Write("Enter Id to delete: ");
            int id = int.Parse(Console.ReadLine());
            _service.Delete(id);
        }
    }
}
