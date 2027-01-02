---
title: "ResultAsyncExtensions.MatchAsync<T, TError, TResult> method"
sidebar_label: "MatchAsync<T, TError, TResult>"
---

# ResultAsyncExtensions.MatchAsync&lt;T,TError,TResult&gt; method (1 of 2)

Async `Match` with Task callbacks.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Result<T, TError> result, 
    Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.MatchAsync&lt;T,TError,TResult&gt; method (2 of 2)

Async `Match`: returns the task of the callback for the current case.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Result<T, TError> result, 
    Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
