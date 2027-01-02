---
title: "TaskResultExtensions.MapErrorAsync<T, TError, TNewError> method"
sidebar_label: "MapErrorAsync<T, TError, TNewError>"
---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `MapErrorAsync`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `MapErrorAsync`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, TNewError> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `MapErrorAsync`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (4 of 6)

Awaits the result, then `MapErrorAsync`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (5 of 6)

Awaits the result, then `MapError`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, TNewError> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.MapErrorAsync&lt;T,TError,TNewError&gt; method (6 of 6)

Awaits the result, then `MapErrorAsync`.

```csharp
public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
