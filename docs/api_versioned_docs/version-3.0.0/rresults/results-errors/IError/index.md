---
title: "IError interface"
sidebar_label: "IError"
---

# IError interface

An error with a message, named arguments and nested errors.

```csharp
public interface IError
```

## Members

| name | description |
| --- | --- |
| [Arguments](./Arguments.md) { get; } | Named values that describe the error; empty when there are none. |
| [Errors](./Errors.md) { get; } | The errors that caused this one; empty when there are none. |
| [Message](./Message.md) { get; } | What went wrong. |

## See Also

* namespace [RResults.Results.Errors](../../index.md)
