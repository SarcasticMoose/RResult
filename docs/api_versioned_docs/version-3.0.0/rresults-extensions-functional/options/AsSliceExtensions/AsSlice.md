---
title: "AsSliceExtensions.AsSlice method"
sidebar_label: "AsSlice"
---

# AsSliceExtensions.AsSlice method (1 of 3)

The string as a span, or an empty span on `None`.

```csharp
public static ReadOnlySpan<char> AsSlice(this ref Option<string> opt)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)

---

# AsSliceExtensions.AsSlice&lt;T&gt; method (2 of 3)

A span with the value, or an empty span on `None`.

```csharp
public static ReadOnlySpan<T> AsSlice<T>(this ref Option<T> opt)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)

---

# AsSliceExtensions.AsSlice&lt;T&gt; method (3 of 3)

The array as a span, or an empty span on `None`.

```csharp
public static ReadOnlySpan<T> AsSlice<T>(this ref Option<T[]> opt)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options](../../index.md)
