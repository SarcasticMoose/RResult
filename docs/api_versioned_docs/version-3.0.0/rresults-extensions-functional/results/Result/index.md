---
title: "Result class"
sidebar_label: "Result"
---

# Result class

Helpers for creating results from code that throws exceptions.

```csharp
public static class Result
```

## Public Members

| name | description |
| --- | --- |
| static [Try&lt;T,TError&gt;](./Try.md)(…) | Runs *func* and turns an exception into an error. |
| static [TryAsync&lt;T,TError&gt;](./TryAsync.md)(…) | Awaits *func* and turns an exception into an error; cancellation is rethrown. (2 methods) |

## See Also

* namespace [RResults.Extensions.Functional.Results](../../index.md)
