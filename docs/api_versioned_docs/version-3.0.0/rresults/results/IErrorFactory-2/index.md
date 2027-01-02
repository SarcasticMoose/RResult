---
title: "IErrorFactory<TSelf, TError> interface"
sidebar_label: "IErrorFactory<TSelf, TError>"
---

# IErrorFactory&lt;TSelf,TError&gt; interface

Creates a failed *TSelf* without knowing its value type.

```csharp
public interface IErrorFactory<TSelf, in TError>
    where TSelf : IErrorFactory
```

## Members

| name | description |
| --- | --- |
| static [Error](./Error.md)(…) | Creates a result representing failure. |

## See Also

* namespace [RResults.Results](../../index.md)
