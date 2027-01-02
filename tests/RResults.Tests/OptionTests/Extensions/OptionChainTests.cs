using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionChainTests
{
    [Test]
    public async Task And_Some_ReturnsOther_None_ReturnsNone()
    {
        await Assert.That(Option<int>.Some(1).And(Option<string>.Some("b")).UnwrapOrThrow()).IsEqualTo("b");
        await Assert.That(Option<int>.None.And(Option<string>.Some("b")).IsNone).IsTrue();
    }

    [Test]
    public async Task AndThen_Some_CallsFunction_None_ReturnsNone()
    {
        await Assert.That(Option<int>.Some(2).AndThen(x => Option<int>.Some(x * 3)).UnwrapOrThrow()).IsEqualTo(6);
        await Assert.That(Option<int>.Some(2).AndThen(_ => Option<int>.None).IsNone).IsTrue();

        var called = false;
        var none = Option<int>.None.AndThen(x => { called = true; return Option<int>.Some(x); });
        await Assert.That(none.IsNone).IsTrue();
        await Assert.That(called).IsFalse();
    }

    [Test]
    public async Task Or_Some_ReturnsSelf_None_ReturnsOther()
    {
        await Assert.That(Option<int>.Some(1).Or(Option<int>.Some(2)).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(Option<int>.None.Or(Option<int>.Some(2)).UnwrapOrThrow()).IsEqualTo(2);
        await Assert.That(Option<int>.None.Or(Option<int>.None).IsNone).IsTrue();
    }

    [Test]
    public async Task OrElse_Some_DoesNotCallFunction_None_CallsIt()
    {
        var called = false;
        await Assert.That(Option<int>.Some(1).OrElse(() => { called = true; return Option<int>.Some(2); }).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(called).IsFalse();

        await Assert.That(Option<int>.None.OrElse(() => Option<int>.Some(2)).UnwrapOrThrow()).IsEqualTo(2);
    }

    [Test]
    public async Task Xor_SomeIffExactlyOneIsSome()
    {
        await Assert.That(Option<int>.Some(1).Xor(Option<int>.None).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(Option<int>.None.Xor(Option<int>.Some(2)).UnwrapOrThrow()).IsEqualTo(2);
        await Assert.That(Option<int>.Some(1).Xor(Option<int>.Some(2)).IsNone).IsTrue();
        await Assert.That(Option<int>.None.Xor(Option<int>.None).IsNone).IsTrue();
    }

    [Test]
    public async Task Filter_Some_KeepsWhenPredicateHolds()
    {
        await Assert.That(Option<int>.Some(4).Filter(x => x % 2 == 0).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That(Option<int>.Some(3).Filter(x => x % 2 == 0).IsNone).IsTrue();
    }

    [Test]
    public async Task Filter_None_ReturnsNone_WithoutCallingPredicate()
    {
        var called = false;
        var result = Option<int>.None.Filter(x => { called = true; return true; });

        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(called).IsFalse();
    }

    [Test]
    public async Task Flatten_Some_Some_ReturnsInner_Some_None_ReturnsNone()
    {
        var nested = Option<Option<int>>.Some(Option<int>.Some(5));
        await Assert.That(nested.Flatten().UnwrapOrThrow()).IsEqualTo(5);

        var someNone = Option<Option<int>>.Some(Option<int>.None);
        await Assert.That(someNone.Flatten().IsNone).IsTrue();

        var none = Option<Option<int>>.None;
        await Assert.That(none.Flatten().IsNone).IsTrue();
    }
}
