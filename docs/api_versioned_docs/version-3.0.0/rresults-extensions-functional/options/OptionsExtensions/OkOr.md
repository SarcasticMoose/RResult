---
title: "OptionsExtensions.OkOr<T, TError> method"
sidebar_label: "OkOr<T, TError>"
---

# OptionsExtensions.OkOr&lt;T,TError&gt; method

`Some(v)` to `Ok(v)`, `None` to `Err(error)`. Rust: `Option::ok_or`.

```csharp
public static Result<T, TError> OkOr<T, TError>(this Option<T> opt, TError error)
```

## See Also

* class [OptionsExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
