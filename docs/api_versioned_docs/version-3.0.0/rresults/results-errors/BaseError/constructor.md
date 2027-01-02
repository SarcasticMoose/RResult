---
title: "BaseError constructor"
sidebar_label: "Constructor"
---

# BaseError constructor (1 of 4)

Creates an error with an empty message.

```csharp
public BaseError()
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (2 of 4)

Creates an error with *message*.

```csharp
public BaseError(string message)
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (3 of 4)

Creates an error with *message* and named *arguments*.

```csharp
public BaseError(string message, IReadOnlyDictionary<string, object> arguments)
```

## See Also

* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)

---

# BaseError constructor (4 of 4)

Creates an error. *arguments* and *nestedErrors* are copied.

```csharp
public BaseError(string message, IReadOnlyDictionary<string, object>? arguments = null, 
    IEnumerable<IError>? nestedErrors = null)
```

## See Also

* interface [IError](../IError/index.md)
* class [BaseError](./index.md)
* namespace [RResults.Results.Errors](../../index.md)
