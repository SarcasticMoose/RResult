---
title: "OptionAsyncExtensions.AndThenAsync<T, TNew> method"
sidebar_label: "AndThenAsync<T, TNew>"
---

# OptionAsyncExtensions.AndThenAsync&lt;T,TNew&gt; method (1 of 2)

Async `AndThen` with a Task callback.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Option<T> option, 
    Func<T, Task<Option<TNew>>> next)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.AndThenAsync&lt;T,TNew&gt; method (2 of 2)

Async `AndThen`: chains an async operation that may return `None`.

```csharp
public static ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Option<T> option, 
    Func<T, ValueTask<Option<TNew>>> next)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
