using FizzBuzz;

namespace FizzBuzz.Tests;

/// <summary>Unit tests for <see cref="FizzBuzzDetector"/>.</summary>
public class FizzBuzzDetectorTests {
  private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

  [Fact]
  public void GetOverlappings_TaskExample_ReturnsExpectedResult() {
    string input = "Mary had a little lamb\n" +
        "Little lamb, little lamb\n" +
        "Mary had a little lamb\n" +
        "It's fleece was white as snow";
    string expected = "Mary had Fizz little Buzz\n" +
        "Fizz lamb, little Fizz\n" +
        "Buzz had Fizz little lamb\n" +
        "FizzBuzz fleece was Fizz as Buzz";

    FizzBuzzResult result = _detector.GetOverlappings(input);

    Assert.Equal(expected, result.OutputString);
    Assert.Equal(9, result.Count);
  }

  [Fact]
  public void GetOverlappings_FifteenWords_LastWordIsFizzBuzz() {
    FizzBuzzResult result = _detector.GetOverlappings("1 2 3 4 5 6 7 8 9 10 11 12 13 14 15");

    Assert.Equal("1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz", result.OutputString);
    Assert.Equal(7, result.Count);
  }

  [Fact]
  public void GetOverlappings_Punctuation_IsKept() {
    FizzBuzzResult result = _detector.GetOverlappings("one, two; (three)! four five.");

    Assert.Equal("one, two; (Fizz)! four Buzz.", result.OutputString);
    Assert.Equal(2, result.Count);
  }

  [Fact]
  public void GetOverlappings_SymbolOnlyTokens_AreSkipped() {
    FizzBuzzResult result = _detector.GetOverlappings("a - b -- c ... d !!! e");

    Assert.Equal("a - b -- Fizz ... d !!! Buzz", result.OutputString);
    Assert.Equal(2, result.Count);
  }

  [Fact]
  public void GetOverlappings_MultipleSpacesAndNewLines_ArePreserved() {
    FizzBuzzResult result = _detector.GetOverlappings("  alpha\t\tbeta\n\ngamma   delta \n eps ");

    Assert.Equal("  alpha\t\tbeta\n\nFizz   delta \n Buzz ", result.OutputString);
    Assert.Equal(2, result.Count);
  }

  [Fact]
  public void GetOverlappings_LessThanThreeWords_NothingChanges() {
    FizzBuzzResult result = _detector.GetOverlappings("Hello, world!");

    Assert.Equal("Hello, world!", result.OutputString);
    Assert.Equal(0, result.Count);
  }

  [Fact]
  public void GetOverlappings_Null_ThrowsException() {
    Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
  }

  [Fact]
  public void GetOverlappings_TooShort_ThrowsException() {
    Assert.Throws<ArgumentException>(() => _detector.GetOverlappings("a b c"));
  }

  [Fact]
  public void GetOverlappings_TooLong_ThrowsException() {
    string input = new string('a', 101);

    Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(input));
  }

  [Fact]
  public void GetOverlappings_BoundaryLengths_AreAccepted() {
    Assert.Equal("a b Fizz d", _detector.GetOverlappings("a b c d").OutputString);

    string longest = string.Concat(Enumerable.Repeat("ab ", 33)) + "z";
    Assert.Equal(100, longest.Length);
    Assert.Equal(15, _detector.GetOverlappings(longest).Count);
  }

  [Fact]
  public void GetOverlappings_InputAlreadyContainsFizz_IsCountedInOutput() {
    FizzBuzzResult result = _detector.GetOverlappings("Fizz one two three four");

    Assert.Equal("Fizz one Fizz three Buzz", result.OutputString);
    Assert.Equal(3, result.Count);
  }

  [Fact]
  public void GetOverlappings_FizzInsideLongerWord_IsNotCounted() {
    FizzBuzzResult result = _detector.GetOverlappings("Fizzy Buzzer word");

    Assert.Equal("Fizzy Buzzer Fizz", result.OutputString);
    Assert.Equal(1, result.Count);
  }

  [Fact]
  public void GetOverlappings_WordsWithDigits_AreWords() {
    FizzBuzzResult result = _detector.GetOverlappings("abc1 2x 33 4 5five");

    Assert.Equal("abc1 2x Fizz 4 Buzz", result.OutputString);
    Assert.Equal(2, result.Count);
  }

  [Fact]
  public void GetOverlappings_OnlySymbols_NothingChanges() {
    FizzBuzzResult result = _detector.GetOverlappings("!!! ??? ... ---");

    Assert.Equal("!!! ??? ... ---", result.OutputString);
    Assert.Equal(0, result.Count);
  }

  [Theory]
  [InlineData("")]
  [InlineData("abcdef")]
  public void GetOverlappings_LengthBelowMinimum_ThrowsException(string input) {
    Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(input));
  }

  [Fact]
  public void GetOverlappings_LengthOutOfRange_IsNotArgumentNullException() {
    Exception e = Assert.ThrowsAny<ArgumentException>(() => _detector.GetOverlappings("abc"));

    Assert.IsNotType<ArgumentNullException>(e);
  }
}
