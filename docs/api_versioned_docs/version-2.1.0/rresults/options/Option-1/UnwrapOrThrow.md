---
title: "Option<T>.UnwrapOrThrow method"
sidebar_label: "UnwrapOrThrow"
---

# Option&lt;T&gt;.UnwrapOrThrow method

Returns the value, or throws on `None`.

```csharp
public T UnwrapOrThrow()
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the option is `None`. |

## See Also

* struct [Option&lt;T&gt;](./index.md)
* namespace [RResults.Options](../../index.md)
