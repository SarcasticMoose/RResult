---
title: "OptionLinqExtensions.Select<T, TNew> method"
sidebar_label: "Select<T, TNew>"
---

# OptionLinqExtensions.Select&lt;T,TNew&gt; method

Maps the value. Used by `select`. A `null` result gives `None`.

```csharp
public static Option<TNew> Select<T, TNew>(this Option<T> option, Func<T, TNew> selector)
```

## See Also

* class [OptionLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
