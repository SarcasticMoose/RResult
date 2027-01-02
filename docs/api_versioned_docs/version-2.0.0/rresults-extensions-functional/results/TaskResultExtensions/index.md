---
title: "TaskResultExtensions class"
sidebar_label: "TaskResultExtensions"
---

# TaskResultExtensions class

Result operations on `ValueTask<Result<T, TError>>` and `Task<Result<T, TError>>`, chainable without awaiting each step.

```csharp
public static class TaskResultExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AndThenAsync&lt;T,TError,TNew&gt;](./AndThenAsync.md)(…) |  (6 methods) |
| static [InspectAsync&lt;T,TError&gt;](./InspectAsync.md)(…) |  (6 methods) |
| static [InspectErrorAsync&lt;T,TError&gt;](./InspectErrorAsync.md)(…) |  (6 methods) |
| static [MapAsync&lt;T,TError,TNew&gt;](./MapAsync.md)(…) |  (6 methods) |
| static [MapErrorAsync&lt;T,TError,TNewError&gt;](./MapErrorAsync.md)(…) |  (6 methods) |
| static [MatchAsync&lt;T,TError,TResult&gt;](./MatchAsync.md)(…) |  (6 methods) |
| static [OrElseAsync&lt;T,TError,TNewError&gt;](./OrElseAsync.md)(…) |  (6 methods) |
| static [UnwrapOrAsync&lt;T,TError&gt;](./UnwrapOrAsync.md)(…) |  (2 methods) |
| static [UnwrapOrElseAsync&lt;T,TError&gt;](./UnwrapOrElseAsync.md)(…) |  (6 methods) |

## Remarks

A completed source is handed straight to the sync method (or to [`ResultAsyncExtensions`](../../results-async/ResultAsyncExtensions/index.md)), so it does not allocate. Only a source that is still running awaits, in one small state machine. The `Task` overloads wrap the task in a `ValueTask` (no allocation) and forward.

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
