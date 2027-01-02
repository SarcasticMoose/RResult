---
title: "ResultCollectionAsync.TraverseAsync<TSource, T, TError> method"
sidebar_label: "TraverseAsync<TSource, T, TError>"
---

# ResultCollectionAsync.TraverseAsync&lt;TSource,T,TError&gt; method (1 of 2)

Applies an async selector one element at a time; returns all values or the first error.

```csharp
public static ValueTask<Result<T[], TError>> TraverseAsync<TSource, T, TError>(
    this IEnumerable<TSource> source, Func<TSource, Task<Result<T, TError>>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when *selector* returns a `default` result. |

## See Also

* class [ResultCollectionAsync](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultCollectionAsync.TraverseAsync&lt;TSource,T,TError&gt; method (2 of 2)

Applies an async selector one element at a time; returns all values or the first error.

```csharp
public static ValueTask<Result<T[], TError>> TraverseAsync<TSource, T, TError>(
    this IEnumerable<TSource> source, Func<TSource, ValueTask<Result<T, TError>>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when *selector* returns a `default` result. |

## See Also

* class [ResultCollectionAsync](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
