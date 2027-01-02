---
title: "ChainExtensions class"
sidebar_label: "ChainExtensions"
---

# ChainExtensions class

Combinators that chain or recover results. Rust: `and_then`, `and`, `or`, `or_else`, `flatten`.

```csharp
public static class ChainExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [And&lt;T,TError,TNew&gt;](./And.md)(…) | *other* on success. Rust: `Result::and`. |
| static [AndThen&lt;T,TError,TNew&gt;](./AndThen.md)(…) | Chains an operation that can fail. Rust: `Result::and_then`. |
| static [Flatten&lt;T,TError&gt;](./Flatten.md)(…) | Removes one level of nesting. Rust: `Result::flatten`. |
| static [Or&lt;T,TError,TNewError&gt;](./Or.md)(…) | *other* on failure. Rust: `Result::or`. |
| static [OrElse&lt;T,TError,TNewError&gt;](./OrElse.md)(…) | Recovers from an error. Rust: `Result::or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
