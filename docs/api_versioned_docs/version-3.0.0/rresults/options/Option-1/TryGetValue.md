---
title: "Option<T>.TryGetValue method"
sidebar_label: "TryGetValue"
---

# Option&lt;T&gt;.TryGetValue method (1 of 2)

Gets the `None` case.

```csharp
public bool TryGetValue(out None value)
```

## Return Value

`true` when the option is `None`.

## See Also

* struct [None](../None/index.md)
* struct [Option&lt;T&gt;](./index.md)
* namespace [RResults.Options](../../index.md)

---

# Option&lt;T&gt;.TryGetValue method (2 of 2)

Gets the `Some` case.

```csharp
public bool TryGetValue(out Some<T> value)
```

## Return Value

`true` when the option is `Some`.

## See Also

* struct [Some&lt;T&gt;](../Some-1/index.md)
* struct [Option&lt;T&gt;](./index.md)
* namespace [RResults.Options](../../index.md)
