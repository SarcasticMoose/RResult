---
title: "OptionAsyncExtensions.MatchAsync<T, TResult> method"
sidebar_label: "MatchAsync<T, TResult>"
---

# OptionAsyncExtensions.MatchAsync&lt;T,TResult&gt; method (1 of 2)

Async `Match` with Task callbacks.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this Option<T> option, 
    Func<T, Task<TResult>> some, Func<Task<TResult>> none)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.MatchAsync&lt;T,TResult&gt; method (2 of 2)

Async `Match`: returns the callback's result for the current case.

```csharp
public static ValueTask<TResult> MatchAsync<T, TResult>(this Option<T> option, 
    Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
