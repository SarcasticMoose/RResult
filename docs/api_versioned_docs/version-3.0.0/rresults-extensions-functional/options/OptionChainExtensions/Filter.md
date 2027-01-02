---
title: "OptionChainExtensions.Filter<T> method"
sidebar_label: "Filter<T>"
---

# OptionChainExtensions.Filter&lt;T&gt; method

Keeps the value only when *predicate* holds. Rust: `Option::filter`.

```csharp
public static Option<T> Filter<T>(this Option<T> opt, Func<T, bool> predicate)
```

## See Also

* class [OptionChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
