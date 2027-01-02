---
title: "UnwrapExtensions.UnwrapOrThrow<T, TError> method"
sidebar_label: "UnwrapOrThrow<T, TError>"
---

# UnwrapExtensions.UnwrapOrThrow&lt;T,TError&gt; method

The value, or throws. Rust: `Result::unwrap`.

```csharp
public static T UnwrapOrThrow<T, TError>(this Result<T, TError> result)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is an error or `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
