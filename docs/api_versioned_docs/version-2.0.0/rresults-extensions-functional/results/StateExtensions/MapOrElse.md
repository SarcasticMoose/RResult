---
title: "StateExtensions.MapOrElse<T, TError, TState, TNew> method"
sidebar_label: "MapOrElse<T, TError, TState, TNew>"
---

# StateExtensions.MapOrElse&lt;T,TError,TState,TNew&gt; method

Maps the value, or computes a default from the error. Rust: `Result::map_or_else`.

```csharp
public static TNew MapOrElse<T, TError, TState, TNew>(this Result<T, TError> result, TState state, 
    Func<TError, TState, TNew> defaultValue, Func<T, TState, TNew> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
