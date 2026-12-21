using System;
using System.IO;

public static class GuessingGame
{
    public static string Feedback(int secret, int guess)
    {
        if (guess < secret) return "Too low.";
        if (guess > secret) return "Too high.";
        return "Correct!";
    }

    public static int? Play(int secret, TextReader input, TextWriter output)
    {
        if (secret < 1 || secret > 100)
            throw new ArgumentOutOfRangeException(nameof(secret));

        int attempts = 0;
        output.WriteLine("I chose a number from 1 to 100.");

        while (input.ReadLine() is string line)
        {
            if (!int.TryParse(line, out int guess) || guess < 1 || guess > 100)
            {
                output.WriteLine("Enter an integer from 1 to 100.");
                continue;
            }

            attempts++;
            string feedback = Feedback(secret, guess);
            if (guess == secret)
            {
                string unit = attempts == 1 ? "attempt" : "attempts";
                output.WriteLine($"{feedback} You guessed it in {attempts} {unit}.");
                return attempts;
            }

            output.WriteLine(feedback);
        }

        return null;
    }

    public static void Main()
    {
        Play(new Random().Next(1, 101), Console.In, Console.Out);
    }
}
