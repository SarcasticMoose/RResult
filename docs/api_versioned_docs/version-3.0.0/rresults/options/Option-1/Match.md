---
title: "Option<T>.Match<TResult> method"
sidebar_label: "Match<TResult>"
---

# Option&lt;T&gt;.Match&lt;TResult&gt; method

Returns *some* applied to the value, or the result of *none*.

```csharp
public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none)
```

## See Also

* struct [Option&lt;T&gt;](./index.md)
* namespace [RResults.Options](../../index.md)
