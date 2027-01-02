---
title: "UnwrapExtensions.ExpectError<T, TError> method"
sidebar_label: "ExpectError<T, TError>"
---

# UnwrapExtensions.ExpectError&lt;T,TError&gt; method

The error, or throws with *message*. Rust: `Result::expect_err`.

```csharp
public static TError ExpectError<T, TError>(this Result<T, TError> result, string message)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is a success or `default`. |

## See Also

* class [UnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
