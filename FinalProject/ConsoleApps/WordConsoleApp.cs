using FinalProject.Interfaces;
using System;
using System.Collections.Generic;

namespace FinalProject.ConsoleApps
{
    public class WordConsoleApp
    {
        private IWordService _service;

        public WordConsoleApp(IWordService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("--- Word Management ---");
                Console.WriteLine("1. Add Word");
                Console.WriteLine("2. Get All Words");
                Console.WriteLine("3. View Word Details (by Id)");
                Console.WriteLine("4. Show Words by Language & Category");
                Console.WriteLine("5. Search Word (text contains)");
                Console.WriteLine("6. Update Word");
                Console.WriteLine("7. Delete Word");
                Console.WriteLine("8. Practice Quiz");
                Console.WriteLine("9. Show Statistics");
                Console.WriteLine("10. Back");
                Console.Write("Enter an option: ");

                string input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        AddWord();
                        break;
                    case "2":
                        GetAllWords();
                        break;
                    case "3":
                        GetWordById();
                        break;
                    case "4":
                        ShowWordsByLanguageAndCategory();
                        break;
                    case "5":
                        SearchWordsByText();
                        break;
                    case "6":
                        UpdateWord();
                        break;
                    case "7":
                        DeleteWord();
                        break;
                    case "8":
                        PracticeQuiz();
                        break;
                    case "9":
                        _service.PrintStatistics();
                        break;
                    case "10":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Wrong Option");
                        break;
                }

                Console.WriteLine();
            }
        }

        private void AddWord()
        {
            Console.Write("Enter foreign word: ");
            string foreign = Console.ReadLine();

            Console.Write("Enter translation: ");
            string translation = Console.ReadLine();

            Console.Write("Enter language: ");
            string language = Console.ReadLine();

            Console.Write("Enter level (e.g. A1, A2, B1): ");
            string level = Console.ReadLine();

            Console.Write("Enter category (e.g. Food, Animals, Travel): ");
            string category = Console.ReadLine();

            _service.Create(new Word
            {
                ForeignWord = foreign,
                Translation = translation,
                Language = language,
                Level = level,
                Category = category,
                TimesAsked = 0,
                TimesCorrect = 0
            });
        }

        private void GetAllWords()
        {
            List<Word> words = _service.GetAll();

            if (words.Count == 0)
            {
                Console.WriteLine("No words found.");
                return;
            }

            foreach (Word item in words)
            {
                Console.WriteLine(item.GetInfo());
            }
        }

        private void GetWordById()
        {
            Console.Write("Enter Id: ");
            int id = int.Parse(Console.ReadLine());

            try
            {
                Word word = _service.Get(id);
                Console.WriteLine(word.GetInfo());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowWordsByLanguageAndCategory()
        {
            Console.Write("Enter language: ");
            string language = Console.ReadLine();

            Console.Write("Enter category (or leave empty for all): ");
            string category = Console.ReadLine();

            List<Word> allWords = _service.GetAll();

            List<Word> filtered = allWords
                .FindAll(x =>
                    x.Language != null &&
                    x.Language.ToLower() == language.ToLower() &&
                    (string.IsNullOrEmpty(category) ||
                     x.Category != null && x.Category.ToLower() == category.ToLower())
                );

            if (filtered.Count == 0)
            {
                Console.WriteLine("No words found for this language/category.");
                return;
            }

            Console.WriteLine("Words found:");
            foreach (Word item in filtered)
            {
                Console.WriteLine(item.GetInfo());
            }
        }


        private void SearchWordsByText()
        {
            Console.Write("Enter keyword to search: ");
            string keyword = Console.ReadLine().ToLower();

            List<Word> all = _service.GetAll();

            List<Word> filtered = all.FindAll(x =>
                x.ForeignWord != null && x.ForeignWord.ToLower().Contains(keyword) ||
                x.Translation != null && x.Translation.ToLower().Contains(keyword)
            );

            if (filtered.Count == 0)
            {
                Console.WriteLine("No matching words found.");
                return;
            }

            Console.WriteLine("Matching words:");
            foreach (Word item in filtered)
            {
                Console.WriteLine(item.GetInfo());
            }
        }

        private void UpdateWord()
        {
            Console.Write("Enter Id to update: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("New foreign word: ");
            string foreign = Console.ReadLine();

            Console.Write("New translation (English): ");
            string translation = Console.ReadLine();

            Console.Write("New language: ");
            string language = Console.ReadLine();

            Console.Write("New level: ");
            string level = Console.ReadLine();

            Console.Write("New category: ");
            string category = Console.ReadLine();

            _service.Update(id, new Word
            {
                ForeignWord = foreign,
                Translation = translation,
                Language = language,
                Level = level,
                Category = category
            });
        }

        private void DeleteWord()
        {
            Console.Write("Enter Id to delete: ");
            int id = int.Parse(Console.ReadLine());
            _service.Delete(id);
        }

        private void PracticeQuiz()
        {
            Console.Write("Enter language to practice: ");
            string language = Console.ReadLine();

            Console.Write("Enter category to practice (or leave empty for all): ");
            string category = Console.ReadLine();

            Console.Write("How many questions: ");
            int count = int.Parse(Console.ReadLine());

            int score = 0;
            List<Word> wrongWords = new List<Word>();

            for (int i = 0; i < count; i++)
            {
                Word word = _service.GetRandom(language, category);

                if (word == null)
                {
                    Console.WriteLine("No words found for this language/category. Add words first.");
                    return;
                }

                Console.Write($"{i + 1}. Translate: {word.ForeignWord} -> ");
                string answer = Console.ReadLine();

                bool correct = answer.Trim().ToLower() == word.Translation.ToLower();

                _service.RegisterAnswer(word.Id, correct);

                if (correct)
                {
                    Console.WriteLine("Correct");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Wrong. Correct answer: {word.Translation}");
                    wrongWords.Add(word);
                }

                Console.WriteLine();
            }

            Console.WriteLine($"Quiz finished. Score: {score}/{count}");

            if (wrongWords.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Review your mistakes:");
                foreach (Word w in wrongWords)
                {
                    Console.WriteLine($"{w.ForeignWord} -> {w.Translation} | {w.Language}, {w.Level}, {w.Category}");
                }
            }
            else
            {
                Console.WriteLine("Perfect! No mistakes");
            }
        }
    }
}
