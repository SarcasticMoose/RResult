# RResults.Extensions.AspNetCore

ASP.NET Core integration for [RResults](../RResults/README.md). It turns `Result<T, TError>` and `Option<T>` into typed HTTP results, and errors into [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) problem details. The return types are `Results<TResult1, TResult2>`, so OpenAPI sees every response, and they work in minimal APIs and controllers alike. The package is trim and AOT compatible.

```bash
dotnet add package RResults.Extensions.AspNetCore
```

## Minimal API

```csharp
using RResults.Extensions.AspNetCore;

app.MapGet("/users/{id}", async (int id, UserService users) =>
    await users.FindAsync(id).ToHttpResultAsync());         // 200 OK or problem details

app.MapPost("/users", async (CreateUser cmd, UserService users) =>
    await users.CreateAsync(cmd)
        .ToCreatedHttpResultAsync(u => $"/users/{u.Id}"));  // 201 Created or problem details

app.MapDelete("/users/{id}", async (int id, UserService users) =>
    await users.DeleteAsync(id).ToNoContentHttpResultAsync()); // 204 No Content or problem details
```

| Method | Ok | Err / None |
|---|---|---|
| `ToHttpResult()` | `200 OK` with the value | problem details |
| `ToCreatedHttpResult(location)` | `201 Created` with the value and a `Location` header built from it | problem details |
| `ToNoContentHttpResult()` | `204 No Content` (the value is dropped) | problem details |
| `ToHttpResult(ok, error)` | whatever `ok` returns | whatever `error` returns |
| `Option<T>.ToHttpResult()` | `200 OK` with the value | `404 Not Found` |

Every method has an `Async` version for `Task<…>` and `ValueTask<…>`. A `ValueTask` that has already completed is converted without awaiting.

The problem-details methods need `TError : IError`. `ToHttpResult(ok, error)` works with any error type and lets you pick both responses:

```csharp
Result<User, string> result = ...;

return result.ToHttpResult(
    ok: user => TypedResults.Ok(new UserDto(user)),
    error: message => TypedResults.Conflict(message));
```

All methods throw `InvalidOperationException` on `default(Result<T, TError>)`.

## Status codes

The status code of an error response is, in order:

1. the `errorStatusCode` argument, if you pass one,
2. `StatusCode` of an error that implements `IHttpError`,
3. `400 Bad Request` (`ProblemDetailsExtensions.DefaultErrorStatusCode`).

```csharp
public sealed class NotFoundError(string message) : BaseError(message), IHttpError
{
    public int StatusCode => StatusCodes.Status404NotFound;
}

result.ToHttpResult();                     // 404 for NotFoundError, 400 for other errors
result.ToHttpResult(errorStatusCode: 410); // always 410
```

## Problem details

`IError.ToProblemDetails()` builds the `ProblemDetails` the HTTP results return, so you can also use it on its own, e.g. in a controller or an exception handler.

- `status` is the resolved status code (see above).
- `type` and `title` are ASP.NET Core's defaults for that status code. A code without a default `type` gets none (read as `about:blank`) and its reason phrase as `title`.
- `detail` is `IError.Message`, or nothing when the message is empty.
- `arguments` holds the error's arguments, when it has any.
- `errors` lists nested errors, as in RFC 9457 section 3.

Per-request members such as `traceId` from `AddProblemDetails()` are added when the response is written.

### Nested errors and pointers

Nested errors become a flat `errors` array, depth first, a parent before its children. Each entry has a `detail` and, when known, a `pointer`. An error that implements `IPointerError` gives its JSON Pointer to its own entry and to the entries of its children:

```csharp
public sealed class FieldError(string message, string pointer, IEnumerable<IError>? nested = null)
    : BaseError(message, null, nested), IPointerError
{
    public string Pointer { get; } = pointer;
}

var error = new ValidationError("Validation failed", nested:
[
    new FieldError("must be a positive integer", "#/age"),
    new FieldError("", "#/profile", [new ValidationError("color is required")]),
]);
```

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Validation failed",
  "errors": [
    { "detail": "must be a positive integer", "pointer": "#/age" },
    { "pointer": "#/profile" },
    { "detail": "color is required", "pointer": "#/profile" }
  ]
}
```

An entry whose error has arguments carries them in its own `arguments` member. An error with neither a message nor a pointer gets no entry, but its children still do. An `IPointerError` without nested errors becomes the only entry of `errors`.
