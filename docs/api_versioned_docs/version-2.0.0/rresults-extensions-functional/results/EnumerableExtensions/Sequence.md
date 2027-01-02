---
title: "EnumerableExtensions.Sequence<T, TError> method"
sidebar_label: "Sequence<T, TError>"
---

# EnumerableExtensions.Sequence&lt;T,TError&gt; method (1 of 2)

All values, or the first error. Rust: `collect::<Result<Vec<T>, E>>()`.

```csharp
public static Result<T[], TError> Sequence<T, TError>(this IEnumerable<Result<T, TError>> results)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when an element is a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# EnumerableExtensions.Sequence&lt;T,TError&gt; method (2 of 2)

All values, or the first error. Rust: `collect::<Result<Vec<T>, E>>()`.

```csharp
public static Result<T[], TError> Sequence<T, TError>(this ReadOnlySpan<Result<T, TError>> results)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when an element is a `default` result. |

## See Also

* class [EnumerableExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
