---
title: "TaskResultExtensions.InspectAsync<T, TError> method"
sidebar_label: "InspectAsync<T, TError>"
---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `InspectAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this Task<Result<T, TError>> task, Action<T> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `InspectAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this Task<Result<T, TError>> task, Func<T, Task> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `InspectAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this Task<Result<T, TError>> task, Func<T, ValueTask> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (4 of 6)

Awaits the result, then `Inspect`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Action<T> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (5 of 6)

Awaits the result, then `InspectAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Func<T, Task> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.InspectAsync&lt;T,TError&gt; method (6 of 6)

Awaits the result, then `InspectAsync`.

```csharp
public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(
    this ValueTask<Result<T, TError>> task, Func<T, ValueTask> action)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
