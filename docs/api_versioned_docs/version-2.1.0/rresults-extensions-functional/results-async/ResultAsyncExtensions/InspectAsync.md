---
title: "ResultAsyncExtensions.InspectAsync<T, TError> method"
sidebar_label: "InspectAsync<T, TError>"
---

# ResultAsyncExtensions.InspectAsync&lt;T,TError&gt; method (1 of 2)

Async `Inspect` with a Task callback.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Result<T, TError> result, 
    Func<T, Task> action)
```

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# ResultAsyncExtensions.InspectAsync&lt;T,TError&gt; method (2 of 2)

Async `Inspect`: runs *action* on the value.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Result<T, TError> result, 
    Func<T, ValueTask> action)
```

## See Also

* class [ResultAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
