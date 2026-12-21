using System;
using System.Collections.Generic;
using System.Text;

public static class WordFrequencyGame
{
    public static Dictionary<string, int> CountWords(string text)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var word = new StringBuilder();

        foreach (char character in text)
        {
            if (char.IsLetterOrDigit(character))
                word.Append(char.ToLowerInvariant(character));
            else
                FinishWord(word, counts);
        }
        FinishWord(word, counts);
        return counts;
    }

    private static void FinishWord(StringBuilder word, Dictionary<string, int> counts)
    {
        if (word.Length == 0) return;
        string key = word.ToString();
        counts.TryGetValue(key, out int count);
        counts[key] = count + 1;
        word.Clear();
    }

    public static void Main()
    {
        Console.WriteLine("Enter a paragraph on one line:");
        var counts = CountWords(Console.ReadLine() ?? "");
        var words = new List<string>(counts.Keys);
        words.Sort(StringComparer.Ordinal);
        foreach (string word in words)
            Console.WriteLine($"{word}: {counts[word]}");
    }
}
