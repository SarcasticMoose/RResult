---
title: "API reference"
sidebar_label: "Overview"
sidebar_position: 0
slug: "/"
---

# API reference

Every public type and member of the packages, generated from their XML doc comments. For guides and examples, see the [docs](/docs/installation).

- [RResults](./rresults/index.md): Rust's Option<T> and Result<T, TError> for C#, built on C# unions. Pattern matching doesn't allocate, and the library works with Native AOT.
- [RResults.Extensions.AspNetCore](./rresults-extensions-aspnetcore/index.md): ASP.NET Core integration for RResults: turn Result<T, TError> and Option<T> into typed HTTP results, with errors as RFC 9457 ProblemDetails.
- [RResults.Extensions.Functional](./rresults-extensions-functional/index.md): Rust-style combinators (Map, AndThen, OkOr, Sequence, async pipelines and more) for RResults Option<T> and Result<T, TError>.
