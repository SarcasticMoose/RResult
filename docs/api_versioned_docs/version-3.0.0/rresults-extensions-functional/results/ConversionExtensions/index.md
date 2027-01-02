---
title: "ConversionExtensions class"
sidebar_label: "ConversionExtensions"
---

# ConversionExtensions class

Converts results to enumerables and swaps `Result` and `Option` nesting.

```csharp
public static class ConversionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AsEnumerable&lt;T,TError&gt;](./AsEnumerable.md)(…) | The value as a sequence of zero or one. Rust: `Result::iter`. |
| static [Transpose&lt;T,TError&gt;](./Transpose.md)(…) | `Result<Option<T>, E>` to `Option<Result<T, E>>`. Rust: `Result::transpose`. (2 methods) |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
