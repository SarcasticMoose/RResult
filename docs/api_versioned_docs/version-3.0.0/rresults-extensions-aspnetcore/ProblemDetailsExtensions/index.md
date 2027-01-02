---
title: "ProblemDetailsExtensions class"
sidebar_label: "ProblemDetailsExtensions"
---

# ProblemDetailsExtensions class

Turns an IError into RFC 9457 problem details.

```csharp
public static class ProblemDetailsExtensions
```

## Public Members

| name | description |
| --- | --- |
| const [DefaultErrorStatusCode](./DefaultErrorStatusCode.md) | Status code used for an error that is not an [`IHttpError`](../IHttpError/index.md). |
| static [ToProblemDetails](./ToProblemDetails.md)(…) | The error as RFC 9457 problem details. Message becomes `detail`, and arguments, when present, become the `arguments` extension. |

## See Also

* namespace [RResults.Extensions.AspNetCore](../index.md)
