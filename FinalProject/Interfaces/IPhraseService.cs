using FinalProject.Models;

namespace FinalProject.Interfaces
{
    public interface IPhraseService
    {
        void Create(Phrase phrase);
        List<Phrase> GetAll();
        Phrase Get(int id);
        void Update(int id, Phrase phrase);
        void Delete(int id);
    }
}
