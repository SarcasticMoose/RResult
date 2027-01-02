---
title: "InspectExtensions.InspectError<T, TError> method"
sidebar_label: "InspectError<T, TError>"
---

# InspectExtensions.InspectError&lt;T,TError&gt; method

Runs *action* on the error. Rust: `Result::inspect_err`.

```csharp
public static Result<T, TError> InspectError<T, TError>(this Result<T, TError> result, 
    Action<TError> action)
```

## See Also

* class [InspectExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
