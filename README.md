# C# Algorithm Games

Ten small C# challenges for practicing algorithms and interview-style problem solving. Each challenge has a Markdown problem with examples, followed by an explanation and a runnable C# solution.

| Challenge | Main idea |
| --- | --- |
| [Anagram](Games/Anagram/README.md) | Character counts |
| [Binary Tree Path Finder](Games/BinaryTreePathFinder/README.md) | Depth-first search |
| [Customized Sorting](Games/Customized%20sorting/README.md) | Grouping and sorting |
| [FizzBuzz](Games/FizzBuzz/README.md) | Divisibility |
| [Guessing Game](Games/Guessing/README.md) | Binary search strategy |
| [Minimalist Labyrinth](Games/MinimalistLabyrinth/README.md) | Breadth-first search |
| [Palindrome](Games/Palindrom/README.md) | Two pointers |
| [Password Generator](Games/PasswordGenerator/README.md) | Random sampling and shuffling |
| [Tic-Tac-Toe](Games/Tic-Tac-Toe/README.md) | Board state and win detection |
| [Word Frequency Counter](Games/WordFrequencyCounter/README.md) | Tokenization and a dictionary |

## Run a game

Install the .NET 10 SDK. Open the problem first and try your own solution, or run the provided one from the repository root:

```sh
dotnet run --file Games/FizzBuzz/FizzBuzz.cs
```

Files with spaces in their paths should be quoted. The games run independently.

## Verify the solutions

```sh
dotnet run --project tests/Games.Tests.csproj
```

The test runner checks all ten solutions without third-party packages.
