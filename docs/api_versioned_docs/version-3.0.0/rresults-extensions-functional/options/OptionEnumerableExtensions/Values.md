---
title: "OptionEnumerableExtensions.Values<T> method"
sidebar_label: "Values<T>"
---

# OptionEnumerableExtensions.Values&lt;T&gt; method

Yields the value of each `Some` and skips each `None`. Rust: `flatten` over options.

```csharp
public static IEnumerable<T> Values<T>(this IEnumerable<Option<T>> options)
```

## See Also

* class [OptionEnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
