---
title: "OptionMapExtensions.MapOrElse<T, TNew> method"
sidebar_label: "MapOrElse<T, TNew>"
---

# OptionMapExtensions.MapOrElse&lt;T,TNew&gt; method

Maps the value, or computes a default on `None`. Rust: `Option::map_or_else`.

```csharp
public static TNew MapOrElse<T, TNew>(this Option<T> opt, Func<TNew> defaultFn, Func<T, TNew> map)
```

## See Also

* class [OptionMapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
