---
title: "OptionsExtensions class"
sidebar_label: "OptionsExtensions"
---

# OptionsExtensions class

`Expect` and conversions from an option to a result.

```csharp
public static class OptionsExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Expect&lt;T&gt;](./Expect.md)(…) | Returns the contained value if the Option is `Some`. |
| static [OkOr&lt;T,TError&gt;](./OkOr.md)(…) | `Some(v)` to `Ok(v)`, `None` to `Err(error)`. Rust: `Option::ok_or`. |
| static [OkOrElse&lt;T,TError&gt;](./OkOrElse.md)(…) | `Some(v)` to `Ok(v)`, `None` to `Err(error())`. Rust: `Option::ok_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
