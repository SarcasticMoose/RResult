---
title: "OptionAsyncLinqExtensions.SelectMany<T, TNext, TNew> method"
sidebar_label: "SelectMany<T, TNext, TNew>"
---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (1 of 8)

Sync source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this Option<T> option, 
    Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (2 of 8)

Sync source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this Option<T> option, 
    Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (3 of 8)

Task source, sync next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this Task<Option<T>> task, 
    Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (4 of 8)

Task source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this Task<Option<T>> task, 
    Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (5 of 8)

Task source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this Task<Option<T>> task, 
    Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (6 of 8)

Async source, sync next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this ValueTask<Option<T>> task, 
    Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (7 of 8)

Async source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this ValueTask<Option<T>> task, 
    Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)

---

# OptionAsyncLinqExtensions.SelectMany&lt;T,TNext,TNew&gt; method (8 of 8)

Async source, async next step.

```csharp
public static ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(this ValueTask<Option<T>> task, 
    Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
```

## See Also

* class [OptionAsyncLinqExtensions](./index.md)
* namespace [RResults.Extensions.Functional.Options.Async](../../index.md)
