---
title: "StateExtensions.Map<T, TError, TState, TNew> method"
sidebar_label: "Map<T, TError, TState, TNew>"
---

# StateExtensions.Map&lt;T,TError,TState,TNew&gt; method

Maps the value. Rust: `Result::map`.

```csharp
public static Result<TNew, TError> Map<T, TError, TState, TNew>(this Result<T, TError> result, 
    TState state, Func<T, TState, TNew> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
