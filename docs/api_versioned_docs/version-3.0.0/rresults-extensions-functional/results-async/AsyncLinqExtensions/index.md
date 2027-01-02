---
title: "AsyncLinqExtensions class"
sidebar_label: "AsyncLinqExtensions"
---

# AsyncLinqExtensions class

LINQ query syntax for async results; sources and steps may be `Task`, `ValueTask` or sync. Each step produces a `ValueTask` and uses no closures, so a query allocates only when a step is truly asynchronous.

```csharp
public static class AsyncLinqExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Select&lt;T,TError,TNew&gt;](./Select.md)(…) | Async source, sync projection. (2 methods) |
| static [SelectMany&lt;T,TError,TNext,TNew&gt;](./SelectMany.md)(…) | Sync source, async next step. (8 methods) |

## See Also

* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
