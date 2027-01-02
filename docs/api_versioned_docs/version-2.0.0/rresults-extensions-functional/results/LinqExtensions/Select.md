---
title: "LinqExtensions.Select<T, TError, TNew> method"
sidebar_label: "Select<T, TError, TNew>"
---

# LinqExtensions.Select&lt;T,TError,TNew&gt; method

Maps the value. Rust: `Result::map`. Used by `select`.

```csharp
public static Result<TNew, TError> Select<T, TError, TNew>(this Result<T, TError> result, 
    Func<T, TNew> selector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [LinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
