---
title: "TaskResultExtensions.OrElseAsync<T, TError, TNewError> method"
sidebar_label: "OrElseAsync<T, TError, TNewError>"
---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (1 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (2 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (3 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this Task<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (4 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (5 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# TaskResultExtensions.OrElseAsync&lt;T,TError,TNewError&gt; method (6 of 6)

```csharp
public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(
    this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
