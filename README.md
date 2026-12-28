# RResults

Rust-style `Option<T>` and `Result<T, TError>` types for C#, built on C# unions. Pattern matching doesn't allocate, the library uses no reflection, and it is AOT compatible.

## Requirements

.NET 11 with `<LangVersion>preview</LangVersion>` (needed for union types).

## Packages

| Package | Description | Docs |
|---|---|---|
| `RResults` | `Option<T>`, `Result<T, TError>`, errors and analyzers | [README](RResult/README.md) |
| `RResults.Extensions.Functional` | Rust-style combinators (`Map`, `AndThen`, `UnwrapOr`, …), sync and async | [README](RResult.Extensions.Functional/README.md) |

```bash
dotnet add package RResults
dotnet add package RResults.Extensions.Functional
```

## License

Licensed under the [Apache License 2.0](LICENSE).
