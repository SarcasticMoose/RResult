---
title: "IPointerError interface"
sidebar_label: "IPointerError"
---

# IPointerError interface

An error about one part of the request, such as a field. It becomes the `pointer` of its entry in the `errors` member of the problem details, as in RFC 9457 section 3.

```csharp
public interface IPointerError : IError
```

## Members

| name | description |
| --- | --- |
| [Pointer](./Pointer.md) { get; } | An RFC 6901 JSON Pointer to the part of the request, as a URI fragment, e.g. `#/profile/color`. |

## See Also

* namespace [RResults.Extensions.AspNetCore](../index.md)
