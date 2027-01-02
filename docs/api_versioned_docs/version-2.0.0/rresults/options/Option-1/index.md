---
title: "Option<T> structure"
sidebar_label: "Option<T>"
---

# Option&lt;T&gt; structure

Either [`Some`](../Some-1/index.md) or [`None`](../None/index.md).

```csharp
public struct Option<T> : IUnion
```

## Public Members

| name | description |
| --- | --- |
| [Option](./constructor.md)(…) | Creates `Some`; `null` gives `None`. (2 constructors) |
| static [None](./None.md) { get; } | An empty option. |
| static [Some](./Some.md)(…) | Creates `Some`. |
| [HasValue](./HasValue.md) { get; } | Always `true`: `default` is a valid `None`. |
| [IsNone](./IsNone.md) { get; } | Whether the option is `None`. |
| [IsSome](./IsSome.md) { get; } | Whether the option is `Some`. |
| [GetEnumerator](./GetEnumerator.md)() | Enumerates the value once when `Some`; allocation-free `foreach`. |
| [Match&lt;TResult&gt;](./Match.md)(…) |  |
| [TryGetValue](./TryGetValue.md)(…) |  (2 methods) |
| [UnwrapOrThrow](./UnwrapOrThrow.md)() | Returns the value, or throws on `None`. |
| [implicit operator](./op_Implicit.md) |  (2 operators) |

## See Also

* namespace [RResults.Options](../../index.md)
