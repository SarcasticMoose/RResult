using RResults.Results.Errors;

namespace RResults.Tests.ResultTests;

public class TestBaseError(string? message = null) : BaseError(message ?? "Operation Failed");

public class NewTypeError(string message) : BaseError(message);
