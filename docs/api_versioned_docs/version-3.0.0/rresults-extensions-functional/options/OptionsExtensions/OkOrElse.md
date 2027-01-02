---
title: "OptionsExtensions.OkOrElse<T, TError> method"
sidebar_label: "OkOrElse<T, TError>"
---

# OptionsExtensions.OkOrElse&lt;T,TError&gt; method

`Some(v)` to `Ok(v)`, `None` to `Err(error())`. Rust: `Option::ok_or_else`.

```csharp
public static Result<T, TError> OkOrElse<T, TError>(this Option<T> opt, Func<TError> error)
```

## See Also

* class [OptionsExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
