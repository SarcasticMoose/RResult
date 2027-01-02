---
title: "ChainExtensions.OrElse<T, TError, TNewError> method"
sidebar_label: "OrElse<T, TError, TNewError>"
---

# ChainExtensions.OrElse&lt;T,TError,TNewError&gt; method

Recovers from an error. Rust: `Result::or_else`.

```csharp
public static Result<T, TNewError> OrElse<T, TError, TNewError>(this Result<T, TError> result, 
    Func<TError, Result<T, TNewError>> recover)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
