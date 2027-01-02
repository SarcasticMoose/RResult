---
title: "EnumerableExtensions.TryTraverse<TSource, T, TError> method"
sidebar_label: "TryTraverse<TSource, T, TError>"
---

# EnumerableExtensions.TryTraverse&lt;TSource,T,TError&gt; method

Applies *selector* and writes each value into *destination* without allocating. Returns the number written, or the first error. Rust: `collect` into a preallocated buffer.

```csharp
public static Result<int, TError> TryTraverse<TSource, T, TError>(
    this ReadOnlySpan<TSource> source, Span<T> destination, 
    Func<TSource, Result<T, TError>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentException | Thrown when *destination* is shorter than *source*. |
| InvalidOperationException | Thrown when *selector* returns a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
