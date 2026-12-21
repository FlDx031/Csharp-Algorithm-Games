using System;

class TicTacToe
{
    private static readonly int[,] WinningLines =
    {
        { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
        { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
        { 0, 4, 8 }, { 2, 4, 6 }
    };

    public static void Main(string[] args)
    {
        char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        char player = 'X';

        Console.WriteLine("Welcome to Tic-Tac-Toe!");
        PrintBoard(board);
        for (int moves = 0; moves < board.Length;)
        {
            Console.WriteLine($"Player {player}'s turn. Enter a position (1-9):");
            var input = Console.ReadLine();
            if (input == null)
                return;
            if (!int.TryParse(input, out int position) || !TryMove(board, position, player))
            {
                Console.WriteLine("Choose an empty position from 1 to 9.");
                continue;
            }

            moves++;
            PrintBoard(board);
            if (GetWinner(board) == player)
            {
                Console.WriteLine($"Player {player} wins!");
                return;
            }
            player = player == 'X' ? 'O' : 'X';
        }
        Console.WriteLine("It's a draw!");
    }

    private static void PrintBoard(char[] board)
    {
        for (int i = 0; i < board.Length; i += 3)
        {
            if (i > 0)
                Console.WriteLine(" ---------");
            Console.WriteLine($"  {board[i]} | {board[i + 1]} | {board[i + 2]}");
        }
    }

    public static bool TryMove(char[] board, int position, char player)
    {
        if (position < 1 || position > 9 || (player != 'X' && player != 'O'))
            return false;
        int index = position - 1;
        if (board[index] == 'X' || board[index] == 'O')
            return false;
        board[index] = player;
        return true;
    }

    public static char GetWinner(char[] board)
    {
        for (int i = 0; i < WinningLines.GetLength(0); i++)
        {
            char mark = board[WinningLines[i, 0]];
            if ((mark == 'X' || mark == 'O')
                && mark == board[WinningLines[i, 1]]
                && mark == board[WinningLines[i, 2]])
                return mark;
        }
        return '\0';
    }
}
