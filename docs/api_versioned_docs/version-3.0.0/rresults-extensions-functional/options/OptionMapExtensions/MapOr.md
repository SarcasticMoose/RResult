---
title: "OptionMapExtensions.MapOr<T, TNew> method"
sidebar_label: "MapOr<T, TNew>"
---

# OptionMapExtensions.MapOr&lt;T,TNew&gt; method

Maps the value, or returns *defaultValue* on `None`. Rust: `Option::map_or`.

```csharp
public static TNew MapOr<T, TNew>(this Option<T> opt, TNew defaultValue, Func<T, TNew> map)
```

## See Also

* class [OptionMapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
