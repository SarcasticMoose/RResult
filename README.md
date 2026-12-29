<p align="center">
  <img src="assets/icon.png" alt="RResults logo" width="128" height="128">
</p>

# RResults

[![NuGet](https://img.shields.io/nuget/v/RResults?logo=nuget&label=NuGet)](https://www.nuget.org/packages/RResults)
[![Downloads](https://img.shields.io/nuget/dt/RResults?logo=nuget&label=Downloads)](https://www.nuget.org/packages/RResults)
[![License](https://img.shields.io/github/license/SarcasticMoose/RResults)](LICENSE)

Rust-style `Option<T>` and `Result<T, TError>` types for C#, built on C# unions. Pattern matching doesn't allocate, the library uses no reflection, and it is AOT compatible.

## Requirements

.NET 11 with `<LangVersion>preview</LangVersion>` (needed for union types).

## Packages

| Package | Version | Description | Docs |
|---|---|---|---|
| `RResults` | [![NuGet](https://img.shields.io/nuget/v/RResults)](https://www.nuget.org/packages/RResults) | `Option<T>`, `Result<T, TError>`, errors and analyzers | [README](src/RResults/README.md) |
| `RResults.Extensions.Functional` | [![NuGet](https://img.shields.io/nuget/v/RResults.Extensions.Functional)](https://www.nuget.org/packages/RResults.Extensions.Functional) | Rust-style combinators (`Map`, `AndThen`, `UnwrapOr`, …), sync and async | [README](src/RResults.Extensions.Functional/README.md) |

```bash
dotnet add package RResults
dotnet add package RResults.Extensions.Functional
```

## License

Licensed under the [Apache License 2.0](LICENSE).
