---
title: "Result<T, TError> structure"
sidebar_label: "Result<T, TError>"
---

# Result&lt;T,TError&gt; structure

Either [`Ok`](../Ok-1/index.md) or [`Err`](../Err-1/index.md).

```csharp
public struct Result<T, TError> : IResult<Result, T, TError>, IUnion
```

## Public Members

| name | description |
| --- | --- |
| [Result](./constructor.md)(…) | Creates a result representing success. (2 constructors) |
| static [Error](./Error.md)(…) | Creates a result representing failure. |
| static [Ok](./Ok.md)(…) | Creates a result representing success. |
| [IsError](./IsError.md) { get; } | Whether the result is a failure. |
| [IsOk](./IsOk.md) { get; } | Whether the result is a success. |
| [Error](./Error.md)() | The error as `Some`, otherwise `None`. Rust: `Result::err`. |
| [Match&lt;TResult&gt;](./Match.md)(…) | Returns *ok* applied to the value, or *error* applied to the error. |
| [Ok](./Ok.md)() | The value as `Some`, otherwise `None`. Rust: `Result::ok`. |
| [TryGetValue](./TryGetValue.md)(…) | Gets the `Ok` case. (2 methods) |
| [UnwrapOrThrow](./UnwrapOrThrow.md)() | Returns the value, or throws on an error. Rust: `Result::unwrap`. |
| [implicit operator](./op_Implicit.md) |  (2 operators) |

## See Also

* interface [IResult&lt;TSelf,T,TError&gt;](../IResult-3/index.md)
* namespace [RResults.Results](../../index.md)
