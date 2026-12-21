# Word Frequency Counter

Read a paragraph on one line and print how many times each word appears, ignoring case. A word is a consecutive run of letters or digits; punctuation and whitespace both separate words. Print lowercase keys in ordinal order, one `word: count` pair per line. A blank input produces no pairs.

For `Red,blue RED!`, the output is:

```text
blue: 1
red: 2
```

## Solution

[WordFrequencyCounter.cs](WordFrequencyCounter.cs) scans once, counting completed words in a dictionary. It sorts only the distinct words for display. In particular, removing punctuation must not accidentally turn `red,blue` into `redblue`.

Counting takes expected **O(n)** time. Display sorting uses **O(k log k)** comparisons for k distinct words, plus the time to compare and print strings. Space is proportional to the saved distinct words and the longest token being read.
