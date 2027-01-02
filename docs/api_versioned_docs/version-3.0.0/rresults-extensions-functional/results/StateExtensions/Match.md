---
title: "StateExtensions.Match<T, TError, TState, TResult> method"
sidebar_label: "Match<T, TError, TState, TResult>"
---

# StateExtensions.Match&lt;T,TError,TState,TResult&gt; method

Maps both cases. Rust: `Result::map_or_else` with two closures.

```csharp
public static TResult Match<T, TError, TState, TResult>(this Result<T, TError> result, 
    TState state, Func<T, TState, TResult> ok, Func<TError, TState, TResult> error)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
