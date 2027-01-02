---
title: "ResultEnumerable<T> structure"
sidebar_label: "ResultEnumerable<T>"
---

# ResultEnumerable&lt;T&gt; structure

Zero or one values, returned by `AsEnumerable`. `foreach` uses the struct [`Enumerator`](../ResultEnumerable-1-Enumerator-1/index.md).

```csharp
public struct ResultEnumerable<T> : IEnumerable<T>
```

## Public Members

| name | description |
| --- | --- |
| [GetEnumerator](./GetEnumerator.md)() | Allocation-free enumerator for `foreach`. |
| struct [Enumerator&lt;T&gt;](../ResultEnumerable-1-Enumerator-1/index.md) | Allocation-free enumerator over the result's value, if any. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
