---
title: "InspectExtensions.Inspect<T, TError> method"
sidebar_label: "Inspect<T, TError>"
---

# InspectExtensions.Inspect&lt;T,TError&gt; method

Runs *action* on the value. Rust: `Result::inspect`.

```csharp
public static Result<T, TError> Inspect<T, TError>(this Result<T, TError> result, Action<T> action)
```

## See Also

* class [InspectExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
