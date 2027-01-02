---
title: "ConversionExtensions.Transpose<T, TError> method"
sidebar_label: "Transpose<T, TError>"
---

# ConversionExtensions.Transpose&lt;T,TError&gt; method (1 of 2)

`Option<Result<T, E>>` to `Result<Option<T>, E>`. Rust: `Option::transpose`.

```csharp
public static Result<Option<T>, TError> Transpose<T, TError>(this Option<Result<T, TError>> option)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the contained result is `default`. |

## See Also

* class [ConversionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)

---

# ConversionExtensions.Transpose&lt;T,TError&gt; method (2 of 2)

`Result<Option<T>, E>` to `Option<Result<T, E>>`. Rust: `Result::transpose`.

```csharp
public static Option<Result<T, TError>> Transpose<T, TError>(this Result<Option<T>, TError> result)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* class [ConversionExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
