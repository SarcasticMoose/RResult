---
title: "OptionsExtensions.Expect<T> method"
sidebar_label: "Expect<T>"
---

# OptionsExtensions.Expect&lt;T&gt; method

Returns the contained value if the Option is `Some`.

```csharp
public static T Expect<T>(this Option<T> opt, string message)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown if the option is `None`. |

## See Also

* class [OptionsExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
