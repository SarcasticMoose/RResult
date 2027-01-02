---
title: "TaskOptionExtensions.FilterAsync<T> method"
sidebar_label: "FilterAsync<T>"
---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (1 of 6)

Awaits the option, then `Filter`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, 
    Func<T, bool> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (2 of 6)

Awaits the option, then `FilterAsync`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, 
    Func<T, Task<bool>> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (3 of 6)

Awaits the option, then `FilterAsync`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, 
    Func<T, ValueTask<bool>> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (4 of 6)

Awaits the option, then `Filter`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, 
    Func<T, bool> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (5 of 6)

Awaits the option, then `FilterAsync`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, 
    Func<T, Task<bool>> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.FilterAsync&lt;T&gt; method (6 of 6)

Awaits the option, then `FilterAsync`.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask<bool>> predicate)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
