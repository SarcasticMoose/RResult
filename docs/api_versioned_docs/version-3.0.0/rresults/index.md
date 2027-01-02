---
title: "RResults assembly"
sidebar_label: "RResults"
---

# RResults assembly

## RResults.Options namespace

| public type | description |
| --- | --- |
| struct [None](./options/None/index.md) | The `None` case of [`Option`](./options/Option-1/index.md). |
| struct [Option&lt;T&gt;](./options/Option-1/index.md) | Either [`Some`](./options/Some-1/index.md) or [`None`](./options/None/index.md). |
| struct [OptionEnumerator&lt;T&gt;](./options/OptionEnumerator-1/index.md) | Yields the value of a [`Option`](./options/Option-1/index.md) once when `Some`, and nothing when `None`. |
| struct [Some&lt;T&gt;](./options/Some-1/index.md) | The `Some` case of [`Option`](./options/Option-1/index.md). |

## RResults.Results namespace

| public type | description |
| --- | --- |
| struct [Err&lt;TError&gt;](./results/Err-1/index.md) | The failure case of [`Result`](./results/Result-2/index.md). |
| interface [IErrorFactory&lt;TSelf,TError&gt;](./results/IErrorFactory-2/index.md) | Creates a failed *TSelf* without knowing its value type. |
| interface [IResult&lt;T,TError&gt;](./results/IResult-2/index.md) | Typed view of a result, for generic code that knows the value and error types. |
| interface [IResult&lt;TSelf,T,TError&gt;](./results/IResult-3/index.md) | Typed result that generic code can also create, through static abstract factories. |
| interface [IResult](./results/IResult/index.md) | Non-generic view of a result. Casting a struct to it boxes. |
| struct [Ok&lt;T&gt;](./results/Ok-1/index.md) | The success case of [`Result`](./results/Result-2/index.md). |
| struct [Result&lt;T,TError&gt;](./results/Result-2/index.md) | Either [`Ok`](./results/Ok-1/index.md) or [`Err`](./results/Err-1/index.md). |

## RResults.Results.Errors namespace

| public type | description |
| --- | --- |
| abstract class [BaseError](./results-errors/BaseError/index.md) | Base class for errors with a message, named arguments and nested errors. |
| static class [ErrorExtensions](./results-errors/ErrorExtensions/index.md) | Formatting helpers for [`IError`](./results-errors/IError/index.md). |
| interface [IError](./results-errors/IError/index.md) | An error with a message, named arguments and nested errors. |
