---
title: "StateExtensions.InspectError<T, TError, TState> method"
sidebar_label: "InspectError<T, TError, TState>"
---

# StateExtensions.InspectError&lt;T,TError,TState&gt; method

Runs *action* on the error. Rust: `Result::inspect_err`.

```csharp
public static Result<T, TError> InspectError<T, TError, TState>(this Result<T, TError> result, 
    TState state, Action<TError, TState> action)
```

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
