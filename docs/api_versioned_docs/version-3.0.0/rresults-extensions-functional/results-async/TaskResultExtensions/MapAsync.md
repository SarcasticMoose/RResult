---
title: "TaskResultExtensions.MapAsync<T, TError, TNew> method"
sidebar_label: "MapAsync<T, TError, TNew>"
---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `MapAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, Task<TNew>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `MapAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, TNew> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `MapAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (4 of 6)

Awaits the result, then `MapAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, Task<TNew>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (5 of 6)

Awaits the result, then `Map`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, TNew> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapAsync&lt;T,TError,TNew&gt; method (6 of 6)

Awaits the result, then `MapAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
