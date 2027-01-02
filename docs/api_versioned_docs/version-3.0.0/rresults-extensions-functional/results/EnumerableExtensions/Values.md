---
title: "EnumerableExtensions.Values<T, TError> method"
sidebar_label: "Values<T, TError>"
---

# EnumerableExtensions.Values&lt;T,TError&gt; method

Yields the value of each `Ok` and skips each `Err`. Rust: `flatten` over results.

```csharp
public static IEnumerable<T> Values<T, TError>(this IEnumerable<Result<T, TError>> results)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when an element is a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
