---
title: "InspectExtensions.IsOkAnd<T, TError> method"
sidebar_label: "IsOkAnd<T, TError>"
---

# InspectExtensions.IsOkAnd&lt;T,TError&gt; method

Success and the value matches. Rust: `Result::is_ok_and`.

```csharp
public static bool IsOkAnd<T, TError>(this Result<T, TError> result, Func<T, bool> predicate)
```

## See Also

* class [InspectExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
