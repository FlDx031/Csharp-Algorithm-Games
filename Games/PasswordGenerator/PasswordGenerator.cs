using System;
using System.Collections.Generic;
using System.Security.Cryptography;

public static class PasswordGame
{
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Special = "!@#$%^&*()-_+=<>?";

    public static string Generate(int length, bool uppercase, bool lowercase, bool digits, bool special)
    {
        var groups = new List<string>(4);
        if (uppercase) groups.Add(Uppercase);
        if (lowercase) groups.Add(Lowercase);
        if (digits) groups.Add(Digits);
        if (special) groups.Add(Special);
        if (groups.Count == 0) throw new ArgumentException("Select at least one character group.");
        if (length < groups.Count)
            throw new ArgumentOutOfRangeException(nameof(length), "Length must allow one character per selected group.");

        string pool = string.Concat(groups);
        var password = new char[length];
        for (int i = 0; i < groups.Count; i++)
            password[i] = Pick(groups[i]);
        for (int i = groups.Count; i < password.Length; i++)
            password[i] = Pick(pool);

        for (int i = password.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (password[i], password[j]) = (password[j], password[i]);
        }

        return new string(password);
    }

    private static char Pick(string pool) => pool[RandomNumberGenerator.GetInt32(pool.Length)];

    private static bool? Ask(string label)
    {
        while (true)
        {
            Console.Write($"{label} (y/n): ");
            string? reply = Console.ReadLine();
            if (reply is null) return null;
            if (reply.Trim().Equals("y", StringComparison.OrdinalIgnoreCase)) return true;
            if (reply.Trim().Equals("n", StringComparison.OrdinalIgnoreCase)) return false;
            Console.WriteLine("Please enter y or n.");
        }
    }

    public static void Main()
    {
        Console.Write("Password length (1–1024): ");
        if (!int.TryParse(Console.ReadLine(), out int length) || length < 1 || length > 1024)
        {
            Console.WriteLine("Enter a length from 1 to 1024.");
            return;
        }

        bool? uppercase = Ask("Include uppercase letters?");
        if (!uppercase.HasValue) return;
        bool? lowercase = Ask("Include lowercase letters?");
        if (!lowercase.HasValue) return;
        bool? digits = Ask("Include digits?");
        if (!digits.HasValue) return;
        bool? special = Ask("Include special characters?");
        if (!special.HasValue) return;

        try
        {
            Console.WriteLine(Generate(length, uppercase.Value, lowercase.Value, digits.Value, special.Value));
        }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
        }
    }
}
