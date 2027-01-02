---
title: "OptionEnumerator<T> structure"
sidebar_label: "OptionEnumerator<T>"
---

# OptionEnumerator&lt;T&gt; structure

Yields the value of a [`Option`](../Option-1/index.md) once when `Some`, and nothing when `None`.

```csharp
public struct OptionEnumerator<T>
```

## Public Members

| name | description |
| --- | --- |
| [Current](./Current.md) { get; } | The yielded value; `default` before the first [`MoveNext`](./MoveNext.md). |
| [MoveNext](./MoveNext.md)() | Advances to the value; `false` once it is yielded or on `None`. |

## See Also

* namespace [RResults.Options](../../index.md)
