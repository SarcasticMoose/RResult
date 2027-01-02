---
title: "OptionUnwrapExtensions class"
sidebar_label: "OptionUnwrapExtensions"
---

# OptionUnwrapExtensions class

Gets the value out of an option, with a fallback for `None`.

```csharp
public static class OptionUnwrapExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [UnwrapOr&lt;T&gt;](./UnwrapOr.md)(…) | The value, or *value* on `None`. Rust: `Option::unwrap_or`. |
| static [UnwrapOrDefault&lt;T&gt;](./UnwrapOrDefault.md)(…) | The value, or `default(T)` on `None`. Rust: `Option::unwrap_or_default`. |
| static [UnwrapOrElse&lt;T&gt;](./UnwrapOrElse.md)(…) | The value, or the result of *fallback* on `None`. Rust: `Option::unwrap_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
