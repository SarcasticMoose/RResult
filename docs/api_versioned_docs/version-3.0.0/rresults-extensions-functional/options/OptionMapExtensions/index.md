---
title: "OptionMapExtensions class"
sidebar_label: "OptionMapExtensions"
---

# OptionMapExtensions class

Transforms the value of an option.

```csharp
public static class OptionMapExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Map&lt;T,TNew&gt;](./Map.md)(…) | Maps the value if `Some`. Rust: `Option::map`. |
| static [MapOr&lt;T,TNew&gt;](./MapOr.md)(…) | Maps the value, or returns *defaultValue* on `None`. Rust: `Option::map_or`. |
| static [MapOrElse&lt;T,TNew&gt;](./MapOrElse.md)(…) | Maps the value, or computes a default on `None`. Rust: `Option::map_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
