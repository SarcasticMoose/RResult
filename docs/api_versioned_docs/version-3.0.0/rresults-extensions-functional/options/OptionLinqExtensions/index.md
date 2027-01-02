---
title: "OptionLinqExtensions class"
sidebar_label: "OptionLinqExtensions"
---

# OptionLinqExtensions class

LINQ query syntax for Option; `None` short-circuits every step.

```csharp
public static class OptionLinqExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Select&lt;T,TNew&gt;](./Select.md)(…) | Maps the value. Used by `select`. A `null` result gives `None`. |
| static [SelectMany&lt;T,TNext&gt;](./SelectMany.md)(…) | Chains an option that depends on the value (flattening, no projection). Used by `from ... from`. |
| static [SelectMany&lt;T,TNext,TNew&gt;](./SelectMany.md)(…) | Chains a second option and projects both values. Used by `from ... from ... select`. |
| static [Where&lt;T&gt;](./Where.md)(…) | Keeps the value while *predicate* holds. Used by `where`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
