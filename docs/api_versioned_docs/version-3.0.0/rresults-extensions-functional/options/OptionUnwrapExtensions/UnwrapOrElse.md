---
title: "OptionUnwrapExtensions.UnwrapOrElse<T> method"
sidebar_label: "UnwrapOrElse<T>"
---

# OptionUnwrapExtensions.UnwrapOrElse&lt;T&gt; method

The value, or the result of *fallback* on `None`. Rust: `Option::unwrap_or_else`.

```csharp
public static T UnwrapOrElse<T>(this Option<T> opt, Func<T> fallback)
```

## See Also

* class [OptionUnwrapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
