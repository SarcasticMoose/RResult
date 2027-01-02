---
title: "StateExtensions.OrElse<T, TError, TState, TNewError> method"
sidebar_label: "OrElse<T, TError, TState, TNewError>"
---

# StateExtensions.OrElse&lt;T,TError,TState,TNewError&gt; method

Recovers from an error. Rust: `Result::or_else`.

```csharp
public static Result<T, TNewError> OrElse<T, TError, TState, TNewError>(
    this Result<T, TError> result, TState state, Func<TError, TState, Result<T, TNewError>> recover)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
