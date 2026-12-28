using RResult.Results.Errors;

namespace RResult.Tests.ResultTests;

public class TestBaseError(string? message = null) : BaseError(message ?? "Operation Failed");

public class NewTypeError(string message) : BaseError(message);
