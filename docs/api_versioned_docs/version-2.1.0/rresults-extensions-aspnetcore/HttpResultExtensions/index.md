---
title: "HttpResultExtensions class"
sidebar_label: "HttpResultExtensions"
---

# HttpResultExtensions class

Turns results and options into typed ASP.NET Core HTTP results. The typed Results return values describe every response to OpenAPI, and work in minimal APIs and controllers alike.

```csharp
public static class HttpResultExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [ToCreatedHttpResult&lt;T,TError&gt;](./ToCreatedHttpResult.md)(…) | `201 Created` with the value and a `Location` header, or the error as problem details. |
| static [ToCreatedHttpResultAsync&lt;T,TError&gt;](./ToCreatedHttpResultAsync.md)(…) |  (2 methods) |
| static [ToHttpResult&lt;T&gt;](./ToHttpResult.md)(…) | `200 OK` with the value when `Some`, otherwise `404 Not Found`. |
| static [ToHttpResult&lt;T,TError&gt;](./ToHttpResult.md)(…) | `200 OK` with the value, or the error as problem details. |
| static [ToHttpResult&lt;T,TError,TOk,TErr&gt;](./ToHttpResult.md)(…) | Maps each case to an HTTP result of your choice. Works with any error type, not only IError. |
| static [ToHttpResultAsync&lt;T&gt;](./ToHttpResultAsync.md)(…) |  (2 methods) |
| static [ToHttpResultAsync&lt;T,TError&gt;](./ToHttpResultAsync.md)(…) |  (2 methods) |
| static [ToHttpResultAsync&lt;T,TError,TOk,TErr&gt;](./ToHttpResultAsync.md)(…) |  (2 methods) |
| static [ToNoContentHttpResult&lt;T,TError&gt;](./ToNoContentHttpResult.md)(…) | `204 No Content`, dropping the value, or the error as problem details. |
| static [ToNoContentHttpResultAsync&lt;T,TError&gt;](./ToNoContentHttpResultAsync.md)(…) |  (2 methods) |

## Remarks

Every method throws InvalidOperationException on `default(Result<T, TError>)`.

## See Also

* namespace [RResults.Extensions.AspNetCore](../index.md)
