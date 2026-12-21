# Password Generator

Generate a password of the requested length containing at least one character from each selected group: uppercase letters, lowercase letters, digits and symbols. Use only characters from those groups.

## Examples

- Length 8 with uppercase and digits: a possible output is `A8Q4T7R2`.
- Length 4 with all groups: a possible output is `7!Qa`.
- Length 3 with all groups is impossible. No selected groups is also invalid.

## Approach

Pick one character from each selected group, fill the remaining slots from the combined pool, and shuffle. Use the platform's cryptographic random-number generator for each draw and shuffle swap. The construction guarantees coverage without retries; it does not sample uniformly over all valid strings. The length and group checks are not a password-strength score.

**Complexity:** O(length) time and O(length) space. [C# solution](PasswordGenerator.cs)
