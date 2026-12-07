using FizzBuzz;

// Console entry point. The input is taken from the first argument,
// or read from standard input when no argument is given.
string input;
if (args.Length > 0) {
  input = args[0];
} else {
  input = Console.In.ReadToEnd().Replace("\r\n", "\n").TrimEnd('\n');
}

try {
  FizzBuzzDetector detector = new FizzBuzzDetector();
  FizzBuzzResult result = detector.GetOverlappings(input);
  Console.WriteLine(result);
} catch (ArgumentException e) {
  Console.WriteLine("Error: " + e.Message);
}
