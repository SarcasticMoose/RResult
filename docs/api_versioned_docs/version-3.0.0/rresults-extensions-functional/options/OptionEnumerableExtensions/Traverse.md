---
title: "OptionEnumerableExtensions.Traverse<TSource, T> method"
sidebar_label: "Traverse<TSource, T>"
---

# OptionEnumerableExtensions.Traverse&lt;TSource,T&gt; method (1 of 2)

Applies *selector* to each element; returns all values, or `None` at the first `None`.

```csharp
public static Option<T[]> Traverse<TSource, T>(this IEnumerable<TSource> source, 
    Func<TSource, Option<T>> selector)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)

---

# OptionEnumerableExtensions.Traverse&lt;TSource,T&gt; method (2 of 2)

Applies *selector* to each element; returns all values, or `None` at the first `None`.

```csharp
public static Option<T[]> Traverse<TSource, T>(this ReadOnlySpan<TSource> source, 
    Func<TSource, Option<T>> selector)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
