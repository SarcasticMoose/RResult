---
title: "EnumerableExtensions class"
sidebar_label: "EnumerableExtensions"
---

# EnumerableExtensions class

Operations on sequences of results.

```csharp
public static class EnumerableExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Errors&lt;T,TError&gt;](./Errors.md)(…) | Yields the error of each `Err` and skips each `Ok`. |
| static [Partition&lt;T,TError&gt;](./Partition.md)(…) | Splits the results into the values of the `Ok` ones and the errors of the `Err` ones, keeping their order. |
| static [Sequence&lt;T,TError&gt;](./Sequence.md)(…) | All values, or the first error. Rust: `collect::<Result<Vec<T>, E>>()`. (2 methods) |
| static [Traverse&lt;TSource,T,TError&gt;](./Traverse.md)(…) | Applies *selector* to each element; returns all values or the first error. (2 methods) |
| static [TryTraverse&lt;TSource,T,TError&gt;](./TryTraverse.md)(…) | Applies *selector* and writes each value into *destination* without allocating. Returns the number written, or the first error. Rust: `collect` into a preallocated buffer. |
| static [Values&lt;T,TError&gt;](./Values.md)(…) | Yields the value of each `Ok` and skips each `Err`. Rust: `flatten` over results. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
