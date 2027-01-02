---
title: "HttpResultExtensions.ToHttpResult<T> method"
sidebar_label: "ToHttpResult<T>"
---

# HttpResultExtensions.ToHttpResult&lt;T&gt; method (1 of 3)

`200 OK` with the value when `Some`, otherwise `404 Not Found`.

```csharp
public static Results<Ok<T>, NotFound> ToHttpResult<T>(this Option<T> option)
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResult&lt;T,TError&gt; method (2 of 3)

`200 OK` with the value, or the error as problem details.

```csharp
public static Results<Ok<T>, ProblemHttpResult> ToHttpResult<T, TError>(
    this Result<T, TError> result, int? errorStatusCode = null)
    where TError : IError
```

| parameter | description |
| --- | --- |
| result | The result to convert. |
| errorStatusCode | Status code for an error. Otherwise [`StatusCode`](../IHttpError/StatusCode.md), or `400`. |

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToHttpResult&lt;T,TError,TOk,TErr&gt; method (3 of 3)

Maps each case to an HTTP result of your choice. Works with any error type, not only IError.

```csharp
public static Results<TOk, TErr> ToHttpResult<T, TError, TOk, TErr>(this Result<T, TError> result, 
    Func<T, TOk> ok, Func<TError, TErr> error)
    where TOk : IResult
    where TErr : IResult
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
