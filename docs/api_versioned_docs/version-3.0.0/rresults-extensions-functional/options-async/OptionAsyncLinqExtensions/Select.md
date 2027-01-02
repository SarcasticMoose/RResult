---
title: "OptionAsyncLinqExtensions.Select<T, TNew> method"
sidebar_label: "Select<T, TNew>"
---

# OptionAsyncLinqExtensions.Select&lt;T,TNew&gt; method (1 of 2)

Async source, sync projection.

```csharp
public static ValueTask<Option<TNew>> Select<T, TNew>(this Task<Option<T>> task, 
    Func<T, TNew> selector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.Select&lt;T,TNew&gt; method (2 of 2)

Async source, sync projection.

```csharp
public static ValueTask<Option<TNew>> Select<T, TNew>(this ValueTask<Option<T>> task, 
    Func<T, TNew> selector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
