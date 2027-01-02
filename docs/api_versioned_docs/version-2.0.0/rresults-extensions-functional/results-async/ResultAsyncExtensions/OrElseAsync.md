---
title: "ResultAsyncExtensions.OrElseAsync<T, TError, TNewError> method"
sidebar_label: "OrElseAsync<T, TError, TNewError>"
---

# ResultAsyncExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (1 of 2)

Async `OrElse` with a Task callback.

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this Result<T, TError> result, Func<TError, Task<Result<T, TNewError>>> recover)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (2 of 2)

Async `OrElse`: recovers from an error with an async operation.

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this Result<T, TError> result, Func<TError, ValueTask<Result<T, TNewError>>> recover)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
