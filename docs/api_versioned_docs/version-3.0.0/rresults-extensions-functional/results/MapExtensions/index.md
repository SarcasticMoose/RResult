---
title: "MapExtensions class"
sidebar_label: "MapExtensions"
---

# MapExtensions class

Transforms the value or the error of a result.

```csharp
public static class MapExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Map&lt;T,TError,TNew&gt;](./Map.md)(…) | Maps the value. Rust: `Result::map`. |
| static [MapError&lt;T,TOldError,TNewError&gt;](./MapError.md)(…) | Maps the error. Rust: `Result::map_err`. |
| static [MapOr&lt;T,TError,TNew&gt;](./MapOr.md)(…) | Maps the value, or returns *defaultValue*. Rust: `Result::map_or`. |
| static [MapOrElse&lt;T,TError,TNew&gt;](./MapOrElse.md)(…) | Maps the value, or the error on failure. Rust: `Result::map_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
