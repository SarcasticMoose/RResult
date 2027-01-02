---
title: "Result<T, TError>.Match<TResult> method"
sidebar_label: "Match<TResult>"
---

# Result&lt;T,TError&gt;.Match&lt;TResult&gt; method

Returns *ok* applied to the value, or *error* applied to the error.

```csharp
public TResult Match<TResult>(Func<T, TResult> ok, Func<TError, TResult> error)
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the result is `default`. |

## See Also

* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)
