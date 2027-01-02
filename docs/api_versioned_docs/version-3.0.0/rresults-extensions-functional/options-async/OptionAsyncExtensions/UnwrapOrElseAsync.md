---
title: "OptionAsyncExtensions.UnwrapOrElseAsync<T> method"
sidebar_label: "UnwrapOrElseAsync<T>"
---

# OptionAsyncExtensions.UnwrapOrElseAsync&lt;T&gt; method (1 of 2)

Async `UnwrapOrElse` with a Task callback.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this Option<T> option, Func<Task<T>> defaultValue)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.UnwrapOrElseAsync&lt;T&gt; method (2 of 2)

Async `UnwrapOrElse`: returns the value, or computes one for `None`.

```csharp
public static ValueTask<T> UnwrapOrElseAsync<T>(this Option<T> option, 
    Func<ValueTask<T>> defaultValue)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
