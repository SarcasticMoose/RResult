---
title: "StateExtensions.UnwrapOrElse<T, TError, TState> method"
sidebar_label: "UnwrapOrElse<T, TError, TState>"
---

# StateExtensions.UnwrapOrElse&lt;T,TError,TState&gt; method

The value, or one computed from the error. Rust: `Result::unwrap_or_else`.

```csharp
public static T UnwrapOrElse<T, TError, TState>(this Result<T, TError> result, TState state, 
    Func<TError, TState, T> defaultValue)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
