---
title: "ChainExtensions.AndThen<T, TError, TNew> method"
sidebar_label: "AndThen<T, TError, TNew>"
---

# ChainExtensions.AndThen&lt;T,TError,TNew&gt; method

Chains an operation that can fail. Rust: `Result::and_then`.

```csharp
public static Result<TNew, TError> AndThen<T, TError, TNew>(this Result<T, TError> result, 
    Func<T, Result<TNew, TError>> next)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
