---
title: "Result<T, TError>.Error method"
sidebar_label: "Error"
---

# Result&lt;T,TError&gt;.Error method (1 of 2)

Creates a result representing failure.

```csharp
public static Result Error(TError error)
```

## See Also

* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)

---

# Result&lt;T,TError&gt;.Error method (2 of 2)

The error as `Some`, otherwise `None`. Rust: `Result::err`.

```csharp
public Option<TError> Error()
```

## See Also

* struct [Option&lt;T&gt;](../../options/Option-1/index.md)
* struct [Result&lt;T,TError&gt;](./index.md)
* namespace [RResults.Results](../../index.md)
