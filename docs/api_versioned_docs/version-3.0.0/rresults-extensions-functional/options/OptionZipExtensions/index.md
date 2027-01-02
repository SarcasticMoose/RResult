---
title: "OptionZipExtensions class"
sidebar_label: "OptionZipExtensions"
---

# OptionZipExtensions class

Combines two options into one.

```csharp
public static class OptionZipExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Unzip&lt;T1,T2&gt;](./Unzip.md)(…) | Splits `Some((a, b))` into `(Some(a), Some(b))`; `None` gives `(None, None)`. Rust: `Option::unzip`. |
| static [Zip&lt;T,TOther&gt;](./Zip.md)(…) | `Some((a, b))` when both are `Some`. Rust: `Option::zip`. |
| static [ZipWith&lt;T,TOther,TNew&gt;](./ZipWith.md)(…) | Combines both values when both are `Some`. Rust: `Option::zip_with`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
