---
title: "OptionAsyncExtensions.InspectAsync<T> method"
sidebar_label: "InspectAsync<T>"
---

# OptionAsyncExtensions.InspectAsync&lt;T&gt; method (1 of 2)

Async `Inspect` with a Task callback.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this Option<T> option, Func<T, Task> action)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.InspectAsync&lt;T&gt; method (2 of 2)

Async `Inspect`: runs *action* on the value of a `Some`.

```csharp
public static ValueTask<Option<T>> InspectAsync<T>(this Option<T> option, Func<T, ValueTask> action)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
