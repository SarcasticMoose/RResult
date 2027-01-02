using RResults.Results;

namespace RResults.Tests.ResultTests;

/// <summary>UnwrapOrThrow is part of the core type, so it works without RResults.Extensions.Functional.</summary>
public class CoreUnwrapTests
{
    [Test]
    public async Task UnwrapOrThrow_Ok_ReturnsValue()
        => await Assert.That(Result<int, string>.Ok(5).UnwrapOrThrow()).IsEqualTo(5);

    [Test]
    public async Task UnwrapOrThrow_Error_ThrowsWithError()
        => await Assert.That(() => Result<int, string>.Error("boom").UnwrapOrThrow())
            .Throws<InvalidOperationException>()
            .WithMessageContaining("boom");

    [Test]
    public async Task UnwrapOrThrow_Default_Throws()
        => await Assert.That(() => default(Result<int, string>).UnwrapOrThrow())
            .Throws<InvalidOperationException>();
}
