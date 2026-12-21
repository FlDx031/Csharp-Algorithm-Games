using System;

public static class PalindromeGame
{
    public static bool IsPalindrome(string text)
    {
        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            if (!char.IsLetterOrDigit(text[left]))
            {
                left++;
                continue;
            }
            if (!char.IsLetterOrDigit(text[right]))
            {
                right--;
                continue;
            }
            if (char.ToUpperInvariant(text[left]) != char.ToUpperInvariant(text[right]))
                return false;
            left++;
            right--;
        }
        return true;
    }

    public static void Main()
    {
        Console.WriteLine("Enter a string:");
        Console.WriteLine(IsPalindrome(Console.ReadLine() ?? ""));
    }
}
