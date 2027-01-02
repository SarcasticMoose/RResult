---
title: "ChainExtensions.Or<T, TError, TNewError> method"
sidebar_label: "Or<T, TError, TNewError>"
---

# ChainExtensions.Or&lt;T,TError,TNewError&gt; method

*other* on failure. Rust: `Result::or`.

```csharp
public static Result<T, TNewError> Or<T, TError, TNewError>(this Result<T, TError> result, 
    Result<T, TNewError> other)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
