---
title: "HttpResultExtensions.ToHttpResultAsync<T> method"
sidebar_label: "ToHttpResultAsync<T>"
---

# HttpResultExtensions.ToHttpResultAsync&lt;T&gt; method (1 of 6)

```csharp
public static ValueTask<Results<Ok<T>, NotFound>> ToHttpResultAsync<T>(this Task<Option<T>> option)
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResultAsync&lt;T&gt; method (2 of 6)

```csharp
public static ValueTask<Results<Ok<T>, NotFound>> ToHttpResultAsync<T>(
    this ValueTask<Option<T>> option)
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResultAsync&lt;T,TError&gt; method (3 of 6)

```csharp
public static ValueTask<Results<Ok<T>, ProblemHttpResult>> ToHttpResultAsync<T, TError>(
    this Task<Result<T, TError>> result, int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResultAsync&lt;T,TError&gt; method (4 of 6)

```csharp
public static ValueTask<Results<Ok<T>, ProblemHttpResult>> ToHttpResultAsync<T, TError>(
    this ValueTask<Result<T, TError>> result, int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResultAsync&lt;T,TError,TOk,TErr&gt; method (5 of 6)

```csharp
public static ValueTask<Results<TOk, TErr>> ToHttpResultAsync<T, TError, TOk, TErr>(
    this Task<Result<T, TError>> result, Func<T, TOk> ok, Func<TError, TErr> error)
    where TOk : IResult
    where TErr : IResult
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResultAsync&lt;T,TError,TOk,TErr&gt; method (6 of 6)

```csharp
public static ValueTask<Results<TOk, TErr>> ToHttpResultAsync<T, TError, TOk, TErr>(
    this ValueTask<Result<T, TError>> result, Func<T, TOk> ok, Func<TError, TErr> error)
    where TOk : IResult
    where TErr : IResult
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
