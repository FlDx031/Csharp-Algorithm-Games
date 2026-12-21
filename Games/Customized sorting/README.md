# Custom Sorting

Sort a list of words by their first character using a custom order.

- Place words that start with a listed character in that character’s group.
- Output the groups in custom order. Keep the original order within each group.
- Output unmatched words last, sorted alphabetically using ordinal comparison.
- Matching is case-sensitive. If a character appears twice in the order, use its first position. Empty strings, if supplied to the method, are unmatched.

## Example

Custom order: `cba`

Input: `apple, date, banana, cherry, avocado, blueberry, apricot`

Output: `cherry, banana, blueberry, apple, avocado, apricot, date`

The console app reads the custom order on the first line and whitespace-separated words on the second line.

## Solution

[Custom sorting in C#](customSorting.cs) puts matching words into buckets, then sorts only the unmatched words. For an order of length *k*, *n* words, and *u* unmatched words, it takes expected O(k + n + u log u) operations, counting each string comparison as one operation. It uses O(k + n) extra space.
