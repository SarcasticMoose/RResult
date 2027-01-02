---
title: "RResults.Extensions.Functional assembly"
sidebar_label: "RResults.Extensions.Functional"
---

# RResults.Extensions.Functional assembly

## RResults.Extensions.Functional.Options namespace

| public type | description |
| --- | --- |
| static class [AsSliceExtensions](./options/AsSliceExtensions/index.md) | Span views of an option's value. |
| static class [OptionChainExtensions](./options/OptionChainExtensions/index.md) | Combinators that chain, filter or replace options. Rust: `and_then`, `and`, `or`, `or_else`, `xor`, `filter`, `flatten`. |
| static class [OptionConversionExtensions](./options/OptionConversionExtensions/index.md) | Converts an option to an enumerable of zero or one values. |
| struct [OptionEnumerable&lt;T&gt;](./options/OptionEnumerable-1/index.md) | Zero or one values, returned by `AsEnumerable`. `foreach` uses the struct [`Enumerator`](./options/OptionEnumerable-1-Enumerator-1/index.md). |
| static class [OptionEnumerableExtensions](./options/OptionEnumerableExtensions/index.md) | Operations on sequences of options. |
| static class [OptionInspectExtensions](./options/OptionInspectExtensions/index.md) | Runs an action on the value without changing the option. |
| static class [OptionLinqExtensions](./options/OptionLinqExtensions/index.md) | LINQ query syntax for Option; `None` short-circuits every step. |
| static class [OptionMapExtensions](./options/OptionMapExtensions/index.md) | Transforms the value of an option. |
| static class [OptionNullableReferenceExtensions](./options/OptionNullableReferenceExtensions/index.md) | C# nullable reference conversions. Not in Rust. |
| static class [OptionNullableValueExtensions](./options/OptionNullableValueExtensions/index.md) | C# `Nullable<T>` conversions for value types. Not in Rust. |
| static class [OptionPredicateExtensions](./options/OptionPredicateExtensions/index.md) | Tests the value of an option. |
| static class [OptionsExtensions](./options/OptionsExtensions/index.md) | `Expect` and conversions from an option to a result. |
| static class [OptionStateExtensions](./options/OptionStateExtensions/index.md) | `Match` with a state argument passed to both callbacks, so they need no closure. |
| static class [OptionUnwrapExtensions](./options/OptionUnwrapExtensions/index.md) | Gets the value out of an option, with a fallback for `None`. |
| static class [OptionZipExtensions](./options/OptionZipExtensions/index.md) | Combines two options into one. |

## RResults.Extensions.Functional.Options.Async namespace

| public type | description |
| --- | --- |
| static class [OptionAsyncExtensions](./options-async/OptionAsyncExtensions/index.md) | Option operations with async callbacks. |
| static class [OptionAsyncLinqExtensions](./options-async/OptionAsyncLinqExtensions/index.md) | LINQ query syntax for async options; sources and steps may be `Task`, `ValueTask` or sync. |
| static class [OptionCollectionAsync](./options-async/OptionCollectionAsync/index.md) | Async collection helpers for options. |
| static class [TaskOptionExtensions](./options-async/TaskOptionExtensions/index.md) | Option operations on `ValueTask<Option<T>>` and `Task<Option<T>>`, chainable without awaiting each step. |

## RResults.Extensions.Functional.Results namespace

| public type | description |
| --- | --- |
| static class [AsSliceExtensions](./results/AsSliceExtensions/index.md) | Span views of a result's value. |
| static class [ChainExtensions](./results/ChainExtensions/index.md) | Combinators that chain or recover results. Rust: `and_then`, `and`, `or`, `or_else`, `flatten`. |
| static class [ConversionExtensions](./results/ConversionExtensions/index.md) | Converts results to enumerables and swaps `Result` and `Option` nesting. |
| static class [EnumerableExtensions](./results/EnumerableExtensions/index.md) | Operations on sequences of results. |
| static class [InspectExtensions](./results/InspectExtensions/index.md) | Runs an action on, or tests, the value or error without changing the result. |
| static class [LinqExtensions](./results/LinqExtensions/index.md) | LINQ query syntax for Result; the first error short-circuits. |
| static class [MapExtensions](./results/MapExtensions/index.md) | Transforms the value or the error of a result. |
| static class [Result](./results/Result/index.md) | Helpers for creating results from code that throws exceptions. |
| struct [ResultEnumerable&lt;T&gt;](./results/ResultEnumerable-1/index.md) | Zero or one values, returned by `AsEnumerable`. `foreach` uses the struct [`Enumerator`](./results/ResultEnumerable-1-Enumerator-1/index.md). |
| static class [StateExtensions](./results/StateExtensions/index.md) | State-passing overloads: pass data through a `state` argument to avoid closure allocations. |
| static class [UnwrapExtensions](./results/UnwrapExtensions/index.md) | Gets the value or the error out of a result. |

## RResults.Extensions.Functional.Results.Async namespace

| public type | description |
| --- | --- |
| static class [AsyncLinqExtensions](./results-async/AsyncLinqExtensions/index.md) | LINQ query syntax for async results; sources and steps may be `Task`, `ValueTask` or sync. Each step produces a `ValueTask` and uses no closures, so a query allocates only when a step is truly asynchronous. |
| static class [ResultAsyncExtensions](./results-async/ResultAsyncExtensions/index.md) | Result operations with async callbacks. |
| static class [ResultCollectionAsync](./results-async/ResultCollectionAsync/index.md) | Async collection helpers for results. |
| static class [TaskResultExtensions](./results-async/TaskResultExtensions/index.md) | Result operations on `ValueTask<Result<T, TError>>` and `Task<Result<T, TError>>`, chainable without awaiting each step. |
