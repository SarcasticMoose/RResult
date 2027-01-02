---
title: "BaseError constructor"
sidebar_label: "Constructor"
---

# BaseError constructor (1 of 4)

The default constructor.

```csharp
public BaseError()
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (2 of 4)

```csharp
public BaseError(string message)
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (3 of 4)

```csharp
public BaseError(string message, IReadOnlyDictionary<string, object> arguments)
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (4 of 4)

```csharp
public BaseError(string message, IReadOnlyDictionary<string, object>? arguments = null, 
    IEnumerable<IError>? nestedErrors = null)
```

## See Also

* interface [IError](../IError/index.md)
* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)
