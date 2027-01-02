---
title: "OptionPredicateExtensions.IsNoneOr<T> method"
sidebar_label: "IsNoneOr<T>"
---

# OptionPredicateExtensions.IsNoneOr&lt;T&gt; method

`None`, or the value matches. Rust: `Option::is_none_or`.

```csharp
public static bool IsNoneOr<T>(this Option<T> opt, Func<T, bool> predicate)
```

## See Also

* class [OptionPredicateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
