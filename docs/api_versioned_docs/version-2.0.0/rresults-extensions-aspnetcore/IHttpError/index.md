---
title: "IHttpError interface"
sidebar_label: "IHttpError"
---

# IHttpError interface

An error that knows which HTTP status code it maps to.

```csharp
public interface IHttpError : IError
```

## Members

| name | description |
| --- | --- |
| [StatusCode](./StatusCode.md) { get; } | The HTTP status code of the response, e.g. 404 or 409. |

## See Also

* namespace [RResults.Extensions.AspNetCore](../index.md)
