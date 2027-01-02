---
title: "LinqExtensions class"
sidebar_label: "LinqExtensions"
---

# LinqExtensions class

LINQ query syntax for Result; the first error short-circuits.

```csharp
public static class LinqExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Select&lt;T,TError,TNew&gt;](./Select.md)(…) | Maps the value. Rust: `Result::map`. Used by `select`. |
| static [SelectMany&lt;T,TError,TNext,TNew&gt;](./SelectMany.md)(…) | Chains a second result and projects both values. Used by `from ... from ... select`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
