---
title: "ChainExtensions.Flatten<T, TError> method"
sidebar_label: "Flatten<T, TError>"
---

# ChainExtensions.Flatten&lt;T,TError&gt; method

Removes one level of nesting. Rust: `Result::flatten`.

```csharp
public static Result<T, TError> Flatten<T, TError>(this Result<Result<T, TError>, TError> result)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
