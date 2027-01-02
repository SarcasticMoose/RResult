---
title: "LinqExtensions.SelectMany<T, TError, TNext, TNew> method"
sidebar_label: "SelectMany<T, TError, TNext, TNew>"
---

# LinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method

Chains a second result and projects both values. Used by `from ... from ... select`.

```csharp
public static Result<TNew, TError> SelectMany<T, TError, TNext, TNew>(
    this Result<T, TError> result, Func<T, Result<TNext, TError>> next, 
    Func<T, TNext, TNew> projector)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when either result is `default`. |

## See Also

* class [LinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
