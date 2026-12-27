using RResult.Results.Errors;
using RResult.Results.Errors.Extensions;

namespace RResult.Tests.ResultTests.Errors;

public class BaseErrorAllocationTests
{
    private sealed class SampleError : BaseError
    {
        public SampleError(string message) : base(message) { }

        public SampleError(string message, IReadOnlyDictionary<string, object> arguments, IEnumerable<IError>? nested = null)
            : base(message, arguments, nested) { }
    }

    [Test]
    public async Task NestedErrors_KeepOrderAndDuplicates()
    {
        var a = new SampleError("a");
        var b = new SampleError("b");
        var error = new SampleError("parent", new Dictionary<string, object>(), new[] { b, a, b });

        var nested = error.Errors.ToArray();

        await Assert.That(nested.Length).IsEqualTo(3);
        await Assert.That(nested[0]).IsSameReferenceAs(b);
        await Assert.That(nested[1]).IsSameReferenceAs(a);
        await Assert.That(nested[2]).IsSameReferenceAs(b);
    }

    [Test]
    public async Task Errors_RepeatedAccess_ReturnsSameInstance()
    {
        var error = new SampleError("parent", new Dictionary<string, object>(), new[] { new SampleError("child") });

        await Assert.That(error.Errors).IsSameReferenceAs(error.Errors);
    }

    [Test]
    public async Task Arguments_RepeatedAccess_ReturnsSameInstance()
    {
        var error = new SampleError("parent", new Dictionary<string, object> { ["k"] = 1 });

        await Assert.That(error.Arguments).IsSameReferenceAs(error.Arguments);
    }

    [Test]
    public async Task Arguments_EmptyAccess_ReturnsSameInstance()
    {
        var first = new SampleError("one");
        var second = new SampleError("two");

        await Assert.That(first.Arguments).IsSameReferenceAs(second.Arguments);
        await Assert.That(first.Errors).IsSameReferenceAs(second.Errors);
    }

    [Test]
    public async Task MutatingArgumentsAfterConstruction_DoesNotChangeError()
    {
        var source = new Dictionary<string, object> { ["k"] = "before" };
        var error = new SampleError("parent", source);

        source["k"] = "after";
        source["extra"] = 2;

        await Assert.That(error.Arguments.Count).IsEqualTo(1);
        await Assert.That((string)error.Arguments["k"]).IsEqualTo("before");
    }

    [Test]
    public async Task MutatingNestedSourceAfterConstruction_DoesNotChangeError()
    {
        var list = new List<IError> { new SampleError("x") };
        var error = new SampleError("parent", new Dictionary<string, object>(), list);

        list.Add(new SampleError("y"));

        await Assert.That(error.Errors.Count).IsEqualTo(1);
    }

    [Test]
    public async Task ToReadableString_FormatsGuidAndDateTimeArguments()
    {
        var guid = Guid.Parse("12345678-1234-1234-1234-123456789abc");
        var date = new DateTime(2024, 3, 15, 10, 30, 0, DateTimeKind.Utc);
        var error = new SampleError("formatted", new Dictionary<string, object>
        {
            ["Id"] = guid,
            ["When"] = date
        });

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Id\": \"12345678-1234-1234-1234-123456789abc\"");
        await Assert.That(result).Contains("\"When\": \"2024-03-15T10:30:00Z\"");
    }

    [Test]
    public async Task ToReadableString_CalledTwice_ReturnsEqualStrings()
    {
        var error = new SampleError("parent", new Dictionary<string, object> { ["n"] = 42 },
            new[] { new SampleError("child") });

        string first = error.ToReadableString();
        string second = error.ToReadableString();

        await Assert.That(second).IsEqualTo(first);
    }

    [Test]
    public async Task ToReadableString_ReentrantArgumentToString_DoesNotCorruptOutput()
    {
        var inner = new SampleError("inner");
        var error = new SampleError("outer", new Dictionary<string, object> { ["x"] = new Reentrant(inner) });

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Message\": \"outer\"");
        await Assert.That(result).Contains("\"x\": \"{");
        await Assert.That(result).Contains("inner");
    }

    private sealed class Reentrant(IError inner)
    {
        public override string ToString() => inner.ToReadableString();
    }
}
