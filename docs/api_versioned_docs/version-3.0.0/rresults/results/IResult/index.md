---
title: "IResult interface"
sidebar_label: "IResult"
---

# IResult interface

Non-generic view of a result. Casting a struct to it boxes.

```csharp
public interface IResult
```

## Members

| name | description |
| --- | --- |
| [IsError](./IsError.md) { get; } | Indicates whether the result is a failure. |
| [IsOk](./IsOk.md) { get; } | Whether the result is a success. |

## See Also

* namespace [RResults.Results](../../index.md)
