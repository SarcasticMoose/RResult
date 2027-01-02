---
title: "TaskResultExtensions.InspectErrorAsync<T, TError> method"
sidebar_label: "InspectErrorAsync<T, TError>"
---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `InspectErrorAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this Task<Result<T, TError>> task, Action<TError> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `InspectErrorAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this Task<Result<T, TError>> task, Func<TError, Task> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `InspectErrorAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this Task<Result<T, TError>> task, Func<TError, ValueTask> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (4 of 6)

Awaits the result, then `InspectError`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Action<TError> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (5 of 6)

Awaits the result, then `InspectErrorAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Func<TError, Task> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectErrorAsync&lt;T,TError&gt; method (6 of 6)

Awaits the result, then `InspectErrorAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Func<TError, ValueTask> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
