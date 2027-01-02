---
title: "OptionEnumerableExtensions.TryTraverse<TSource, T> method"
sidebar_label: "TryTraverse<TSource, T>"
---

# OptionEnumerableExtensions.TryTraverse&lt;TSource,T&gt; method

Applies *selector* and writes each value into *destination* without allocating. Returns the number written, or `None` at the first `None`.

```csharp
public static Option<int> TryTraverse<TSource, T>(this ReadOnlySpan<TSource> source, 
    Span<T> destination, Func<TSource, Option<T>> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentException | Thrown when *destination* is shorter than *source*. |

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
