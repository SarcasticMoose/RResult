---
title: "ResultAsyncExtensions.UnwrapOrElseAsync<T, TError> method"
sidebar_label: "UnwrapOrElseAsync<T, TError>"
---

# ResultAsyncExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (1 of 2)

Async `UnwrapOrElse` with a Task callback.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Result<T, TError> result, 
    Func<TError, Task<T>> defaultValue)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (2 of 2)

Async `UnwrapOrElse`: returns the value, or computes one from the error.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Result<T, TError> result, 
    Func<TError, ValueTask<T>> defaultValue)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
