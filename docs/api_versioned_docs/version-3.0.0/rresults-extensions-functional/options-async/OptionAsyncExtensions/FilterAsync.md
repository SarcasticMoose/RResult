---
title: "OptionAsyncExtensions.FilterAsync<T> method"
sidebar_label: "FilterAsync<T>"
---

# OptionAsyncExtensions.FilterAsync&lt;T&gt; method (1 of 2)

Async `Filter` with a Task predicate.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this Option<T> option, 
    Func<T, Task<bool>> predicate)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncExtensions.FilterAsync&lt;T&gt; method (2 of 2)

Async `Filter`: keeps the value while the async predicate holds.

```csharp
public static ValueTask<Option<T>> FilterAsync<T>(this Option<T> option, 
    Func<T, ValueTask<bool>> predicate)
```

## See Also

* class [OptionAsyncExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
