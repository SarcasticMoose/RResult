---
title: "HttpResultExtensions.ToCreatedHttpResultAsync<T, TError> method"
sidebar_label: "ToCreatedHttpResultAsync<T, TError>"
---

# HttpResultExtensions.ToCreatedHttpResultAsync&lt;T,TError&gt; method (1 of 2)

```csharp
public static ValueTask<Results<Created<T>, ProblemHttpResult>> ToCreatedHttpResultAsync<T, TError>(
    this Task<Result<T, TError>> result, Func<T, string?> location, int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)

---

# HttpResultExtensions.ToCreatedHttpResultAsync&lt;T,TError&gt; method (2 of 2)

```csharp
public static ValueTask<Results<Created<T>, ProblemHttpResult>> ToCreatedHttpResultAsync<T, TError>(
    this ValueTask<Result<T, TError>> result, Func<T, string?> location, 
    int? errorStatusCode = null)
    where TError : IError
```

## See Also

* class [HttpResultExtensions](./index.md)
* namespace [RResults.Extensions.AspNetCore](../index.md)
