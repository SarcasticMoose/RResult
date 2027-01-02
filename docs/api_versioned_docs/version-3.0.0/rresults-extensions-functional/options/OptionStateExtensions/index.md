---
title: "OptionStateExtensions class"
sidebar_label: "OptionStateExtensions"
---

# OptionStateExtensions class

`Match` with a state argument passed to both callbacks, so they need no closure.

```csharp
public static class OptionStateExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [Match&lt;T,TState,TResult&gt;](./Match.md)(…) | Maps both cases, passing *state* to each. Rust: `Option::map_or_else`. |

## See Also

* namespace [RResults.Extensions.Functional.Options](../../index.md)
