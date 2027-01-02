---
title: "AsyncResult.TryAsync<T, TError> method"
sidebar_label: "TryAsync<T, TError>"
---

# AsyncResult.TryAsync&lt;T,TError&gt; method (1 of 2)

Awaits *func* and turns an exception into an error; cancellation is rethrown.

```csharp
public static ValueTask<Result<T, TError>> TryAsync<T, TError>(Func<Task<T>> func, 
    Func<Exception, TError> mapException)
```

## See Also

* class [AsyncResult](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# AsyncResult.TryAsync&lt;T,TError&gt; method (2 of 2)

Awaits *func* (a ValueTask) and turns an exception into an error; cancellation is rethrown.

```csharp
public static ValueTask<Result<T, TError>> TryAsync<T, TError>(Func<ValueTask<T>> func, 
    Func<Exception, TError> mapException)
```

## See Also

* class [AsyncResult](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
