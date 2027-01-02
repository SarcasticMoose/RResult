---
title: "OptionAsyncLinqExtensions class"
sidebar_label: "OptionAsyncLinqExtensions"
---

# OptionAsyncLinqExtensions class

LINQ query syntax for async options; sources and steps may be `Task`, `ValueTask` or sync.

```csharp
public static class OptionAsyncLinqExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Select&lt;T,TNew&gt;](./Select.md)(…) | Async source, sync projection. (2 methods) |
| static [SelectMany&lt;T,TNext,TNew&gt;](./SelectMany.md)(…) | Sync source, async next step. (8 methods) |

## See Also

* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
