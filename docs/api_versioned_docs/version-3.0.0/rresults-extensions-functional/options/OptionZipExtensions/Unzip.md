---
title: "OptionZipExtensions.Unzip<T1, T2> method"
sidebar_label: "Unzip<T1, T2>"
---

# OptionZipExtensions.Unzip&lt;T1,T2&gt; method

Splits `Some((a, b))` into `(Some(a), Some(b))`; `None` gives `(None, None)`. Rust: `Option::unzip`.

```csharp
public static (Option<T1>, Option<T2>) Unzip<T1, T2>(this Option<(T1, T2)> opt)
```

## See Also

* class [OptionZipExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
