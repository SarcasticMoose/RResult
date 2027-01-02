---
title: "OptionStateExtensions.Match<T, TState, TResult> method"
sidebar_label: "Match<T, TState, TResult>"
---

# OptionStateExtensions.Match&lt;T,TState,TResult&gt; method

Maps both cases, passing *state* to each. Rust: `Option::map_or_else`.

```csharp
public static TResult Match<T, TState, TResult>(this Option<T> opt, TState state, 
    Func<T, TState, TResult> some, Func<TState, TResult> none)
```

## See Also

* class [OptionStateExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
