---
title: "AsyncLinqExtensions.Select<T, TError, TNew> method"
sidebar_label: "Select<T, TError, TNew>"
---

# AsyncLinqExtensions.Select&lt;T,TError,TNew&gt; method (1 of 2)

Task source, sync projection.

```csharp
public static ValueTask<Result<TNew, TError>> Select<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, TNew> selector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.Select&lt;T,TError,TNew&gt; method (2 of 2)

Async source, sync projection.

```csharp
public static ValueTask<Result<TNew, TError>> Select<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, TNew> selector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
