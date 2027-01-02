---
title: "EnumerableExtensions.Partition<T, TError> method"
sidebar_label: "Partition<T, TError>"
---

# EnumerableExtensions.Partition&lt;T,TError&gt; method

Splits the results into the values of the `Ok` ones and the errors of the `Err` ones, keeping their order.

```csharp
public static (T[] Values, TError[] Errors) Partition<T, TError>(
    this IEnumerable<Result<T, TError>> results)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when an element is a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
