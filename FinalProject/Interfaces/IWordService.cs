namespace FinalProject.Interfaces
{
    public interface IWordService
    {
        void Create(Word word);
        List<Word> GetAll();
        Word Get(int id);
        void Update(int id, Word word);
        void Delete(int id);

        Word GetRandom(string language, string category);
        void RegisterAnswer(int id, bool correct);
        void PrintStatistics();
    }
}
