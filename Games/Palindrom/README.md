# Palindrome

Return whether a string reads the same forward and backward when you compare only letters and digits, ignoring case. An empty string or a string with no letters or digits returns `true`.

| Input | Result |
| --- | --- |
| `madam` | `true` |
| `A man, a plan, a canal: Panama` | `true` |
| `radio` | `false` |

## Solution

[Palindrom.cs](Palindrom.cs) scans inward from both ends, skips non-alphanumeric characters, and stops on a mismatch. It never needs a filtered or reversed copy.

**O(n)** time and **O(1)** extra space. The comparison uses invariant casing on C# characters.
