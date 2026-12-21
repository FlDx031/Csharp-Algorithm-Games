# Minimalist Labyrinth

Find the fewest moves from the start to the exit. A maze is a rectangular grid with one start (`S`), one exit (`E`), open cells (`.`), and walls (`#`). Move one cell up, down, left, or right. Walls and positions outside the grid are off limits.

```text
S..#
##.#
...E

Shortest route: 5 moves.
```

Return `-1` when the exit is unreachable. Invalid grids are rejected rather than mistaken for unreachable exits.

## Solution

[MinimalistLabyrinth.cs](MinimalistLabyrinth.cs) uses breadth-first search. Every move costs one step, so the queue explores cells in increasing distance from the start. The first visit to the exit is therefore optimal. Cells are marked visited when queued, so cycles do not lead to repeated work.

Worst-case time and auxiliary space are **O(rows × columns)**. The search visits each reachable cell at most once.
