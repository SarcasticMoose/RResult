---
title: "RResults.Extensions.Functional assembly"
sidebar_label: "RResults.Extensions.Functional"
---

# RResults.Extensions.Functional assembly

## RResults.Extensions.Functional.Option namespace

| public type | description |
| --- | --- |
| static class [AsSliceExtensions](./option/AsSliceExtensions/index.md) |  |
| static class [OptionsExtensions](./option/OptionsExtensions/index.md) |  |
| static class [OptionStateExtensions](./option/OptionStateExtensions/index.md) |  |

## RResults.Extensions.Functional.Results namespace

| public type | description |
| --- | --- |
| static class [AsSliceExtensions](./results/AsSliceExtensions/index.md) |  |
| static class [AsyncResult](./results/AsyncResult/index.md) | Async helpers for creating results. |
| static class [ChainExtensions](./results/ChainExtensions/index.md) |  |
| static class [ConversionExtensions](./results/ConversionExtensions/index.md) |  |
| static class [EnumerableExtensions](./results/EnumerableExtensions/index.md) |  |
| static class [InspectExtensions](./results/InspectExtensions/index.md) |  |
| static class [LinqExtensions](./results/LinqExtensions/index.md) | LINQ query syntax for Result; the first error short-circuits. |
| static class [MapExtensions](./results/MapExtensions/index.md) |  |
| static class [Result](./results/Result/index.md) | Helpers for creating results from code that throws exceptions. |
| struct [ResultEnumerable&lt;T&gt;](./results/ResultEnumerable-1/index.md) | Zero or one values, returned by `AsEnumerable`. `foreach` uses the struct [`Enumerator`](./results/ResultEnumerable-1-Enumerator-1/index.md). |
| static class [StateExtensions](./results/StateExtensions/index.md) | State-passing overloads: pass data through *state* to avoid closure allocations. |
| static class [TaskResultExtensions](./results/TaskResultExtensions/index.md) | Result operations on `ValueTask<Result<T, TError>>` and `Task<Result<T, TError>>`, chainable without awaiting each step. |
| static class [UnwrapExtensions](./results/UnwrapExtensions/index.md) |  |

## RResults.Extensions.Functional.Results.Async namespace

| public type | description |
| --- | --- |
| static class [AsyncLinqExtensions](./results-async/AsyncLinqExtensions/index.md) | LINQ query syntax for async results; sources and steps may be `Task`, `ValueTask` or sync. Each step produces a `ValueTask` and uses no closures, so a query allocates only when a step is truly asynchronous. |
| static class [ResultAsyncExtensions](./results-async/ResultAsyncExtensions/index.md) | Result operations with async callbacks. |
