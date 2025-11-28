using FinalProject.Models;
using System.Reflection.Emit;

public class Word : LearningItem
{
    public string ForeignWord { get; set; }
    public string Category { get; set; }

    public int TimesAsked { get; set; }
    public int TimesCorrect { get; set; }

    public override string GetInfo()
    {
        return $"{Id}. {ForeignWord} -> {Translation} | {Language}, {Level}, {Category}";
    }
}
