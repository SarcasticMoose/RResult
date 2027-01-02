---
title: "Result<T, TError>.TryGetValue method"
sidebar_label: "TryGetValue"
---

# Result&lt;T,TError&gt;.TryGetValue method (1 of 2)

Gets the `Err` case.

```csharp
public bool TryGetValue(out Err<TError> value)
```

## Return Value

`true` when the result is a failure.

## See Also

* struct [Err&lt;TError&gt;](../Err-1/index.md)
* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)

---

# Result&lt;T,TError&gt;.TryGetValue method (2 of 2)

Gets the `Ok` case.

```csharp
public bool TryGetValue(out Ok<T> value)
```

## Return Value

`true` when the result is a success.

## See Also

* struct [Ok&lt;T&gt;](../Ok-1/index.md)
* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)
