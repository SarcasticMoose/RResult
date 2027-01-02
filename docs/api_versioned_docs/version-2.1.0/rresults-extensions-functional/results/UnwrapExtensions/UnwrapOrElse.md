---
title: "UnwrapExtensions.UnwrapOrElse<T, TError> method"
sidebar_label: "UnwrapOrElse<T, TError>"
---

# UnwrapExtensions.UnwrapOrElse&lt;T,TError&gt; method

The value, or one computed from the error. Rust: `Result::unwrap_or_else`.

```csharp
public static T UnwrapOrElse<T, TError>(this Result<T, TError> result, Func<TError, T> defaultValue)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
