---
title: "InspectExtensions class"
sidebar_label: "InspectExtensions"
---

# InspectExtensions class

Runs an action on, or tests, the value or error without changing the result.

```csharp
public static class InspectExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Inspect&lt;T,TError&gt;](./Inspect.md)(…) | Runs *action* on the value. Rust: `Result::inspect`. |
| static [InspectError&lt;T,TError&gt;](./InspectError.md)(…) | Runs *action* on the error. Rust: `Result::inspect_err`. |
| static [IsErrorAnd&lt;T,TError&gt;](./IsErrorAnd.md)(…) | Error and it matches. Rust: `Result::is_err_and`. |
| static [IsOkAnd&lt;T,TError&gt;](./IsOkAnd.md)(…) | Success and the value matches. Rust: `Result::is_ok_and`. |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
