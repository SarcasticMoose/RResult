---
title: "MapExtensions.MapOrElse<T, TError, TNew> method"
sidebar_label: "MapOrElse<T, TError, TNew>"
---

# MapExtensions.MapOrElse&lt;T,TError,TNew&gt; method

Maps the value, or the error on failure. Rust: `Result::map_or_else`.

```csharp
public static TNew MapOrElse<T, TError, TNew>(this Result<T, TError> result, 
    Func<TError, TNew> defaultValue, Func<T, TNew> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [MapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
