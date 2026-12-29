using System.Collections.ObjectModel;
using System.Text.Json;
using RResults.Results.Errors;
using RResults.Results.Errors.Extensions;

namespace RResults.Tests.ResultTests.Errors;

public class ErrorExtensionsTests
{
    [Test]
    public async Task ToReadableString_SimpleError_HasMessageAndEmptyCollections()
    {
        var error = new SampleError("Simple error");

        using var json = JsonDocument.Parse(error.ToReadableString());

        var root = json.RootElement;
        await Assert.That(root.GetProperty("Message").GetString()).IsEqualTo("Simple error");
        await Assert.That(root.GetProperty("Arguments").EnumerateObject().Count()).IsEqualTo(0);
        await Assert.That(root.GetProperty("Errors").GetArrayLength()).IsEqualTo(0);
    }

    [Test]
    public async Task ToReadableString_ArgumentsAndNestedErrors_KeepTheirStructure()
    {
        var error = new SampleError(
            "Parent",
            new Dictionary<string, object> { ["Id"] = 7 },
            [new SampleError("Child 1"), new SampleError("Child 2", new Dictionary<string, object> { ["Field"] = "name" })]);

        using var json = JsonDocument.Parse(error.ToReadableString());

        var root = json.RootElement;
        var nested = root.GetProperty("Errors");
        await Assert.That(root.GetProperty("Message").GetString()).IsEqualTo("Parent");
        await Assert.That(root.GetProperty("Arguments").GetProperty("Id").GetInt32()).IsEqualTo(7);
        await Assert.That(nested.GetArrayLength()).IsEqualTo(2);
        await Assert.That(nested[0].GetProperty("Message").GetString()).IsEqualTo("Child 1");
        await Assert.That(nested[1].GetProperty("Arguments").GetProperty("Field").GetString()).IsEqualTo("name");
    }

    public static IEnumerable<Func<(object? Value, string Json)>> ArgumentValues()
    {
        yield return () => (null, "null");
        yield return () => ("text", "\"text\"");
        yield return () => (true, "true");
        yield return () => ((byte)1, "1");
        yield return () => ((sbyte)-1, "-1");
        yield return () => ((short)-2, "-2");
        yield return () => ((ushort)2, "2");
        yield return () => (-3, "-3");
        yield return () => (3u, "3");
        yield return () => (-4L, "-4");
        yield return () => (4UL, "4");
        yield return () => (1.5f, "1.5");
        yield return () => (2.5d, "2.5");
        yield return () => (3.25m, "3.25");
        yield return () => (Guid.Parse("12345678-1234-1234-1234-123456789abc"), "\"12345678-1234-1234-1234-123456789abc\"");
        yield return () => (new DateTime(2024, 3, 15, 10, 30, 0, DateTimeKind.Utc), "\"2024-03-15T10:30:00Z\"");
        yield return () => (new DateTimeOffset(2024, 3, 15, 10, 30, 0, TimeSpan.FromHours(2)), "\"2024-03-15T10:30:00+02:00\"");
        yield return () => (TimeSpan.FromMinutes(90), "\"01:30:00\"");
        yield return () => (DayOfWeek.Friday, "\"Friday\"");
        yield return () => (new Uri("https://example.com/a"), "\"https://example.com/a\"");
    }

    [Test]
    [MethodDataSource(nameof(ArgumentValues))]
    public async Task ToReadableString_ArgumentValue_IsWrittenAsJson(object? value, string expectedJson)
    {
        var error = new SampleError("e", new Dictionary<string, object> { ["v"] = value! });

        using var json = JsonDocument.Parse(error.ToReadableString());

        await Assert.That(json.RootElement.GetProperty("Arguments").GetProperty("v").GetRawText()).IsEqualTo(expectedJson);
    }

    [Test]
    public async Task ToReadableString_ErrorAsArgument_IsWrittenAsNestedObject()
    {
        var error = new SampleError("outer", new Dictionary<string, object> { ["cause"] = new SampleError("inner") });

        using var json = JsonDocument.Parse(error.ToReadableString());

        var cause = json.RootElement.GetProperty("Arguments").GetProperty("cause");
        await Assert.That(cause.GetProperty("Message").GetString()).IsEqualTo("inner");
    }

    [Test]
    public async Task ToReadableString_CustomIErrorImplementation_IsWrittenLikeBaseError()
    {
        var error = new CustomError(
            "custom",
            new ReadOnlyDictionary<string, object>(new Dictionary<string, object> { ["code"] = 42 }),
            new List<IError> { new SampleError("child") });

        using var json = JsonDocument.Parse(error.ToReadableString());

        var root = json.RootElement;
        await Assert.That(root.GetProperty("Arguments").GetProperty("code").GetInt32()).IsEqualTo(42);
        await Assert.That(root.GetProperty("Errors")[0].GetProperty("Message").GetString()).IsEqualTo("child");
    }

    [Test]
    public async Task ToReadableString_NullError_ReturnsEmptyString()
    {
        IError? error = null;

        await Assert.That(error.ToReadableString()).IsEqualTo(string.Empty);
    }

    private sealed class SampleError(string message, IReadOnlyDictionary<string, object>? arguments = null, IEnumerable<IError>? nested = null)
        : BaseError(message, arguments, nested);

    private sealed record CustomError(string Message, IReadOnlyDictionary<string, object> Arguments, IReadOnlyCollection<IError> Errors) : IError;
}
