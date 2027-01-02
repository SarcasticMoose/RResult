---
title: "EnumerableExtensions.Traverse<TSource, T, TError> method"
sidebar_label: "Traverse<TSource, T, TError>"
---

# EnumerableExtensions.Traverse&lt;TSource,T,TError&gt; method (1 of 2)

Applies *selector* to each element; returns all values or the first error.

```csharp
public static Result<T[], TError> Traverse<TSource, T, TError>(this IEnumerable<TSource> source, 
    Func<TSource, Result<T, TError>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when *selector* returns a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# EnumerableExtensions.Traverse&lt;TSource,T,TError&gt; method (2 of 2)

Applies *selector* to each element; returns all values or the first error.

```csharp
public static Result<T[], TError> Traverse<TSource, T, TError>(this ReadOnlySpan<TSource> source, 
    Func<TSource, Result<T, TError>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when *selector* returns a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
