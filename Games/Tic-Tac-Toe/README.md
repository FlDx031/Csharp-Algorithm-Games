# Tic-Tac-Toe

Two players share a 3 × 3 board. X moves first. Enter a number from 1 to 9 to mark an empty cell. Bad input or a move to an occupied cell does not use up a turn. Three matching marks in a row, column, or diagonal win. A full board with no winner is a draw.

```text
1 | 2 | 3
4 | 5 | 6
7 | 8 | 9

Moves: 5, 3, 1, 2, 9 → X wins on the main diagonal.
```

## Solution

[TicTacToe.cs](TicTacToe.cs) checks the eight possible winning lines after each accepted move, then alternates players. The board and current player belong to the current game. End-of-input exits without looping. The fixed board makes time per move and board storage both **O(1)**.
