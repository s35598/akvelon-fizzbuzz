# FizzBuzz

Akvelon coding task. Every 3rd word is replaced with Fizz, every 5th with Buzz
(both = FizzBuzz), and the number of these words in the output is counted.

Needs .NET 8 SDK.

```
dotnet test
dotnet run --project FizzBuzz -- "Mary had a little lamb"
```

Notes:
- Input can't be null and must be 7-100 characters long.
- Only alphanumeric words count. Symbols and whitespace are kept as they are.
- Words that are already Fizz/Buzz in the input are counted too, since they are in the output.
