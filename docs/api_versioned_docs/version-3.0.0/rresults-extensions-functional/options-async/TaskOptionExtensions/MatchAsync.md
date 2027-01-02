---
title: "TaskOptionExtensions.MatchAsync<T, TResult> method"
sidebar_label: "MatchAsync<T, TResult>"
---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (1 of 6)

Awaits the option, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, 
    Func<T, Task<TResult>> some, Func<Task<TResult>> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (2 of 6)

Awaits the option, then `Match`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, 
    Func<T, TResult> some, Func<TResult> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (3 of 6)

Awaits the option, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, 
    Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (4 of 6)

Awaits the option, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, 
    Func<T, Task<TResult>> some, Func<Task<TResult>> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (5 of 6)

Awaits the option, then `Match`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, 
    Func<T, TResult> some, Func<TResult> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MatchAsync&lt;T,TResult&gt; method (6 of 6)

Awaits the option, then `MatchAsync`.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
