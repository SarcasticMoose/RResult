---
title: "OptionEnumerableExtensions.Sequence<T> method"
sidebar_label: "Sequence<T>"
---

# OptionEnumerableExtensions.Sequence&lt;T&gt; method (1 of 2)

All values, or `None` if any element is `None`. Rust: `collect::<Option<Vec<T>>>()`.

```csharp
public static Option<T[]> Sequence<T>(this IEnumerable<Option<T>> options)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)

---

# OptionEnumerableExtensions.Sequence&lt;T&gt; method (2 of 2)

All values, or `None` if any element is `None`. Rust: `collect::<Option<Vec<T>>>()`.

```csharp
public static Option<T[]> Sequence<T>(this ReadOnlySpan<Option<T>> options)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
