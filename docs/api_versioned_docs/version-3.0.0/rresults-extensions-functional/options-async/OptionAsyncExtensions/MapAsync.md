---
title: "OptionAsyncExtensions.MapAsync<T, TNew> method"
sidebar_label: "MapAsync<T, TNew>"
---

# OptionAsyncExtensions.MapAsync&lt;T,TNew&gt; method (1 of 2)

Async `Map` with a Task callback.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this Option<T> option, 
    Func<T, Task<TNew>> map)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.MapAsync&lt;T,TNew&gt; method (2 of 2)

Async `Map`: maps the value of a `Some`, leaving `None` untouched.

```csharp
public static ValueTask<Option<TNew>> MapAsync<T, TNew>(this Option<T> option, 
    Func<T, ValueTask<TNew>> map)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
