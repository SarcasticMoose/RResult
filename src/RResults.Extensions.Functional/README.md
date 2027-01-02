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
| Unwrap | `Expect` (the exception message uses `IError.Message`, or `ToString()` for other error types), `UnwrapErrorOrThrow`, `ExpectError`, `UnwrapOr`, `UnwrapOrElse`, `UnwrapOrDefault`; `UnwrapOrThrow` is on `Result<T, TError>` itself |
| Convert | `Transpose` (between `Result<Option<T>, E>` and `Option<Result<T, E>>`), `AsEnumerable` |
| Collections | `Sequence`, `Traverse` (both stop at the first error), `Values`, `Errors`, `Partition` (keep going past errors) |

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

### Async

`MapAsync`, `MapErrorAsync`, `AndThenAsync`, `OrElseAsync`, `InspectAsync`, `InspectErrorAsync`, `UnwrapOrElseAsync` and `MatchAsync` take async callbacks on a `Result`, and sync or async callbacks on a `Task<Result>` or `ValueTask<Result>`. `UnwrapOrAsync` also works on the task. Every async method returns a `ValueTask` and is in `RResults.Extensions.Functional.Results.Async`, except `Result.TryAsync`, which sits next to `Result.Try` in `RResults.Extensions.Functional.Results`. You can chain these calls without awaiting each step:

```csharp
var name = await Result.TryAsync(
        () => httpClient.GetStringAsync(url),
        ex => new HttpError(ex.Message))
    .MapAsync(json => ParseUser(json))
    .AndThenAsync(user => LoadProfileAsync(user.Id))
    .MatchAsync(
        ok: profile => profile.DisplayName,
        error: e => "unknown");
```

LINQ query syntax works with `Task<Result>` and `ValueTask<Result>` too, which is the closest C# gets to Rust's `.await?`. Sync and async steps can be mixed in any order, and the first error stops the query:

```csharp
var profile = await (from json in FetchAsync(url)
                     from user in ParseUser(json)
                     from p in LoadProfileAsync(user.Id)
                     select p);
```

`Result.TryAsync` awaits a function and turns an exception into an error. `OperationCanceledException` is rethrown. `TraverseAsync` runs an async selector over a sequence one element at a time and stops at the first error.

## Option

The `Option<T>` methods follow Rust's `Option` API. A method that works on the value skips `None`:

```csharp
using RResults.Extensions.Functional.Options;

var name = FindUser(id)
    .Filter(user => user.IsActive)
    .Map(user => user.Name)
    .UnwrapOr("stranger");

Result<User, string> user = FindUser(id).OkOr("user not found"); // None -> Err("user not found")
```

| Group | Methods |
|---|---|
| Transform | `Map`, `MapOr`, `MapOrElse` |
| Chain | `AndThen`, `And`, `OrElse`, `Or`, `Xor`, `Filter`, `Flatten` |
| Combine | `Zip`, `ZipWith`, `Unzip` |
| Inspect | `Inspect`, `IsSomeAnd`, `IsNoneOr` |
| Unwrap | `UnwrapOr`, `UnwrapOrElse`, `UnwrapOrDefault`, `Expect` (throws `InvalidOperationException` with your message on `None`) |
| Convert | `OkOr`, `OkOrElse`, `ToOption` and `ToNullable` (to and from `null`), `AsEnumerable`, `AsSlice` |
| Collections | `Sequence`, `Traverse`, `TryTraverse` (stop at the first `None`), `Values`, `FilterMap` (skip each `None`) |

LINQ query syntax works on options too, and the first `None` ends the query. A `select` that returns `null` gives `None`.

`AsSlice` returns a span with one element on `Some` and an empty span on `None`. It has overloads for `Option<T[]>` and `Option<string>` that return a span over the whole array or string. It takes the option by `ref`, so call it on a variable.

The async versions are in `RResults.Extensions.Functional.Options.Async` and return `ValueTask`. Callbacks and sources can be `Task` or `ValueTask`. `MapAsync`, `AndThenAsync`, `OrElseAsync`, `FilterAsync`, `InspectAsync`, `UnwrapOrAsync`, `UnwrapOrElseAsync`, `MatchAsync` and query syntax work on a `Task<Option<T>>` or `ValueTask<Option<T>>`, so you can chain them and await once:

```csharp
using RResults.Extensions.Functional.Options.Async;

var name = await FindUserAsync(id)
    .AndThenAsync(user => FindProfileAsync(user.Id))
    .MapAsync(profile => profile.DisplayName)
    .UnwrapOrAsync("stranger");
```
