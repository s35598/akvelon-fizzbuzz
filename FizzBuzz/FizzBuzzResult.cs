namespace FizzBuzz;

/// <summary>
/// Result of <see cref="FizzBuzzDetector.GetOverlappings(string)"/>.
/// </summary>
public class FizzBuzzResult {
  /// <summary>Input string with the words replaced.</summary>
  public string OutputString { get; }

  /// <summary>Number of Fizz, Buzz and FizzBuzz words in <see cref="OutputString"/>.</summary>
  public int Count { get; }

  /// <summary>Creates a new result.</summary>
  /// <param name="outputString">String with the words replaced.</param>
  /// <param name="count">Number of Fizz, Buzz and FizzBuzz words in the output.</param>
  public FizzBuzzResult(string outputString, int count) {
    OutputString = outputString;
    Count = count;
  }

  /// <summary>Formats the result the same way as the task example.</summary>
  public override string ToString() {
    return "output string:\n" + OutputString + "\ncount: " + Count;
  }
}
