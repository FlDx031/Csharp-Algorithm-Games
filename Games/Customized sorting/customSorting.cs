using System;
using System.Collections.Generic;

public static class CustomSortingGame
{
    public static string[] SortWords(string customOrder, IEnumerable<string> words)
    {
        if (customOrder == null) throw new ArgumentNullException(nameof(customOrder));
        if (words == null) throw new ArgumentNullException(nameof(words));

        var buckets = new Dictionary<char, List<string>>();
        var orderedBuckets = new List<List<string>>();
        foreach (char character in customOrder)
        {
            if (buckets.ContainsKey(character)) continue;
            var bucket = new List<string>();
            buckets.Add(character, bucket);
            orderedBuckets.Add(bucket);
        }

        var unmatched = new List<string>();
        foreach (string word in words)
        {
            if (word == null) throw new ArgumentException("Words cannot be null.", nameof(words));
            if (word.Length > 0 && buckets.TryGetValue(word[0], out var bucket))
                bucket.Add(word);
            else
                unmatched.Add(word);
        }

        unmatched.Sort(StringComparer.Ordinal);
        var sorted = new List<string>();
        foreach (var bucket in orderedBuckets) sorted.AddRange(bucket);
        sorted.AddRange(unmatched);
        return sorted.ToArray();
    }

    public static void Main()
    {
        var order = Console.ReadLine();
        var line = Console.ReadLine();
        if (order == null || line == null) return;

        var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine(string.Join(", ", SortWords(order, words)));
    }
}
