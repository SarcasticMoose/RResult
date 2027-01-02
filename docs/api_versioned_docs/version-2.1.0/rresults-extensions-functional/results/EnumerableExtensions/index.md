---
title: "EnumerableExtensions class"
sidebar_label: "EnumerableExtensions"
---

# EnumerableExtensions class

```csharp
public static class EnumerableExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Sequence&lt;T,TError&gt;](./Sequence.md)(…) | All values, or the first error. Rust: `collect::<Result<Vec<T>, E>>()`. (2 methods) |
| static [Traverse&lt;TSource,T,TError&gt;](./Traverse.md)(…) | Applies *selector* to each element; returns all values or the first error. (2 methods) |
| static [TryTraverse&lt;TSource,T,TError&gt;](./TryTraverse.md)(…) | Applies *selector* and writes each value into *destination* without allocating. Returns the number written, or the first error. Rust: `collect` into a preallocated buffer. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
