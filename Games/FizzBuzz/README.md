# FizzBuzz

Print one line for each integer from 1 through 100:

- Multiples of both 3 and 5: `FizzBuzz`
- Other multiples of 3: `Fizz`
- Other multiples of 5: `Buzz`
- Everything else: the number

For example, 3 prints `Fizz`, 5 prints `Buzz`, 15 prints `FizzBuzz`, and 16 prints `16`.

## Solution

[FizzBuzz.cs](FizzBuzz.cs) checks multiples of 15 first so that the more general rules do not catch them. It prints each result immediately.

For n fixed-width integers this takes **O(n)** time and **O(1)** extra space.
