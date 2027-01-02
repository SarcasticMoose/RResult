---
title: "MapExtensions.Map<T, TError, TNew> method"
sidebar_label: "Map<T, TError, TNew>"
---

# MapExtensions.Map&lt;T,TError,TNew&gt; method

Maps the value. Rust: `Result::map`.

```csharp
public static Result<TNew, TError> Map<T, TError, TNew>(this Result<T, TError> result, 
    Func<T, TNew> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [MapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
