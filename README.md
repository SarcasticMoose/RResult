# Rust-like Option & Result for C#

RResult brings Rust's `Option<T>` and `Result<T, TError>` to C#. Use `Option<T>` instead of `null` when a value can be missing, and return `Result<T, TError>` instead of throwing when an operation can fail. The error type is part of the method signature, so callers have to deal with it.

Both types are structs built on C# unions. They store their cases inline, and pattern matching on them does not allocate. The libraries are AOT compatible and avoid reflection.

## Packages

| Package | Contents |
|---|---|
| `RResult` | `Option<T>`, `Result<T, TError>`, `IError`, `BaseError` (this README) |
| [`RResult.Extensions.Functional`](RResult.Extensions.Functional/README.md) | Rust-style combinators such as `Map`, `AndThen` and `UnwrapOr`, sync and async |

```bash
dotnet add package RResult
```

The projects target .NET 11 with `LangVersion` set to `preview`, which is needed for union types.

## Option&lt;T&gt;

An `Option<T>` is either `Some`, holding a value, or `None`, holding nothing.

```csharp
using RResult.Options;

var some = Option<int>.Some(42);
var none = Option<int>.None;

// The case types convert implicitly
Option<int> fromSome = new Some<int>(42);
Option<int> fromNone = new None();
```

`Option<T>.Some(null)` produces `None`. `default(Option<T>)` is also `None`.

### Reading the value

```csharp
var text = option switch
{
    Some<int>(var value) => value.ToString(),
    None => "nothing",
};

var doubled = option.Match(
    some: value => value * 2,
    none: () => 0);

if (option.IsSome) { /* ... */ }
if (option.IsNone) { /* ... */ }

var value = option.UnwrapOrThrow(); // throws InvalidOperationException on None
```

> [!WARNING]
> `UnwrapOrThrow()` throws when the option is `None`. Check `IsSome` first, or use `Match` or pattern matching.

## Result&lt;T, TError&gt;

A `Result<T, TError>` is either `Ok`, holding a value, or `Err`, holding an error. As in Rust, `TError` can be any non-null type: an `int`, a `string`, an enum, or a class that implements `IError`.

```csharp
using RResult.Results;

static Result<int, ParseError> Parse(string s) =>
    int.TryParse(s, out var i)
        ? new Ok<int>(i)
        : new Err<ParseError>(new ParseError(s));

// The static factories do the same thing
var ok = Result<int, ParseError>.Ok(1);
var err = Result<int, ParseError>.Error(new ParseError("x"));

// Any type works as the error
Result<User, int> byCode = Result<User, int>.Error(404);
Result<int, string> byText = Result<int, string>.Error("not a number");
```

### Reading the value

```csharp
var text = Parse(input) switch
{
    Ok<int>(var value) => $"ok {value}",
    Err<ParseError>(var error) => $"error {error.Message}",
};

var number = Parse(input).Match(
    ok: value => value,
    error: _ => 0);

Option<int> value = result.Ok();           // Some on success, None on failure
Option<ParseError> error = result.Error(); // Some on failure, None on success
```

`default(Result<T, TError>)` is neither `Ok` nor `Err`: `IsOk` and `IsError` both return `false`, `HasValue` is `false`, and `Match` throws `InvalidOperationException`. Always create results through `Ok`/`Err` or the factories.

### IResult

`IResult` exposes `IsOk` and `IsError` for code that doesn't know the value and error types, such as logging or middleware. Casting a `Result` to `IResult` boxes it. To avoid the allocation, use a generic constraint:

```csharp
static void Log<TResult>(TResult result) where TResult : IResult
    => Console.WriteLine(result.IsOk); // no boxing
```

## Errors

`IError` and `BaseError` are optional: use them when you want a ready-made error with a message, arguments and nested errors. Implement `IError` directly or derive from `BaseError`. An error has a message, a dictionary of arguments, and a collection of nested errors.

```csharp
using RResult.Results.Errors;

public sealed class ParseError(string input)
    : BaseError("Could not parse input", new Dictionary<string, object> { ["input"] = input });
```

`ToReadableString()` (and `BaseError.ToString()`) writes the error as indented JSON, including nested errors:

```json
{
  "Message": "Could not parse input",
  "Arguments": {
    "input": "abc"
  },
  "Errors": []
}
```
