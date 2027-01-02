---
title: "TaskOptionExtensions.UnwrapOrElseAsync<T> method"
sidebar_label: "UnwrapOrElseAsync<T>"
---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (1 of 6)

Awaits the option, then `UnwrapOrElse`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, Func<T> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (2 of 6)

Awaits the option, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, 
    Func<Task<T>> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (3 of 6)

Awaits the option, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, 
    Func<ValueTask<T>> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (4 of 6)

Awaits the option, then `UnwrapOrElse`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<T> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (5 of 6)

Awaits the option, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<Task<T>> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrElseAsync&lt;T&gt; method (6 of 6)

Awaits the option, then `UnwrapOrElseAsync`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, 
    Func<ValueTask<T>> defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
