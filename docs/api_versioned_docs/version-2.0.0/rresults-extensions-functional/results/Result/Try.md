---
title: "Result.Try<T, TError> method"
sidebar_label: "Try<T, TError>"
---

# Result.Try&lt;T,TError&gt; method

Runs *func* and turns an exception into an error.

```csharp
public static Result<T, TError> Try<T, TError>(Func<T> func, Func<Exception, TError> mapException)
```

## See Also

* class [Result](./index.md)
* namespace [RResults.Extensions.Functional.Results](../../index.md)
