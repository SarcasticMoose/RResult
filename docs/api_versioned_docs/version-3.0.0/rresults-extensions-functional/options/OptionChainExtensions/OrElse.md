---
title: "OptionChainExtensions.OrElse<T> method"
sidebar_label: "OrElse<T>"
---

# OptionChainExtensions.OrElse&lt;T&gt; method

The option if `Some`, else the result of *alternative*. Rust: `Option::or_else`.

```csharp
public static Option<T> OrElse<T>(this Option<T> opt, Func<Option<T>> alternative)
```

## See Also

* class [OptionChainExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
