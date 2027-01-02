---
title: "IResult<T, TError> interface"
sidebar_label: "IResult<T, TError>"
---

# IResult&lt;T,TError&gt; interface

Typed view of a result, for generic code that knows the value and error types.

```csharp
public interface IResult<T, TError> : IResult
```

## Members

| name | description |
| --- | --- |
| [Error](./Error.md)() | The error as `Some`, otherwise `None`. |
| [Ok](./Ok.md)() | The value as `Some`, otherwise `None`. |

## See Also

* interface [IResult](../IResult/index.md)
* namespace [RResults.Results](../../index.md)
