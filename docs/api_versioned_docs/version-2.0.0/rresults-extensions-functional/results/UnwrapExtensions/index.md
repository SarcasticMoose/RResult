---
title: "UnwrapExtensions class"
sidebar_label: "UnwrapExtensions"
---

# UnwrapExtensions class

```csharp
public static class UnwrapExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Expect&lt;T,TError&gt;](./Expect.md)(…) | The value, or throws with *message*. Rust: `Result::expect`. |
| static [ExpectError&lt;T,TError&gt;](./ExpectError.md)(…) | The error, or throws with *message*. Rust: `Result::expect_err`. |
| static [UnwrapErrorOrThrow&lt;T,TError&gt;](./UnwrapErrorOrThrow.md)(…) | The error, or throws. Rust: `Result::unwrap_err`. |
| static [UnwrapOr&lt;T,TError&gt;](./UnwrapOr.md)(…) | The value, or *defaultValue*. Rust: `Result::unwrap_or`. |
| static [UnwrapOrDefault&lt;T,TError&gt;](./UnwrapOrDefault.md)(…) | The value, or `default`. Rust: `Result::unwrap_or_default`. |
| static [UnwrapOrElse&lt;T,TError&gt;](./UnwrapOrElse.md)(…) | The value, or one computed from the error. Rust: `Result::unwrap_or_else`. |
| static [UnwrapOrThrow&lt;T,TError&gt;](./UnwrapOrThrow.md)(…) | The value, or throws. Rust: `Result::unwrap`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
