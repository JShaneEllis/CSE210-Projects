using System;

class Program
{
    static void Main(string[] args)
    {
        
        Video v1 = new Video();
        v1._author = "Justin Kay";
        v1._title = "How to read a report.";
        v1._lenght = 120;
        Comment c1 = new Comment();
        c1.AddComment("John Smith", "This was well done.");
        c1.AddComment("Brandon Jones", "I like how you explain things.");
        c1.AddComment("David King","I hope you make more videos.");
        int count = c1.GetnumberComments();
        string display = v1.GetDisplayText();
        string displayComment = c1.GetDisplayText();
        Console.Clear();
        Console.WriteLine($"{display}"); 
        Console.WriteLine($"Comment count: {count}");
        Console.WriteLine($"Comments:\n{displayComment}");

        Video v2 = new Video();
        v2._author = "Shane Ellis";
        v2._title = "How to program in C#.";
        v2._lenght = 240;
        Comment c2 = new Comment();
        c2.AddComment("Brittany Kay", "I like your video style");
        c2.AddComment("Eliza Penfold", "I like how you presented things.");
        c2.AddComment("Noah Ellis","Please make more videos.");
        c2.AddComment("Elaine Staley","Thank you for the video.");
        count = c2.GetnumberComments();
        display = v2.GetDisplayText();
        displayComment = c2.GetDisplayText();
        Console.WriteLine($"{display}");
        Console.WriteLine($"Comment count: {count}"); 
        Console.WriteLine($"{displayComment}");
        
        Video v3 = new Video();
        v3._author = "Ethan Ellis";
        v3._title = "How to program in python.";
        v3._lenght = 240;
        Comment c3 = new Comment();
        c3.AddComment("Kate Kay", "The way your voice is, I could listen all day.");
        c3.AddComment("Gabe Ellis", "What kind of equment do you use?");
        c3.AddComment("Emery Fray","Please make a video about lists.");
        count = c3.GetnumberComments();
        display = v3.GetDisplayText();
        displayComment = c3.GetDisplayText();
        Console.WriteLine($"{display}");
        Console.WriteLine($"Comment count: {count}"); 
        Console.WriteLine($"{displayComment}");
        
    }
}