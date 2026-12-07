using System.Text;

namespace FizzBuzz;

/// <summary>
/// Replaces every third word of a string with "Fizz", every fifth word with "Buzz"
/// and every word that is both third and fifth with "FizzBuzz".
/// </summary>
/// <remarks>
/// A word is a run of characters between whitespace that contains at least one
/// ASCII letter or digit. Leading and trailing symbols of a word (for example the
/// comma in "lamb,") are kept as they are and only the word itself is replaced.
/// Tokens made only of symbols are skipped and are not counted as words.
/// Whitespace is copied to the output unchanged.
/// </remarks>
public class FizzBuzzDetector {
  /// <summary>Minimum allowed length of the input string.</summary>
  public const int MinLength = 7;

  /// <summary>Maximum allowed length of the input string.</summary>
  public const int MaxLength = 100;

  private const string Fizz = "Fizz";
  private const string Buzz = "Buzz";
  private const string FizzBuzz = "FizzBuzz";

  /// <summary>
  /// Replaces words of <paramref name="input"/> and counts the Fizz, Buzz and
  /// FizzBuzz words in the resulting string.
  /// </summary>
  /// <param name="input">Text to process. Length must be between 7 and 100.</param>
  /// <returns>
  /// The output string and the number of Fizz, Buzz and FizzBuzz words in it
  /// (each one counts as 1).
  /// </returns>
  /// <exception cref="ArgumentNullException"><paramref name="input"/> is null.</exception>
  /// <exception cref="ArgumentException">The length of <paramref name="input"/> is out of range.</exception>
  public FizzBuzzResult GetOverlappings(string input) {
    Validate(input);

    StringBuilder output = new StringBuilder(input.Length);
    int wordNumber = 0;
    int count = 0;
    int i = 0;

    while (i < input.Length) {
      if (IsWhitespace(input[i])) {
        output.Append(input[i]);
        i++;
        continue;
      }

      // Find the whole token (everything up to the next whitespace).
      int tokenStart = i;
      while (i < input.Length && !IsWhitespace(input[i])) {
        i++;
      }
      int tokenEnd = i;

      // Skip leading symbols to find where the word starts.
      int wordStart = tokenStart;
      while (wordStart < tokenEnd && !IsAlphanumeric(input[wordStart])) {
        wordStart++;
      }

      // Symbol-only token: copy it and do not count it as a word.
      if (wordStart == tokenEnd) {
        output.Append(input, tokenStart, tokenEnd - tokenStart);
        continue;
      }

      // Skip trailing symbols to find where the word ends.
      int wordEnd = tokenEnd;
      while (!IsAlphanumeric(input[wordEnd - 1])) {
        wordEnd--;
      }

      wordNumber++;
      string word = GetReplacement(wordNumber) ?? input.Substring(wordStart, wordEnd - wordStart);

      if (IsFizzBuzzWord(word)) {
        count++;
      }

      output.Append(input, tokenStart, wordStart - tokenStart);
      output.Append(word);
      output.Append(input, wordEnd, tokenEnd - wordEnd);
    }

    return new FizzBuzzResult(output.ToString(), count);
  }

  /// <summary>Checks that the input is not null and its length is in range.</summary>
  /// <param name="input">Text to validate.</param>
  /// <exception cref="ArgumentNullException"><paramref name="input"/> is null.</exception>
  /// <exception cref="ArgumentException">The length of <paramref name="input"/> is out of range.</exception>
  private static void Validate(string input) {
    if (input == null) {
      throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
    }
    if (input.Length < MinLength || input.Length > MaxLength) {
      throw new ArgumentException(
          $"Input length must be between {MinLength} and {MaxLength}, but was {input.Length}.",
          nameof(input));
    }
  }

  /// <summary>Returns the replacement for the word at the given 1-based position.</summary>
  /// <param name="wordNumber">1-based position of the word.</param>
  /// <returns>"Fizz", "Buzz", "FizzBuzz", or null when the word is not replaced.</returns>
  private static string? GetReplacement(int wordNumber) {
    bool isThird = wordNumber % 3 == 0;
    bool isFifth = wordNumber % 5 == 0;

    if (isThird && isFifth) {
      return FizzBuzz;
    }
    if (isThird) {
      return Fizz;
    }
    if (isFifth) {
      return Buzz;
    }
    return null;
  }

  /// <summary>Checks whether a word is exactly "Fizz", "Buzz" or "FizzBuzz".</summary>
  /// <param name="word">Word to check.</param>
  private static bool IsFizzBuzzWord(string word) {
    return word == Fizz || word == Buzz || word == FizzBuzz;
  }

  /// <summary>Checks whether a character is an ASCII letter or digit.</summary>
  /// <param name="c">Character to check.</param>
  private static bool IsAlphanumeric(char c) {
    return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
  }

  /// <summary>Checks whether a character is a space, tab or line break.</summary>
  /// <param name="c">Character to check.</param>
  private static bool IsWhitespace(char c) {
    return c == ' ' || c == '\t' || c == '\n' || c == '\r';
  }
}
