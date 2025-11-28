namespace FinalProject.Models
{
    public class Phrase : LearningItem
    {
        public string ForeignSentence { get; set; }

        public override string GetInfo()
        {
            return $"{Id}. {ForeignSentence} -> {Translation} | {Language}, {Level}";
        }
    }
}
