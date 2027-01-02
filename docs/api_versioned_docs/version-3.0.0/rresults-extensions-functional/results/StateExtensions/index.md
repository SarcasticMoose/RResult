---
title: "StateExtensions class"
sidebar_label: "StateExtensions"
---

# StateExtensions class

State-passing overloads: pass data through a `state` argument to avoid closure allocations.

```csharp
public static class StateExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AndThen&lt;T,TError,TState,TNew&gt;](./AndThen.md)(…) | Chains an operation that can fail. Rust: `Result::and_then`. |
| static [Inspect&lt;T,TError,TState&gt;](./Inspect.md)(…) | Runs *action* on the value. Rust: `Result::inspect`. |
| static [InspectError&lt;T,TError,TState&gt;](./InspectError.md)(…) | Runs *action* on the error. Rust: `Result::inspect_err`. |
| static [IsErrorAnd&lt;T,TError,TState&gt;](./IsErrorAnd.md)(…) | Error and it matches. Rust: `Result::is_err_and`. |
| static [IsOkAnd&lt;T,TError,TState&gt;](./IsOkAnd.md)(…) | Success and the value matches. Rust: `Result::is_ok_and`. |
| static [Map&lt;T,TError,TState,TNew&gt;](./Map.md)(…) | Maps the value. Rust: `Result::map`. |
| static [MapError&lt;T,TError,TState,TNewError&gt;](./MapError.md)(…) | Maps the error. Rust: `Result::map_err`. |
| static [MapOrElse&lt;T,TError,TState,TNew&gt;](./MapOrElse.md)(…) | Maps the value, or computes a default from the error. Rust: `Result::map_or_else`. |
| static [Match&lt;T,TError,TState,TResult&gt;](./Match.md)(…) | Maps both cases. Rust: `Result::map_or_else` with two closures. |
| static [OrElse&lt;T,TError,TState,TNewError&gt;](./OrElse.md)(…) | Recovers from an error. Rust: `Result::or_else`. |
| static [UnwrapOrElse&lt;T,TError,TState&gt;](./UnwrapOrElse.md)(…) | The value, or one computed from the error. Rust: `Result::unwrap_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
