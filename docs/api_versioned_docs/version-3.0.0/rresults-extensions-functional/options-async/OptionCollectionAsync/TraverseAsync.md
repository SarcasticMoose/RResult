---
title: "OptionCollectionAsync.TraverseAsync<TSource, T> method"
sidebar_label: "TraverseAsync<TSource, T>"
---

# OptionCollectionAsync.TraverseAsync&lt;TSource,T&gt; method (1 of 2)

Applies an async selector one element at a time; returns all values, or `None` at the first `None`.

```csharp
public static ValueTask<Option<T[]>> TraverseAsync<TSource, T>(this IEnumerable<TSource> source, 
    Func<TSource, Task<Option<T>>> selector)
```

## See Also

* class [OptionCollectionAsync](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionCollectionAsync.TraverseAsync&lt;TSource,T&gt; method (2 of 2)

Applies an async selector one element at a time; returns all values, or `None` at the first `None`.

```csharp
public static ValueTask<Option<T[]>> TraverseAsync<TSource, T>(this IEnumerable<TSource> source, 
    Func<TSource, ValueTask<Option<T>>> selector)
```

## See Also

* class [OptionCollectionAsync](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
