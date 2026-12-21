# Anagram

Read two lines and decide whether their characters occur in the same quantities. Ignore whitespace and case; other characters, including punctuation, still count. Two empty strings are anagrams.

| First | Second | Result |
| --- | --- | --- |
| `Listen` | `Silent` | Yes |
| `The eyes` | `They see` | Yes |
| `ab` | `ac` | No |

## Solution

[IsAnagram.cs](IsAnagram.cs) counts characters from the first line and subtracts counts for the second. An absent character fails immediately. After both lines, an empty dictionary means every count matched.

Expected **O(n + m)** time and **O(k)** extra space for input lengths n and m and k distinct characters. The comparison uses invariant casing on C# characters.
