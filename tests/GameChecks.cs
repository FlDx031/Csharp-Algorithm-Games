using System;
using System.IO;
using System.Linq;

public static class GameChecks
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Reject(Action action, string message)
    {
        try { action(); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException(message);
    }

    public static void Main()
    {
        Check(AnagramGame.AreAnagrams("Listen", "Silent"), "Anagram case");
        Check(AnagramGame.AreAnagrams("Dormitory", "Dirty room"), "Anagram spaces");
        Check(!AnagramGame.AreAnagrams("ab", "ac"), "Anagram unknown character");
        Check(!AnagramGame.AreAnagrams("aab", "abb"), "Anagram counts");
        Check(PalindromeGame.IsPalindrome("A man, a plan, a canal: Panama!"), "Palindrome punctuation");
        Check(PalindromeGame.IsPalindrome(""), "Empty palindrome");
        Check(!PalindromeGame.IsPalindrome("ab"), "Not a palindrome");

        var counts = WordFrequencyGame.CountWords("One,two ONE! 42");
        Check(counts.Count == 3 && counts["one"] == 2 && counts["two"] == 1 && counts["42"] == 1, "Word counts");
        Check(WordFrequencyGame.CountWords(" !! ").Count == 0, "Empty token stream");
        Check(new[] { 1, 3, 5, 15, 100 }.Select(FizzBuzzGame.FormatNumber)
            .SequenceEqual(new[] { "1", "Fizz", "Buzz", "FizzBuzz", "Buzz" }), "FizzBuzz cases");

        var words = new[] { "apple", "zulu", "beta", "able", "", "alpha", "cat", "bat" };
        Check(CustomSortingGame.SortWords("baa", words).SequenceEqual(
            new[] { "beta", "bat", "apple", "able", "alpha", "", "cat", "zulu" }), "Stable custom order");
        Check(CustomSortingGame.SortWords("", new[] { "b", "A", "a" })
            .SequenceEqual(new[] { "A", "a", "b" }), "Ordinal fallback");

        var output = new StringWriter();
        Check(GuessingGame.Play(42, new StringReader("0\n20\nabc\n60\n42\n"), output) == 3, "Guess attempts");
        Check(output.ToString().Contains("Too low.") && output.ToString().Contains("Too high."), "Guess feedback");
        Check(GuessingGame.Play(1, new StringReader("100\n"), TextWriter.Null) == null, "Guess EOF");
        Check(GuessingGame.Play(100, new StringReader("1\n2\n3\n4\n5\n100\n"), TextWriter.Null) == 6, "Guess not capped");

        var tree = new TreeNode(1) { Left = new TreeNode(2), Right = new TreeNode(3) { Left = new TreeNode(4) } };
        Check(BinaryTreePathFinder.FindPaths(tree).Select(path => string.Join(",", path))
            .SequenceEqual(new[] { "1,2", "1,3,4" }), "Tree paths");
        Check(BinaryTreePathFinder.FindPaths(null).Count == 0, "Empty tree");
        Check(MinimalistLabyrinth.ShortestPath(new[] { "SE" }) == 1, "Adjacent maze exit");
        Check(MinimalistLabyrinth.ShortestPath(new[] { "S#E" }) == -1, "Blocked maze");
        Check(MinimalistLabyrinth.ShortestPath(new[] { "S..#", "##.#", "...E" }) == 5, "Maze detour");
        Reject(() => MinimalistLabyrinth.ShortestPath(new[] { "S.", "E" }), "Reject ragged maze");

        char[] board = "123456789".ToCharArray();
        Check(TicTacToe.TryMove(board, 5, 'X'), "Valid Tic-Tac-Toe move");
        Check(!TicTacToe.TryMove(board, 5, 'O') && !TicTacToe.TryMove(board, 0, 'O'), "Reject invalid moves");
        Check(TicTacToe.GetWinner(board) == '\0', "No Tic-Tac-Toe winner yet");
        Check(TicTacToe.GetWinner("XOO4X678X".ToCharArray()) == 'X', "Diagonal win");
        Check(TicTacToe.GetWinner("OOXXXOX12".ToCharArray()) == 'X', "Other diagonal win");
        Check(TicTacToe.GetWinner("XOXXOOOXX".ToCharArray()) == '\0', "Draw");

        for (int i = 0; i < 128; i++)
        {
            string password = PasswordGame.Generate(i % 2 == 0 ? 4 : 20, true, true, true, true);
            Check(password.Length == (i % 2 == 0 ? 4 : 20) && password.Any(char.IsAsciiLetterUpper)
                && password.Any(char.IsAsciiLetterLower) && password.Any(char.IsAsciiDigit)
                && password.Any(c => "!@#$%^&*()-_+=<>?".Contains(c)), "Password group coverage");
        }
        Check(PasswordGame.Generate(8, false, false, true, false).All(char.IsAsciiDigit), "Digits only");
        Reject(() => PasswordGame.Generate(3, true, true, true, true), "Reject impossible length");
        Reject(() => PasswordGame.Generate(8, false, false, false, false), "Reject empty pool");

        Console.WriteLine("All 10 games passed.");
    }
}
