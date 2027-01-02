using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionNullableTests
{
    [Test]
    public async Task ToOption_NullableValueType_HasValue_IsSome()
    {
        int? value = 5;
        var option = value.ToOption();

        await Assert.That(option.IsSome).IsTrue();
        await Assert.That(option.UnwrapOrThrow()).IsEqualTo(5);
    }

    [Test]
    public async Task ToOption_NullableValueType_Null_IsNone()
    {
        int? value = null;
        await Assert.That(value.ToOption().IsNone).IsTrue();
    }

    [Test]
    public async Task ToOption_ReferenceType_NonNull_IsSome()
    {
        string? value = "x";
        var option = value.ToOption();

        await Assert.That(option.IsSome).IsTrue();
        await Assert.That(option.UnwrapOrThrow()).IsEqualTo("x");
    }

    [Test]
    public async Task ToOption_ReferenceType_Null_IsNone()
    {
        string? value = null;
        await Assert.That(value.ToOption().IsNone).IsTrue();
    }

    [Test]
    public async Task ToNullable_Some_ReturnsValue_None_ReturnsNull()
    {
        int? someValue = Option<int>.Some(5).ToNullable();
        await Assert.That(someValue).IsEqualTo(5);

        int? noneValue = Option<int>.None.ToNullable();
        await Assert.That(noneValue).IsNull();
    }

    [Test]
    public async Task ToNullable_ReferenceType_Some_ReturnsValue_None_ReturnsNull()
    {
        string? someValue = Option<string>.Some("x").ToNullable();
        await Assert.That(someValue).IsEqualTo("x");

        string? noneValue = Option<string>.None.ToNullable();
        await Assert.That(noneValue).IsNull();
    }

    [Test]
    public async Task RoundTrip_ThroughOption_PreservesNull()
    {
        string? original = null;
        await Assert.That(original.ToOption().ToNullable()).IsNull();
    }
}
