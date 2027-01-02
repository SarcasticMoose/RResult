---
title: "OptionChainExtensions class"
sidebar_label: "OptionChainExtensions"
---

# OptionChainExtensions class

Combinators that chain, filter or replace options. Rust: `and_then`, `and`, `or`, `or_else`, `xor`, `filter`, `flatten`.

```csharp
public static class OptionChainExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [And&lt;T,TOther&gt;](./And.md)(…) | *other* if `Some`, else `None`. Rust: `Option::and`. |
| static [AndThen&lt;T,TNew&gt;](./AndThen.md)(…) | Chains an operation that returns an option. Rust: `Option::and_then`. |
| static [Filter&lt;T&gt;](./Filter.md)(…) | Keeps the value only when *predicate* holds. Rust: `Option::filter`. |
| static [Flatten&lt;T&gt;](./Flatten.md)(…) | Removes one level of nesting. Rust: `Option::flatten`. |
| static [Or&lt;T&gt;](./Or.md)(…) | The option if `Some`, else *other*. Rust: `Option::or`. |
| static [OrElse&lt;T&gt;](./OrElse.md)(…) | The option if `Some`, else the result of *alternative*. Rust: `Option::or_else`. |
| static [Xor&lt;T&gt;](./Xor.md)(…) | `Some` only when exactly one of the two is `Some`. Rust: `Option::xor`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
