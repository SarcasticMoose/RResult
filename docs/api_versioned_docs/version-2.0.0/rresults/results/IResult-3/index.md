---
title: "IResult<TSelf, T, TError> interface"
sidebar_label: "IResult<TSelf, T, TError>"
---

# IResult&lt;TSelf,T,TError&gt; interface

Typed result that generic code can also create, through static abstract factories.

```csharp
public interface IResult<TSelf, T, TError> : IErrorFactory<TSelf, TError>, IResult<T, TError>
    where TSelf : IResult
```

## Members

| name | description |
| --- | --- |
| static [Ok](./Ok.md)(…) | Creates a result representing success. |

## See Also

* interface [IErrorFactory&lt;TSelf,TError&gt;](../IErrorFactory-2/index.md)
* interface [IResult&lt;T,TError&gt;](../IResult-2/index.md)
* namespace [RResults.Results](../../index.md)
