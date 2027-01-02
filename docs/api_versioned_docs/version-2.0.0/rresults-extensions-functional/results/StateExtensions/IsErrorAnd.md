---
title: "StateExtensions.IsErrorAnd<T, TError, TState> method"
sidebar_label: "IsErrorAnd<T, TError, TState>"
---

# StateExtensions.IsErrorAnd&lt;T,TError,TState&gt; method

Error and it matches. Rust: `Result::is_err_and`.

```csharp
public static bool IsErrorAnd<T, TError, TState>(this Result<T, TError> result, TState state, 
    Func<TError, TState, bool> predicate)
```

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
