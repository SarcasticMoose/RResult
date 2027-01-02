---
title: "HttpResultExtensions.ToCreatedHttpResult<T, TError> method"
sidebar_label: "ToCreatedHttpResult<T, TError>"
---

# HttpResultExtensions.ToCreatedHttpResult&lt;T,TError&gt; method

`201 Created` with the value and a `Location` header, or the error as problem details.

```csharp
public static Results<Created<T>, ProblemHttpResult> ToCreatedHttpResult<T, TError>(
    this Result<T, TError> result, Func<T, string?> location, int? errorStatusCode = null)
    where TError : IError
```

| parameter | description |
| --- | --- |
| result | The result to convert. |
| location | Builds the URI of the created resource from the value. |
| errorStatusCode | Status code for an error. Otherwise [`StatusCode`](../IHttpError/StatusCode.md), or `400`. |

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
