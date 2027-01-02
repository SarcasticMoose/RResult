---
title: "BaseError class"
sidebar_label: "BaseError"
---

# BaseError class

Base class for errors with a message, named arguments and nested errors.

```csharp
public abstract class BaseError : IError
```

## Public Members

| name | description |
| --- | --- |
| [BaseError](./constructor.md)() | Creates an error with an empty message. |
| [BaseError](./constructor.md)(…) | Creates an error with *message*. (3 constructors) |
| [Arguments](./Arguments.md) { get; } |  |
| [Errors](./Errors.md) { get; } |  |
| [Message](./Message.md) { get; } |  |
| override [ToString](./ToString.md)() | The error as indented JSON, including nested errors. |

## See Also

* interface [IError](../IError/index.md)
* namespace [RResults.Results.Errors](../../index.md)
