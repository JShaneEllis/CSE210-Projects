using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment = new Assignment("Shane Ellis", "Multipication");
        string summary = assignment.GetSummary();
        Console.Clear();
        Console.WriteLine(summary);
        
        MathAssignment math1 = new MathAssignment("Ethan Ellis", "Frations", "7.3", "8-19");
        string mathSummary = math1.GetHomeWorkList();
        Console.WriteLine();
        Console.WriteLine(mathSummary);
    
        WritingAssignment w1 = new WritingAssignment("Eliza Penfold", "Europen History", "The Causes of the French Revolution");
        string writingSummary = w1.GetWritingInformation();
        Console.WriteLine();
        Console.WriteLine(writingSummary);

    }
}