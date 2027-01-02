---
title: "ResultAsyncExtensions.MapAsync<T, TError, TNew> method"
sidebar_label: "MapAsync<T, TError, TNew>"
---

# ResultAsyncExtensions.MapAsync&lt;T,TError,TNew&gt; method (1 of 2)

Async `Map` with a Task callback.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this Result<T, TError> result, Func<T, Task<TNew>> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.MapAsync&lt;T,TError,TNew&gt; method (2 of 2)

Async `Map`: maps the success value, leaving an error untouched.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this Result<T, TError> result, Func<T, ValueTask<TNew>> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
