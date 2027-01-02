---
title: "UnwrapExtensions.UnwrapErrorOrThrow<T, TError> method"
sidebar_label: "UnwrapErrorOrThrow<T, TError>"
---

# UnwrapExtensions.UnwrapErrorOrThrow&lt;T,TError&gt; method

The error, or throws. Rust: `Result::unwrap_err`.

```csharp
public static TError UnwrapErrorOrThrow<T, TError>(this Result<T, TError> result)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is a success or `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
