---
title: "ResultAsyncExtensions class"
sidebar_label: "ResultAsyncExtensions"
---

# ResultAsyncExtensions class

Result operations with async callbacks.

```csharp
public static class ResultAsyncExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AndThenAsync&lt;T,TError,TNew&gt;](./AndThenAsync.md)(…) | Async `AndThen`: chains an async operation that can fail. (2 methods) |
| static [InspectAsync&lt;T,TError&gt;](./InspectAsync.md)(…) | Async `Inspect`: runs *action* on the value. (2 methods) |
| static [InspectErrorAsync&lt;T,TError&gt;](./InspectErrorAsync.md)(…) | Async `InspectError`: runs *action* on the error. (2 methods) |
| static [MapAsync&lt;T,TError,TNew&gt;](./MapAsync.md)(…) | Async `Map`: maps the success value, leaving an error untouched. (2 methods) |
| static [MapErrorAsync&lt;T,TError,TNewError&gt;](./MapErrorAsync.md)(…) | Async `MapError`: maps the error, leaving a success value untouched. (2 methods) |
| static [MatchAsync&lt;T,TError,TResult&gt;](./MatchAsync.md)(…) | Async `Match`: returns the task of the callback for the current case. (2 methods) |
| static [OrElseAsync&lt;T,TError,TNewError&gt;](./OrElseAsync.md)(…) | Async `OrElse`: recovers from an error with an async operation. (2 methods) |
| static [UnwrapOrElseAsync&lt;T,TError&gt;](./UnwrapOrElseAsync.md)(…) | Async `UnwrapOrElse`: returns the value, or computes one from the error. (2 methods) |

## Remarks

The methods are not `async`: a synchronous branch or an already completed callback returns a ValueTask without allocating. A `Task` returned by a callback is wrapped in a `ValueTask` (no allocation), so both callback kinds share one implementation. The `ValueTask` overloads have priority, so `async` lambdas bind to them.

## See Also

* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
