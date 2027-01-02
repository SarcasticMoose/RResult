---
title: "UnwrapExtensions.UnwrapOr<T, TError> method"
sidebar_label: "UnwrapOr<T, TError>"
---

# UnwrapExtensions.UnwrapOr&lt;T,TError&gt; method

The value, or *defaultValue*. Rust: `Result::unwrap_or`.

```csharp
public static T UnwrapOr<T, TError>(this Result<T, TError> result, T defaultValue)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
