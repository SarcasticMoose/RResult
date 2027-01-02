---
title: "TaskOptionExtensions.UnwrapOrAsync<T> method"
sidebar_label: "UnwrapOrAsync<T>"
---

# TaskOptionExtensions.UnwrapOrAsync&lt;T&gt; method (1 of 2)

Awaits the option, then `UnwrapOr`.

```csharp
public static ValueTask<T> UnwrapOrAsync<T>(this Task<Option<T>> task, T defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# TaskOptionExtensions.UnwrapOrAsync&lt;T&gt; method (2 of 2)

Awaits the option, then `UnwrapOr`.

```csharp
public static ValueTask<T> UnwrapOrAsync<T>(this ValueTask<Option<T>> task, T defaultValue)
```

## See Also

* class [TaskOptionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
