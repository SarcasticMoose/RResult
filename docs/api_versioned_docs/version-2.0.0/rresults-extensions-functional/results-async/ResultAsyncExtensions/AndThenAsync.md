---
title: "ResultAsyncExtensions.AndThenAsync<T, TError, TNew> method"
sidebar_label: "AndThenAsync<T, TError, TNew>"
---

# ResultAsyncExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (1 of 2)

Async `AndThen` with a Task callback.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this Result<T, TError> result, Func<T, Task<Result<TNew, TError>>> next)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (2 of 2)

Async `AndThen`: chains an async operation that can fail.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this Result<T, TError> result, Func<T, ValueTask<Result<TNew, TError>>> next)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
