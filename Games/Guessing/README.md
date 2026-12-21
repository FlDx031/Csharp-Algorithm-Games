# Guessing Game

The game chooses a random integer from 1 to 100, inclusive. After each valid guess, it tells the player whether the guess is too low, too high, or correct.

- Keep playing until the player guesses correctly or closes the input stream.
- Only valid integers from 1 to 100 count as attempts.
- Report the number of attempts on success.

## Example

If the secret is 42, entering `20`, `abc`, `60`, and `42` gives “Too low,” an invalid-input message, “Too high,” and “Correct! You guessed it in 3 attempts.”

## Solution

[Guessing game in C#](GuessingGame.cs) compares each guess with the secret in constant time and keeps only an attempt counter. There is no fixed limit on guesses. A player can guarantee finding the secret in at most seven valid guesses by always choosing the midpoint of the remaining range.
