---
title: "RResults.Extensions.AspNetCore assembly"
sidebar_label: "RResults.Extensions.AspNetCore"
---

# RResults.Extensions.AspNetCore assembly

## RResults.Extensions.AspNetCore namespace

| public type | description |
| --- | --- |
| static class [HttpResultExtensions](./HttpResultExtensions/index.md) | Turns results and options into typed ASP.NET Core HTTP results. The typed Results return values describe every response to OpenAPI, and work in minimal APIs and controllers alike. |
| interface [IHttpError](./IHttpError/index.md) | An error that knows which HTTP status code it maps to. |
| interface [IPointerError](./IPointerError/index.md) | An error about one part of the request, such as a field. It becomes the `pointer` of its entry in the `errors` member of the problem details, as in RFC 9457 section 3. |
| static class [ProblemDetailsExtensions](./ProblemDetailsExtensions/index.md) | Turns an IError into RFC 9457 problem details. |
