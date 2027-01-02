---
title: "OptionNullableValueExtensions class"
sidebar_label: "OptionNullableValueExtensions"
---

# OptionNullableValueExtensions class

C# `Nullable<T>` conversions for value types. Not in Rust.

```csharp
public static class OptionNullableValueExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [ToNullable&lt;T&gt;](./ToNullable.md)(…) | `None` to `null`, `Some` to the value. |
| static [ToOption&lt;T&gt;](./ToOption.md)(…) | `null` to `None`, a value to `Some`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
