---
title: "MapExtensions.MapError<T, TOldError, TNewError> method"
sidebar_label: "MapError<T, TOldError, TNewError>"
---

# MapExtensions.MapError&lt;T,TOldError,TNewError&gt; method

Maps the error. Rust: `Result::map_err`.

```csharp
public static Result<T, TNewError> MapError<T, TOldError, TNewError>(
    this Result<T, TOldError> result, Func<TOldError, TNewError> map)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [MapExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
