---
title: "EnumerableExtensions.Errors<T, TError> method"
sidebar_label: "Errors<T, TError>"
---

# EnumerableExtensions.Errors&lt;T,TError&gt; method

Yields the error of each `Err` and skips each `Ok`.

```csharp
public static IEnumerable<TError> Errors<T, TError>(this IEnumerable<Result<T, TError>> results)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when an element is a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
