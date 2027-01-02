---
title: "ResultEnumerable<T>.Enumerator<T> structure"
sidebar_label: "ResultEnumerable<T>.Enumerator<T>"
---

# ResultEnumerable&lt;T&gt;.Enumerator&lt;T&gt; structure

Allocation-free enumerator over the result's value, if any.

```csharp
public struct Enumerator<T> : IEnumerator<T>
```

## Public Members

| name | description |
| --- | --- |
| [Current](./Current.md) { get; } | The current value. |
| [Dispose](./Dispose.md)() | Does nothing; the enumerator holds no resources. |
| [MoveNext](./MoveNext.md)() | Moves to the value; returns `false` once it has been read or when there is none. |
| [Reset](./Reset.md)() | Moves back to before the value. |

## See Also

* struct [ResultEnumerable&lt;T&gt;](../ResultEnumerable-1/index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
