---
title: "MapExtensions.MapOr<T, TError, TNew> method"
sidebar_label: "MapOr<T, TError, TNew>"
---

# MapExtensions.MapOr&lt;T,TError,TNew&gt; method

Maps the value, or returns *defaultValue*. Rust: `Result::map_or`.

```csharp
public static TNew MapOr<T, TError, TNew>(this Result<T, TError> result, TNew defaultValue, 
    Func<T, TNew> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [MapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
