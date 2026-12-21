using System;
using System.Collections.Generic;

public static class AnagramGame
{
    public static bool AreAnagrams(string first, string second)
    {
        var counts = new Dictionary<char, int>();
        foreach (char character in first)
        {
            if (char.IsWhiteSpace(character)) continue;
            char key = char.ToUpperInvariant(character);
            counts.TryGetValue(key, out int count);
            counts[key] = count + 1;
        }

        foreach (char character in second)
        {
            if (char.IsWhiteSpace(character)) continue;
            char key = char.ToUpperInvariant(character);
            if (!counts.TryGetValue(key, out int count)) return false;
            if (count == 1) counts.Remove(key);
            else counts[key] = count - 1;
        }

        return counts.Count == 0;
    }

    public static void Main()
    {
        Console.WriteLine("Enter two strings on separate lines:");
        string first = Console.ReadLine() ?? "";
        string second = Console.ReadLine() ?? "";
        Console.WriteLine(AreAnagrams(first, second)
            ? "Yes, they are anagrams!"
            : "No, they are not anagrams.");
    }
}
