---
title: "StateExtensions.AndThen<T, TError, TState, TNew> method"
sidebar_label: "AndThen<T, TError, TState, TNew>"
---

# StateExtensions.AndThen&lt;T,TError,TState,TNew&gt; method

Chains an operation that can fail. Rust: `Result::and_then`.

```csharp
public static Result<TNew, TError> AndThen<T, TError, TState, TNew>(this Result<T, TError> result, 
    TState state, Func<T, TState, Result<TNew, TError>> next)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
