using System;
using System.Globalization;

public static class FizzBuzzGame
{
    public static string FormatNumber(int number)
    {
        if (number % 15 == 0) return "FizzBuzz";
        if (number % 3 == 0) return "Fizz";
        if (number % 5 == 0) return "Buzz";
        return number.ToString(CultureInfo.InvariantCulture);
    }

    public static void Main()
    {
        for (int number = 1; number <= 100; number++)
            Console.WriteLine(FormatNumber(number));
    }
}
