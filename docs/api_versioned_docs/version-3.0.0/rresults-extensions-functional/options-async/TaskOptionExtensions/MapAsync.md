---
title: "TaskOptionExtensions.MapAsync<T, TNew> method"
sidebar_label: "MapAsync<T, TNew>"
---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (1 of 6)

Awaits the option, then `MapAsync`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, Task<TNew>> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (2 of 6)

Awaits the option, then `Map`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, TNew> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (3 of 6)

Awaits the option, then `MapAsync`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, 
    Func<T, ValueTask<TNew>> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (4 of 6)

Awaits the option, then `MapAsync`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, Task<TNew>> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (5 of 6)

Awaits the option, then `Map`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, TNew> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.MapAsync&lt;T,TNew&gt; method (6 of 6)

Awaits the option, then `MapAsync`.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask<TNew>> map)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
