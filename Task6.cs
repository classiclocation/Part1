using System;

class Program
{
    static void Main()
    {
        Func<string, string, bool> hasWord = (text, word) =>
            text.ToLower().Contains(word.ToLower());

        Console.Write("Text: ");
        string text = Console.ReadLine();

        Console.Write("Word: ");
        string word = Console.ReadLine();

        Console.WriteLine("Found: " + hasWord(text, word));
    }
}
