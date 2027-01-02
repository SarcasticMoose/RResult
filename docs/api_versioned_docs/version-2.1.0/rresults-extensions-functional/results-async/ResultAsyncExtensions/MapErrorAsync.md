---
title: "ResultAsyncExtensions.MapErrorAsync<T, TError, TNewError> method"
sidebar_label: "MapErrorAsync<T, TError, TNewError>"
---

# ResultAsyncExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (1 of 2)

Async `MapError` with a Task callback.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this Result<T, TError> result, Func<TError, Task<TNewError>> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (2 of 2)

Async `MapError`: maps the error, leaving a success value untouched.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this Result<T, TError> result, Func<TError, ValueTask<TNewError>> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
