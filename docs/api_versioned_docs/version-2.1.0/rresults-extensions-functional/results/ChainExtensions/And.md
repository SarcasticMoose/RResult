---
title: "ChainExtensions.And<T, TError, TNew> method"
sidebar_label: "And<T, TError, TNew>"
---

# ChainExtensions.And&lt;T,TError,TNew&gt; method

*other* on success. Rust: `Result::and`.

```csharp
public static Result<TNew, TError> And<T, TError, TNew>(this Result<T, TError> result, 
    Result<TNew, TError> other)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
