<p align="center">
  <img src="assets/logo-wordmark.svg" alt="RResults logo" width="440" height="128">
</p>

# RResults

[![NuGet](https://img.shields.io/nuget/v/RResults?logo=nuget&label=NuGet)](https://www.nuget.org/packages/RResults)
[![Downloads](https://img.shields.io/nuget/dt/RResults?logo=nuget&label=Downloads)](https://www.nuget.org/packages/RResults)
[![License](https://img.shields.io/github/license/SarcasticMoose/RResults)](LICENSE)
[![Docs](https://img.shields.io/badge/docs-GitHub%20Pages-e0592a)](https://sarcasticmoose.github.io/RResults/)

Rust-style `Option<T>` and `Result<T, TError>` types for C#, built on C# unions. Pattern matching doesn't allocate, the library uses no reflection, and it is AOT compatible.

**[Read the documentation →](https://sarcasticmoose.github.io/RResults/docs/installation)**

## Requirements

.NET 11 (C# 15).

## Packages

| Package | Version | Description | Docs |
|---|---|---|---|
| `RResults` | [![NuGet](https://img.shields.io/nuget/v/RResults)](https://www.nuget.org/packages/RResults) | `Option<T>`, `Result<T, TError>`, errors and analyzers | [README](src/RResults/README.md) |
| `RResults.Extensions.Functional` | [![NuGet](https://img.shields.io/nuget/v/RResults.Extensions.Functional)](https://www.nuget.org/packages/RResults.Extensions.Functional) | Rust-style combinators (`Map`, `AndThen`, `UnwrapOr`, …), sync and async | [README](src/RResults.Extensions.Functional/README.md) |
| `RResults.Extensions.AspNetCore` | [![NuGet](https://img.shields.io/nuget/v/RResults.Extensions.AspNetCore)](https://www.nuget.org/packages/RResults.Extensions.AspNetCore) | Typed HTTP results and RFC 9457 problem details | [README](src/RResults.Extensions.AspNetCore/README.md) |

```bash
dotnet add package RResults
dotnet add package RResults.Extensions.Functional
dotnet add package RResults.Extensions.AspNetCore
```

## License

Licensed under the [Apache License 2.0](LICENSE).
