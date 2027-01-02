---
title: "AsyncLinqExtensions.SelectMany<T, TError, TNext, TNew> method"
sidebar_label: "SelectMany<T, TError, TNext, TNew>"
---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (1 of 8)

Sync source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this Result<T, TError> result, Func<T, Task<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (2 of 8)

Sync source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this Result<T, TError> result, Func<T, ValueTask<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (3 of 8)

Task source, sync next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this Task<Result<T, TError>> task, Func<T, Result<TNext, TError>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (4 of 8)

Task source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this Task<Result<T, TError>> task, Func<T, Task<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (5 of 8)

Task source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this Task<Result<T, TError>> task, Func<T, ValueTask<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (6 of 8)

Async source, sync next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, Result<TNext, TError>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (7 of 8)

Async source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)

---

# AsyncLinqExtensions.SelectMany&lt;T,TError,TNext,TNew&gt; method (8 of 8)

Async source, async next step.

```csharp
public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
    this ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNext, TError>>> next, 
    Func<T, TNext, TNew> projector)
```

## See Also

* class [AsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results.Async](../../index.md)
