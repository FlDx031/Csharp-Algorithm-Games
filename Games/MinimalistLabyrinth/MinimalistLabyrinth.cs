using System;
using System.Collections.Generic;

class MinimalistLabyrinth
{
    public static int ShortestPath(string[] maze)
    {
        if (maze == null || maze.Length == 0 || string.IsNullOrEmpty(maze[0]))
            throw new ArgumentException("The maze must not be empty.", nameof(maze));

        int rows = maze.Length, columns = maze[0].Length;
        int startRow = -1, startColumn = -1, exits = 0;
        for (int row = 0; row < rows; row++)
        {
            if (maze[row] == null || maze[row].Length != columns)
                throw new ArgumentException("The maze must be rectangular.", nameof(maze));
            for (int column = 0; column < columns; column++)
            {
                switch (maze[row][column])
                {
                    case 'S':
                        if (startRow != -1)
                            throw new ArgumentException("Use one start.", nameof(maze));
                        startRow = row;
                        startColumn = column;
                        break;
                    case 'E': exits++; break;
                    case '.':
                    case '#': break;
                    default: throw new ArgumentException("Unknown maze cell.", nameof(maze));
                }
            }
        }
        if (startRow == -1 || exits != 1)
            throw new ArgumentException("Use one start and one exit.", nameof(maze));

        var frontier = new Queue<(int Row, int Column, int Distance)>();
        var visited = new bool[rows, columns];
        var directions = new (int Row, int Column)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
        frontier.Enqueue((startRow, startColumn, 0));
        visited[startRow, startColumn] = true;

        while (frontier.Count > 0)
        {
            var next = frontier.Dequeue();
            if (maze[next.Row][next.Column] == 'E')
                return next.Distance;

            foreach (var direction in directions)
            {
                int row = next.Row + direction.Row, column = next.Column + direction.Column;
                if (row < 0 || row >= rows || column < 0 || column >= columns
                    || visited[row, column] || maze[row][column] == '#')
                    continue;

                visited[row, column] = true;
                frontier.Enqueue((row, column, next.Distance + 1));
            }
        }
        return -1;
    }

    public static void Main(string[] args)
    {
        string[] maze = { "S..#", "##.#", "...E" };
        foreach (string row in maze)
            Console.WriteLine(row);
        int moves = ShortestPath(maze);
        Console.WriteLine(moves < 0 ? "No route to the exit." : $"Shortest route: {moves} moves.");
    }
}
