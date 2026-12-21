# Binary Tree Path Finder

Return every root-to-leaf path in a binary tree. A leaf has no children. Each path lists the node values from root to leaf, visiting the left subtree before the right. An empty tree returns an empty list; a single node returns one one-element path.

```text
        1
       / \
      2   3
     / \   \
    4   5   6

[[1, 2, 4], [1, 2, 5], [1, 3, 6]]
```

## Solution

[BinaryTreePathFinder.cs](BinaryTreePathFinder.cs) uses depth-first search. Keep a single working path and copy it only at a leaf so sibling branches cannot modify previous results.

Time is **O(n + p)**, where `n` is the number of nodes and `p` is the total number of values in the returned paths. This is optimal because the result must be written in full. Auxiliary space is **O(h)** for tree height `h`, excluding the output. The recursive version is intended for ordinary interview-sized trees; a very deep tree may require an explicit stack.
