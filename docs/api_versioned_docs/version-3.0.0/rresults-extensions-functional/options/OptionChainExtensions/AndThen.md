---
title: "OptionChainExtensions.AndThen<T, TNew> method"
sidebar_label: "AndThen<T, TNew>"
---

# OptionChainExtensions.AndThen&lt;T,TNew&gt; method

Chains an operation that returns an option. Rust: `Option::and_then`.

```csharp
public static Option<TNew> AndThen<T, TNew>(this Option<T> opt, Func<T, Option<TNew>> next)
```

## See Also

* class [OptionChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
