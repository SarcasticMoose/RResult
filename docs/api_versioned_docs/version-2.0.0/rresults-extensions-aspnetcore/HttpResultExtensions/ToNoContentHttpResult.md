---
title: "HttpResultExtensions.ToNoContentHttpResult<T, TError> method"
sidebar_label: "ToNoContentHttpResult<T, TError>"
---

# HttpResultExtensions.ToNoContentHttpResult&lt;T,TError&gt; method

`204 No Content`, dropping the value, or the error as problem details.

```csharp
public static Results<NoContent, ProblemHttpResult> ToNoContentHttpResult<T, TError>(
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
