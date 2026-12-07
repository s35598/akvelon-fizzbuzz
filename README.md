# FizzBuzz (Akvelon coding task)

Replaces every third word of a string with `Fizz`, every fifth word with `Buzz`
(and words that are both with `FizzBuzz`), and counts those words in the output.

## Requirements

.NET 8 SDK. NuGet packages are restored automatically by `dotnet build` / `dotnet test`.

## Run

```
dotnet build
dotnet test
dotnet run --project FizzBuzz -- "Mary had a little lamb"
```

Without an argument the program reads the text from standard input.

## Project structure

- `FizzBuzz/FizzBuzzDetector.cs`: the algorithm (`GetOverlappings`).
- `FizzBuzz/FizzBuzzResult.cs`: result object with `OutputString` and `Count`.
- `FizzBuzz/Program.cs`: console app.
- `FizzBuzz.Tests/`: xUnit tests.

## Rules and assumptions

- Input must not be null (`ArgumentNullException`) and its length must be
  between 7 and 100 characters (`ArgumentException`).
- A word is a run of non-whitespace characters that contains at least one ASCII
  letter or digit (`a-z`, `A-Z`, `0-9`). Other characters, including non-ASCII
  letters, are treated as symbols.
- Leading and trailing symbols of a word are kept (`lamb,` stays `lamb,`, and
  `(three)!` becomes `(Fizz)!`). A word with inner symbols such as `It's` is one word.
- Symbol-only tokens (`-`, `...`) and whitespace are copied unchanged and are not
  counted as words.
- `count` is the number of `Fizz`, `Buzz` and `FizzBuzz` words in the output
  string, each counting as 1. A word that was already `Fizz` or `Buzz` in the input
  is also counted, because it appears in the output.
- The method is called `GetOverlappings` (the task's `getOverlappings` in C#
  PascalCase naming).
- Detection logic uses no built-in or third-party helpers (no `char.IsLetterOrDigit`,
  `Split` or regex); characters are checked manually.
