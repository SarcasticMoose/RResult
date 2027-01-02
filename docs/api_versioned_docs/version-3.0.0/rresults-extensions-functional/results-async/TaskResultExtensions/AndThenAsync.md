---
title: "TaskResultExtensions.AndThenAsync<T, TError, TNew> method"
sidebar_label: "AndThenAsync<T, TError, TNew>"
---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `AndThenAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `AndThenAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `AndThenAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this Task<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (4 of 6)

Awaits the result, then `AndThen`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (5 of 6)

Awaits the result, then `AndThenAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.AndThenAsync&lt;T,TError,TNew&gt; method (6 of 6)

Awaits the result, then `AndThenAsync`.

```csharp
public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
