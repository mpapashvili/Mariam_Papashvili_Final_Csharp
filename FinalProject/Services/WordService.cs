using FinalProject.Interfaces;

namespace FinalProject.Services
{
    public class WordService : IWordService
    {
        private List<Word> _words = new List<Word>();
        private int _nextId = 1;
        private Random _random = new Random();


        public void Create(Word word)
        {
            try
            {
                word.Id = _nextId++;
                _words.Add(word);
                SaveToFile();
                Console.WriteLine("Word Added");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public List<Word> GetAll()
        {
            return _words;
        }

        public Word Get(int id)
        {
            Word word = _words.FirstOrDefault(x => x.Id == id);

            if (word == null)
            {
                throw new Exception("Word not found.");
            }

            return word;
        }


        public void Update(int id, Word updateWord)
        {
            try
            {
                Word word = Get(id);

                word.ForeignWord = updateWord.ForeignWord;
                word.Translation = updateWord.Translation;
                word.Language = updateWord.Language;
                word.Level = updateWord.Level;
                word.Category = updateWord.Category;


                SaveToFile();
                Console.WriteLine("Word Updated");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public void Delete(int id)
        {
            try
            {
                Word word = Get(id);

                _words.Remove(word);
                SaveToFile();

                Console.WriteLine("Word Deleted");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public Word GetRandom(string language, string category)
        {
            try
            {
                List<Word> list = _words.Where(x => x.Language.ToLower() == language.ToLower() 
                    && (string.IsNullOrEmpty(category) || x.Category.ToLower() == category.ToLower())).ToList();

                if (!list.Any())
                {
                    return null;
                }

                int index = _random.Next(list.Count);
                return list[index];
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }


        public void RegisterAnswer(int id, bool correct)
        {
            try
            {
                Word word = Get(id);

                word.TimesAsked++;

                if (correct)
                {
                    word.TimesCorrect++;
                }

                SaveToFile();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public void PrintStatistics()
        {
            if (!_words.Any())
            {
                Console.WriteLine("No words in the system.");
                return;
            }

            Console.WriteLine("--- Statistics ---");
            Console.WriteLine($"Total words: {_words.Count}");


            Dictionary<string, int> result = new Dictionary<string, int>();

            //ვთვლი სიტყვების რაოდენობას ენების მიხედვით
            foreach (var item in _words) 
            {
                if (result.ContainsKey(item.Language))
                {
                    result[item.Language]++;
                }
                else
                {
                    result[item.Language] = 1;
                }
            }

            Console.WriteLine("Words by Language:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }


            // ვადგენ ყველაზე რთულ სიტყვებს
            List<Word> practicedWords = _words.Where(x => x.TimesAsked > 0).ToList();

            if (practicedWords.Any())
            {
                Console.WriteLine("Hardest words (Top 3):");

                List<Word> hardest = practicedWords.OrderBy(x => x.TimesCorrect * 1.0 / x.TimesAsked).Take(3).ToList();

                foreach (var item in hardest)
                {
                    double rate = item.TimesCorrect * 1.0  / item.TimesAsked * 100;
                    Console.WriteLine($"[{item.Id}] {item.ForeignWord} -> {item.Translation} | Asked: {item.TimesAsked}, Correct: {item.TimesCorrect}, Rate: {rate:0.0}%");
                }
            }
            else
            {
                Console.WriteLine("No practiced words yet.");
            }
        }

        public WordService()
        {
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            try
            {
                if (!File.Exists("words.txt")) return;

                using FileStream fs = new FileStream("words.txt", FileMode.Open, FileAccess.Read);
                using StreamReader sr = new StreamReader(fs);

                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split('|');

                    _words.Add(new Word
                    {
                        Id = int.Parse(parts[0]),
                        ForeignWord = parts[1],
                        Translation = parts[2],
                        Language = parts[3],
                        Level = parts[4],
                        Category = parts[5],
                        TimesAsked = int.Parse(parts[6]),
                        TimesCorrect = int.Parse(parts[7])
                    });

                }

                if (_words.Any())
                {
                    _nextId = _words.Max(x => x.Id) + 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void SaveToFile()
        {
            try
            {
                using FileStream fs = new FileStream("words.txt", FileMode.Create, FileAccess.Write);
                using StreamWriter sw = new StreamWriter(fs);

                foreach (var item in _words)
                {
                    sw.WriteLine($"{item.Id}|{item.ForeignWord}|{item.Translation}|{item.Language}|{item.Level}|{item.Category}|{item.TimesAsked}|{item.TimesCorrect}");

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
