---
title: "StateExtensions.Inspect<T, TError, TState> method"
sidebar_label: "Inspect<T, TError, TState>"
---

# StateExtensions.Inspect&lt;T,TError,TState&gt; method

Runs *action* on the value. Rust: `Result::inspect`.

```csharp
public static Result<T, TError> Inspect<T, TError, TState>(this Result<T, TError> result, 
    TState state, Action<T, TState> action)
```

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
