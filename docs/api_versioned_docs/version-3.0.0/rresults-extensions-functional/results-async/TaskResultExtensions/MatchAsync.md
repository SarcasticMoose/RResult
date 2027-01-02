---
title: "TaskResultExtensions.MatchAsync<T, TError, TResult> method"
sidebar_label: "MatchAsync<T, TError, TResult>"
---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, 
    Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, 
    Func<T, TResult> ok, Func<TError, TResult> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, 
    Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (4 of 6)

Awaits the result, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(
    this ValueTask<Result<T, TError>> task, Func<T, Task<TResult>> ok, 
    Func<TError, Task<TResult>> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (5 of 6)

Awaits the result, then `Match`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(
    this ValueTask<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MatchAsync&lt;T,TError,TResult&gt; method (6 of 6)

Awaits the result, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TError, TResult>(
    this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, 
    Func<TError, ValueTask<TResult>> error)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
