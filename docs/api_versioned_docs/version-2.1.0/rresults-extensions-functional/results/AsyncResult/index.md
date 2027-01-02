---
title: "AsyncResult class"
sidebar_label: "AsyncResult"
---

# AsyncResult class

Async helpers for creating results.

```csharp
public static class AsyncResult
```

## Public Members

| name | description |
| --- | --- |
| static [TraverseAsync&lt;TSource,T,TError&gt;](./TraverseAsync.md)(…) | Applies an async selector one element at a time; returns all values or the first error. (2 methods) |
| static [TryAsync&lt;T,TError&gt;](./TryAsync.md)(…) | Awaits *func* and turns an exception into an error; cancellation is rethrown. (2 methods) |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
