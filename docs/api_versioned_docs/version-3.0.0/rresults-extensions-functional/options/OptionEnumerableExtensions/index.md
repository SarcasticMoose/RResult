---
title: "OptionEnumerableExtensions class"
sidebar_label: "OptionEnumerableExtensions"
---

# OptionEnumerableExtensions class

Operations on sequences of options.

```csharp
public static class OptionEnumerableExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [FilterMap&lt;TSource,T&gt;](./FilterMap.md)(…) | Applies *selector* lazily and yields only the `Some` values. Rust: `filter_map`. |
| static [Sequence&lt;T&gt;](./Sequence.md)(…) | All values, or `None` if any element is `None`. Rust: `collect::<Option<Vec<T>>>()`. (2 methods) |
| static [Traverse&lt;TSource,T&gt;](./Traverse.md)(…) | Applies *selector* to each element; returns all values, or `None` at the first `None`. (2 methods) |
| static [TryTraverse&lt;TSource,T&gt;](./TryTraverse.md)(…) | Applies *selector* and writes each value into *destination* without allocating. Returns the number written, or `None` at the first `None`. |
| static [Values&lt;T&gt;](./Values.md)(…) | Yields the value of each `Some` and skips each `None`. Rust: `flatten` over options. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
