---
title: "OptionMapExtensions.Map<T, TNew> method"
sidebar_label: "Map<T, TNew>"
---

# OptionMapExtensions.Map&lt;T,TNew&gt; method

Maps the value if `Some`. Rust: `Option::map`.

```csharp
public static Option<TNew> Map<T, TNew>(this Option<T> opt, Func<T, TNew> map)
```

## See Also

* class [OptionMapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
