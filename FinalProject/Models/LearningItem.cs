namespace FinalProject.Models
{
    public abstract class LearningItem
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Translation { get; set; }
        public string Level { get; set; }


        public abstract string GetInfo();
    }
}
