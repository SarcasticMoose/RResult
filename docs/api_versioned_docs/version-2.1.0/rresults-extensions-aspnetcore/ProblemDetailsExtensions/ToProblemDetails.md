---
title: "ProblemDetailsExtensions.ToProblemDetails method"
sidebar_label: "ToProblemDetails"
---

# ProblemDetailsExtensions.ToProblemDetails method

The error as RFC 9457 problem details. Message becomes `detail`, and arguments, when present, become the `arguments` extension.

```csharp
public static ProblemDetails ToProblemDetails(this IError error, int? statusCode = null)
```

| parameter | description |
| --- | --- |
| error | The error to convert. |
| statusCode | Overrides the status code. Otherwise [`StatusCode`](../IHttpError/StatusCode.md), or [`DefaultErrorStatusCode`](./DefaultErrorStatusCode.md). |

## Remarks

`type` and `title` are ASP.NET Core's defaults for the status code, the same ones a response gets when it is written, e.g. `https://tools.ietf.org/html/rfc9110#section-15.5.5` and `Not Found`. A status code ASP.NET Core has no `type` for gets none, which RFC 9457 reads as `about:blank`, and the reason phrase as `title`. Per-request additions, such as `traceId` from `AddProblemDetails`, are made only when the response is written.

Nested errors become the `errors` member, shaped as in RFC 9457 section 3: a flat array of `{ "detail", "pointer" }` objects, depth first, a parent before its children. `pointer` comes from [`IPointerError`](../IPointerError/index.md), or from the nearest parent that has one; an entry with arguments also has an `arguments` member. An error that has neither a message nor a pointer gets no entry, but its children do. An [`IPointerError`](../IPointerError/index.md) without nested errors becomes the only entry of `errors`.

## See Also

* class [ProblemDetailsExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
