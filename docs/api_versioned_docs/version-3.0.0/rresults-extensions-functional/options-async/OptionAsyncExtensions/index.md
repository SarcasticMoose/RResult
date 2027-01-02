---
title: "OptionAsyncExtensions class"
sidebar_label: "OptionAsyncExtensions"
---

# OptionAsyncExtensions class

Option operations with async callbacks.

```csharp
public static class OptionAsyncExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AndThenAsync&lt;T,TNew&gt;](./AndThenAsync.md)(…) | Async `AndThen`: chains an async operation that may return `None`. (2 methods) |
| static [FilterAsync&lt;T&gt;](./FilterAsync.md)(…) | Async `Filter`: keeps the value while the async predicate holds. (2 methods) |
| static [InspectAsync&lt;T&gt;](./InspectAsync.md)(…) | Async `Inspect`: runs *action* on the value of a `Some`. (2 methods) |
| static [MapAsync&lt;T,TNew&gt;](./MapAsync.md)(…) | Async `Map`: maps the value of a `Some`, leaving `None` untouched. (2 methods) |
| static [MatchAsync&lt;T,TResult&gt;](./MatchAsync.md)(…) | Async `Match`: returns the callback's result for the current case. (2 methods) |
| static [OrElseAsync&lt;T&gt;](./OrElseAsync.md)(…) | Async `OrElse`: computes an alternative option when `None`. (2 methods) |
| static [UnwrapOrElseAsync&lt;T&gt;](./UnwrapOrElseAsync.md)(…) | Async `UnwrapOrElse`: returns the value, or computes one for `None`. (2 methods) |

## Remarks

The `ValueTask` overloads have priority, so `async` lambdas bind to them.

## See Also

* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
