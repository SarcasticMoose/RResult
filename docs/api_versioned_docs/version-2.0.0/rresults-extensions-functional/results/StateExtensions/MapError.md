---
title: "StateExtensions.MapError<T, TError, TState, TNewError> method"
sidebar_label: "MapError<T, TError, TState, TNewError>"
---

# StateExtensions.MapError&lt;T,TError,TState,TNewError&gt; method

Maps the error. Rust: `Result::map_err`.

```csharp
public static Result<T, TNewError> MapError<T, TError, TState, TNewError>(
    this Result<T, TError> result, TState state, Func<TError, TState, TNewError> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
