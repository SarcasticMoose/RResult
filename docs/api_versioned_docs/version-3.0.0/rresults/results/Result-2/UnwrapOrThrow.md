---
title: "Result<T, TError>.UnwrapOrThrow method"
sidebar_label: "UnwrapOrThrow"
---

# Result&lt;T,TError&gt;.UnwrapOrThrow method

Returns the value, or throws on an error. Rust: `Result::unwrap`.

```csharp
public T UnwrapOrThrow()
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is an error or `default`. |

## See Also

* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)
