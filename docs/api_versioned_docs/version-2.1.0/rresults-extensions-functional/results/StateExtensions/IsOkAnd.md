---
title: "StateExtensions.IsOkAnd<T, TError, TState> method"
sidebar_label: "IsOkAnd<T, TError, TState>"
---

# StateExtensions.IsOkAnd&lt;T,TError,TState&gt; method

Success and the value matches. Rust: `Result::is_ok_and`.

```csharp
public static bool IsOkAnd<T, TError, TState>(this Result<T, TError> result, TState state, 
    Func<T, TState, bool> predicate)
```

## See Also

* class [StateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
