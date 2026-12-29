# RResults.Extensions.Functional

Rust-style combinators for `Option<T>` and `Result<T, TError>` from [RResults](../RResults/README.md). Each method's XML docs name the Rust function it mirrors.

```bash
dotnet add package RResults.Extensions.Functional
```

## Result

```csharp
using RResults.Extensions.Functional.Results;

var result = Parse("21")
    .Map(x => x * 2)
    .AndThen(Validate)
    .Inspect(x => logger.LogInformation("Parsed {Value}", x))
    .MapError(e => new AppError(e.Message));

int value = result.UnwrapOr(0);
```

| Group | Methods |
|---|---|
| Transform | `Map`, `MapError`, `MapOr`, `MapOrElse` |
| Chain | `AndThen`, `And`, `OrElse`, `Or`, `Flatten` |
| Inspect | `IsOkAnd`, `IsErrorAnd`, `Inspect`, `InspectError` |
| Unwrap | `UnwrapOrThrow`, `Expect` (the exception message uses `IError.Message`, or `ToString()` for other error types), `UnwrapErrorOrThrow`, `ExpectError`, `UnwrapOr`, `UnwrapOrElse`, `UnwrapOrDefault` |
| Convert | `Transpose` (between `Result<Option<T>, E>` and `Option<Result<T, E>>`), `AsEnumerable` |
| Collections | `Sequence`, `Traverse` (both stop at the first error) |

Methods that need an `Ok` or `Err` throw `InvalidOperationException` when called on `default(Result<T, TError>)`.

### LINQ query syntax

C# has no equivalent of Rust's `?` operator, but query syntax gets close. The first error short-circuits the rest:

```csharp
var sum = from a in Parse("1")
          from b in Parse("2")
          select a + b;
```

### Wrapping code that throws

`Result.Try` runs a function and turns an exception into an error. `OperationCanceledException` is rethrown.

```csharp
var result = Result.Try(
    () => File.ReadAllText(path),
    ex => new IoError(ex.Message));
```

## Async

The same namespace has async versions for `Result`. `MapAsync`, `MapErrorAsync`, `AndThenAsync`, `OrElseAsync`, `InspectAsync`, `InspectErrorAsync`, `UnwrapOrElseAsync` and `MatchAsync` take async callbacks on a `Result`, and sync or async callbacks on a `Task<Result>`. `UnwrapOrAsync` also works on a `Task<Result>`. You can chain these calls without awaiting each step:

```csharp
var name = await AsyncResult.TryAsync(
        () => httpClient.GetStringAsync(url),
        ex => new HttpError(ex.Message))
    .MapAsync(json => ParseUser(json))
    .AndThenAsync(user => LoadProfileAsync(user.Id))
    .MatchAsync(
        ok: profile => profile.DisplayName,
        error: e => "unknown");
```

LINQ query syntax works with `Task<Result>` too, which is the closest C# gets to Rust's `.await?`. Sync and async steps can be mixed in any order, and the first error stops the query:

```csharp
var profile = await (from json in FetchAsync(url)
                     from user in ParseUser(json)
                     from p in LoadProfileAsync(user.Id)
                     select p);
```

`AsyncResult.TryAsync` awaits a function and turns an exception into an error. `OperationCanceledException` is rethrown. `TraverseAsync` runs an async selector over a sequence one element at a time and stops at the first error.

## Option

```csharp
using RResults.Extensions.Functional.Option;

var name = option.Expect("name is required"); // throws InvalidOperationException with this message on None

var opt = Option<int>.Some(42);
ReadOnlySpan<int> span = opt.AsSlice(); // one element on Some, empty on None

Result<int, string> r = opt.OkOr("missing");          // Some -> Ok, None -> Err("missing")
Result<int, string> l = opt.OkOrElse(() => "missing"); // error built only on None
```

`AsSlice` has overloads for `Option<T[]>` and `Option<string>` that return a span over the whole array or string. It takes the option by `ref`, so call it on a variable.
