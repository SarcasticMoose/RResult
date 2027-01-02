---
title: "TaskResultExtensions.UnwrapOrElseAsync<T, TError> method"
sidebar_label: "UnwrapOrElseAsync<T, TError>"
---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (1 of 6)

Wraps the task in a `ValueTask`, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, 
    Func<TError, T> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (2 of 6)

Wraps the task in a `ValueTask`, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, 
    Func<TError, Task<T>> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (3 of 6)

Wraps the task in a `ValueTask`, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, 
    Func<TError, ValueTask<T>> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (4 of 6)

Awaits the result, then `UnwrapOrElse`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, 
    Func<TError, T> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (5 of 6)

Awaits the result, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, 
    Func<TError, Task<T>> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# TaskResultExtensions.UnwrapOrElseAsync&lt;T,TError&gt; method (6 of 6)

Awaits the result, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, 
    Func<TError, ValueTask<T>> defaultValue)
```

## See Also

* class [TaskResultExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
