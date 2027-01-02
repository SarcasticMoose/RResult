---
title: "HttpResultExtensions.ToNoContentHttpResultAsync<T, TError> method"
sidebar_label: "ToNoContentHttpResultAsync<T, TError>"
---

# HttpResultExtensions.ToNoContentHttpResultAsync&lt;T,TError&gt; method (1 of 2)

```csharp
public static ValueTask<Results<NoContent, ProblemHttpResult>> 
    ToNoContentHttpResultAsync<T, TError>(this Task<Result<T, TError>> result, 
    int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToNoContentHttpResultAsync&lt;T,TError&gt; method (2 of 2)

```csharp
public static ValueTask<Results<NoContent, ProblemHttpResult>> 
    ToNoContentHttpResultAsync<T, TError>(this ValueTask<Result<T, TError>> result, 
    int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
