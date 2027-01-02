---
title: "TaskOptionExtensions.InspectAsync<T> method"
sidebar_label: "InspectAsync<T>"
---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (1 of 6)

Awaits the option, then `Inspect`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, Action<T> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (2 of 6)

Awaits the option, then `InspectAsync`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, Func<T, Task> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (3 of 6)

Awaits the option, then `InspectAsync`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, 
    Func<T, ValueTask> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (4 of 6)

Awaits the option, then `Inspect`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, Action<T> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (5 of 6)

Awaits the option, then `InspectAsync`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, 
    Func<T, Task> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.InspectAsync&lt;T&gt; method (6 of 6)

Awaits the option, then `InspectAsync`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask> action)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
