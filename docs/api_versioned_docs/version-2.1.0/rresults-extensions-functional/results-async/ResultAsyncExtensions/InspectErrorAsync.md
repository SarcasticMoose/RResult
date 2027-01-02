---
title: "ResultAsyncExtensions.InspectErrorAsync<T, TError> method"
sidebar_label: "InspectErrorAsync<T, TError>"
---

# ResultAsyncExtensions.InspectErrorAsync&lt;T,TError&gt; method (1 of 2)

Async `InspectError` with a Task callback.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this Result<T, TError> result, Func<TError, Task> action)
```

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.InspectErrorAsync&lt;T,TError&gt; method (2 of 2)

Async `InspectError`: runs *action* on the error.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this Result<T, TError> result, Func<TError, ValueTask> action)
```

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
