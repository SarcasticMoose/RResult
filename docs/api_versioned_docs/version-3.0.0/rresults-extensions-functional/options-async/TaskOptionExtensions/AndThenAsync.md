---
title: "TaskOptionExtensions.AndThenAsync<T, TNew> method"
sidebar_label: "AndThenAsync<T, TNew>"
---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (1 of 6)

Awaits the option, then `AndThen`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, Option<TNew>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (2 of 6)

Awaits the option, then `AndThenAsync`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, Task<Option<TNew>>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (3 of 6)

Awaits the option, then `AndThenAsync`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, ValueTask<Option<TNew>>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (4 of 6)

Awaits the option, then `AndThen`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, Option<TNew>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (5 of 6)

Awaits the option, then `AndThenAsync`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, Task<Option<TNew>>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.AndThenAsync&lt;T,TNew&gt; method (6 of 6)

Awaits the option, then `AndThenAsync`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask<Option<TNew>>> next)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
