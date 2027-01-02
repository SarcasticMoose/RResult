---
title: "OptionLinqExtensions.SelectMany<T, TNext> method"
sidebar_label: "SelectMany<T, TNext>"
---

# OptionLinqExtensions.SelectMany&lt;T,TNext&gt; method (1 of 2)

Chains an option that depends on the value (flattening, no projection). Used by `from ... from`.

```csharp
public static Option<TNext> SelectMany<T, TNext>(this Option<T> option, Func<T, Option<TNext>> next)
```

## See Also

* class [OptionLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)

---

# OptionLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (2 of 2)

Chains a second option and projects both values. Used by `from ... from ... select`.

```csharp
public static Option<TNew> SelectMany<T, TNext, TNew>(this Option<T> option, 
    Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
