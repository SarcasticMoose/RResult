---
title: "OptionLinqExtensions.Where<T> method"
sidebar_label: "Where<T>"
---

# OptionLinqExtensions.Where&lt;T&gt; method

Keeps the value while *predicate* holds. Used by `where`.

```csharp
public static Option<T> Where<T>(this Option<T> option, Func<T, bool> predicate)
```

## See Also

* class [OptionLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
