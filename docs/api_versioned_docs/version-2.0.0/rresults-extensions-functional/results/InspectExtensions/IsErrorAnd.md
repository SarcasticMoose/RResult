---
title: "InspectExtensions.IsErrorAnd<T, TError> method"
sidebar_label: "IsErrorAnd<T, TError>"
---

# InspectExtensions.IsErrorAnd&lt;T,TError&gt; method

Error and it matches. Rust: `Result::is_err_and`.

```csharp
public static bool IsErrorAnd<T, TError>(this Result<T, TError> result, 
    Func<TError, bool> predicate)
```

## See Also

* class [InspectExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
