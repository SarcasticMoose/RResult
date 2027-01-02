---
title: "OptionZipExtensions.ZipWith<T, TOther, TNew> method"
sidebar_label: "ZipWith<T, TOther, TNew>"
---

# OptionZipExtensions.ZipWith&lt;T,TOther,TNew&gt; method

Combines both values when both are `Some`. Rust: `Option::zip_with`.

```csharp
public static Option<TNew> ZipWith<T, TOther, TNew>(this Option<T> opt, Option<TOther> other, 
    Func<T, TOther, TNew> combine)
```

## See Also

* class [OptionZipExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
