---
title: "AsSliceExtensions.AsSlice<TError> method"
sidebar_label: "AsSlice<TError>"
---

# AsSliceExtensions.AsSlice&lt;TError&gt; method (1 of 3)

The string as a span, or an empty span on error.

```csharp
public static ReadOnlySpan<char> AsSlice<TError>(this ref Result<string, TError> result)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# AsSliceExtensions.AsSlice&lt;T,TError&gt; method (2 of 3)

A span with the value, or an empty span on error.

```csharp
public static ReadOnlySpan<T> AsSlice<T, TError>(this ref Result<T, TError> result)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# AsSliceExtensions.AsSlice&lt;T,TError&gt; method (3 of 3)

The array as a span, or an empty span on error.

```csharp
public static ReadOnlySpan<T> AsSlice<T, TError>(this ref Result<T[], TError> result)
```

## See Also

* class [AsSliceExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
