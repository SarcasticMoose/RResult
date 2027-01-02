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
| static [AndThenAsync&lt;T,TError,TNew&gt;](./AndThenAsync.md)(…) | Awaits the result, then `AndThen`. (6 methods) |
| static [InspectAsync&lt;T,TError&gt;](./InspectAsync.md)(…) | Awaits the result, then `Inspect`. (6 methods) |
| static [InspectErrorAsync&lt;T,TError&gt;](./InspectErrorAsync.md)(…) | Awaits the result, then `InspectError`. (6 methods) |
| static [MapAsync&lt;T,TError,TNew&gt;](./MapAsync.md)(…) | Awaits the result, then `Map`. (6 methods) |
| static [MapErrorAsync&lt;T,TError,TNewError&gt;](./MapErrorAsync.md)(…) | Awaits the result, then `MapError`. (6 methods) |
| static [MatchAsync&lt;T,TError,TResult&gt;](./MatchAsync.md)(…) | Awaits the result, then `Match`. (6 methods) |
| static [OrElseAsync&lt;T,TError,TNewError&gt;](./OrElseAsync.md)(…) | Awaits the result, then `OrElse`. (6 methods) |
| static [UnwrapOrAsync&lt;T,TError&gt;](./UnwrapOrAsync.md)(…) | Awaits the result, then `UnwrapOr`. (2 methods) |
| static [UnwrapOrElseAsync&lt;T,TError&gt;](./UnwrapOrElseAsync.md)(…) | Awaits the result, then `UnwrapOrElse`. (6 methods) |

## Remarks

A completed source is handed straight to the sync method (or to [`ResultAsyncExtensions`](../ResultAsyncExtensions/index.md)), so it does not allocate. Only a source that is still running awaits, in one small state machine. The `Task` overloads wrap the task in a `ValueTask` (no allocation) and forward.

## See Also

* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
