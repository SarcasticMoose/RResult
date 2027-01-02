---
title: "TaskResultExtensions.UnwrapOrAsync<T, TError> method"
sidebar_label: "UnwrapOrAsync<T, TError>"
---

# TaskResultExtensions.UnwrapOrAsync&lt;T,TError&gt; method (1 of 2)

Wraps the task in a `ValueTask`, then `UnwrapOrAsync`.

```csharp
public static ValueTask<T> UnwrapOrAsync<T, TError>(this Task<Result<T, TError>> task, 
    T defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrAsync&lt;T,TError&gt; method (2 of 2)

Awaits the result, then `UnwrapOr`.

```csharp
public static ValueTask<T> UnwrapOrAsync<T, TError>(this ValueTask<Result<T, TError>> task, 
    T defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
