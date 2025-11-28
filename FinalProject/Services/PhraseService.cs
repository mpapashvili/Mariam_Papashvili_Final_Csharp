using FinalProject.Interfaces;
using FinalProject.Models;

namespace FinalProject.Services
{
    public class PhraseService : IPhraseService
    {
        private List<Phrase> _phrases = new List<Phrase>();
        private int _nextId = 1;

        public void Create(Phrase phrase)
        {
            try
            {
                phrase.Id = _nextId++;
                _phrases.Add(phrase);
                SaveToFile();
                Console.WriteLine("Phrase Added");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public List<Phrase> GetAll()
        {
            return _phrases;
        }

        public Phrase Get(int id)
        {
            Phrase phrase = _phrases.FirstOrDefault(x => x.Id == id);

            if (phrase == null)
            {
                throw new Exception("Phrase not found.");
            }

            return phrase;
        }


        public void Update(int id, Phrase updatePhrase)
        {
            try
            {
                Phrase phrase = Get(id);

                phrase.ForeignSentence = updatePhrase.ForeignSentence;
                phrase.Translation = updatePhrase.Translation;
                phrase.Language = updatePhrase.Language;
                phrase.Level = updatePhrase.Level;

                SaveToFile();
                Console.WriteLine("Phrase Updated");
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
                Phrase phrase = Get(id);

                _phrases.Remove(phrase);
                SaveToFile();

                Console.WriteLine("Phrase Deleted");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public PhraseService()
        {
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            try
            {
                if (!File.Exists("phrases.txt")) return;

                using FileStream fs = new FileStream("phrases.txt", FileMode.Open, FileAccess.Read);
                using StreamReader sr = new StreamReader(fs);

                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');

                    _phrases.Add(new Phrase
                    {
                        Id = int.Parse(parts[0]),
                        ForeignSentence = parts[1],
                        Translation = parts[2],
                        Language = parts[3],
                        Level = parts[4]
                    });
                }

                if (_phrases.Any())
                {
                    _nextId = _phrases.Max(x => x.Id) + 1;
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
                using FileStream fs = new FileStream("phrases.txt", FileMode.Create, FileAccess.Write);
                using StreamWriter sw = new StreamWriter(fs);

                foreach (Phrase item in _phrases)
                {
                    sw.WriteLine($"{item.Id}|{item.ForeignSentence}|{item.Translation}|{item.Language}|{item.Level}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
