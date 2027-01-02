---
title: "TaskOptionExtensions.OrElseAsync<T> method"
sidebar_label: "OrElseAsync<T>"
---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (1 of 6)

Awaits the option, then `OrElse`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, Func<Option<T>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (2 of 6)

Awaits the option, then `OrElseAsync`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, 
    Func<Task<Option<T>>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (3 of 6)

Awaits the option, then `OrElseAsync`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, 
    Func<ValueTask<Option<T>>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (4 of 6)

Awaits the option, then `OrElse`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<Option<T>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (5 of 6)

Awaits the option, then `OrElseAsync`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<Task<Option<T>>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.OrElseAsync&lt;T&gt; method (6 of 6)

Awaits the option, then `OrElseAsync`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<ValueTask<Option<T>>> orElse)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
