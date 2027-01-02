---
title: "OptionPredicateExtensions.IsSomeAnd<T> method"
sidebar_label: "IsSomeAnd<T>"
---

# OptionPredicateExtensions.IsSomeAnd&lt;T&gt; method

`Some` and the value matches. Rust: `Option::is_some_and`.

```csharp
public static bool IsSomeAnd<T>(this Option<T> opt, Func<T, bool> predicate)
```

## See Also

* class [OptionPredicateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
