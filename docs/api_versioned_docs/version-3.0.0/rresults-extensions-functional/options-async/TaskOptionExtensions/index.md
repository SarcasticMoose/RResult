---
title: "TaskOptionExtensions class"
sidebar_label: "TaskOptionExtensions"
---

# TaskOptionExtensions class

Option operations on `ValueTask<Option<T>>` and `Task<Option<T>>`, chainable without awaiting each step.

```csharp
public static class TaskOptionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AndThenAsync&lt;T,TNew&gt;](./AndThenAsync.md)(…) | Awaits the option, then `AndThen`. (6 methods) |
| static [FilterAsync&lt;T&gt;](./FilterAsync.md)(…) | Awaits the option, then `Filter`. (6 methods) |
| static [InspectAsync&lt;T&gt;](./InspectAsync.md)(…) | Awaits the option, then `Inspect`. (6 methods) |
| static [MapAsync&lt;T,TNew&gt;](./MapAsync.md)(…) | Awaits the option, then `Map`. (6 methods) |
| static [MatchAsync&lt;T,TResult&gt;](./MatchAsync.md)(…) | Awaits the option, then `Match`. (6 methods) |
| static [OrElseAsync&lt;T&gt;](./OrElseAsync.md)(…) | Awaits the option, then `OrElse`. (6 methods) |
| static [UnwrapOrAsync&lt;T&gt;](./UnwrapOrAsync.md)(…) | Awaits the option, then `UnwrapOr`. (2 methods) |
| static [UnwrapOrElseAsync&lt;T&gt;](./UnwrapOrElseAsync.md)(…) | Awaits the option, then `UnwrapOrElse`. (6 methods) |

## Remarks

The `ValueTask` callback overloads have priority, so `async` lambdas bind to them.

## See Also

* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
