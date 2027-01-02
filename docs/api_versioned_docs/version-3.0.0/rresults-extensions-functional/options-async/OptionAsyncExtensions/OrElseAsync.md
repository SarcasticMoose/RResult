---
title: "OptionAsyncExtensions.OrElseAsync<T> method"
sidebar_label: "OrElseAsync<T>"
---

# OptionAsyncExtensions.OrElseAsync&lt;T&gt; method (1 of 2)

Async `OrElse` with a Task callback.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this Option<T> option, 
    Func<Task<Option<T>>> orElse)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.OrElseAsync&lt;T&gt; method (2 of 2)

Async `OrElse`: computes an alternative option when `None`.

```csharp
public static ValueTask<Option<T>> OrElseAsync<T>(this Option<T> option, 
    Func<ValueTask<Option<T>>> orElse)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
