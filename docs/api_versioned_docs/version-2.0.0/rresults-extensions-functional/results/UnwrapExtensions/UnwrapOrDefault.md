---
title: "UnwrapExtensions.UnwrapOrDefault<T, TError> method"
sidebar_label: "UnwrapOrDefault<T, TError>"
---

# UnwrapExtensions.UnwrapOrDefault&lt;T,TError&gt; method

The value, or `default`. Rust: `Result::unwrap_or_default`.

```csharp
public static T? UnwrapOrDefault<T, TError>(this Result<T, TError> result)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
