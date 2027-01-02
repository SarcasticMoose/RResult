---
title: "OptionEnumerableExtensions.FilterMap<TSource, T> method"
sidebar_label: "FilterMap<TSource, T>"
---

# OptionEnumerableExtensions.FilterMap&lt;TSource,T&gt; method

Applies *selector* lazily and yields only the `Some` values. Rust: `filter_map`.

```csharp
public static IEnumerable<T> FilterMap<TSource, T>(this IEnumerable<TSource> source, 
    Func<TSource, Option<T>> selector)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
