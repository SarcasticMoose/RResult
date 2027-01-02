---
title: "UnwrapExtensions.Expect<T, TError> method"
sidebar_label: "Expect<T, TError>"
---

# UnwrapExtensions.Expect&lt;T,TError&gt; method

The value, or throws with *message*. Rust: `Result::expect`.

```csharp
public static T Expect<T, TError>(this Result<T, TError> result, string message)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is an error or `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
