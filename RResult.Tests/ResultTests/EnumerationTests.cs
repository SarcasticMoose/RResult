using RResult.Extensions.Functional.Option;
using RResult.Extensions.Functional.Results;
using RResult.Options;
using RResult.Results;

namespace RResult.Tests.ResultTests;

public class EnumerationTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err() => Result<int, TestBaseError>.Error(new TestBaseError());

    // Option foreach

    [Test]
    public async Task OptionForeach_Some_YieldsValueOnce()
    {
        var values = new List<int>();
        foreach (var x in Option<int>.Some(7)) values.Add(x);
        await Assert.That(values).IsSequenceEqualTo([7]);
    }

    [Test]
    public async Task OptionForeach_None_YieldsNothing()
    {
        var values = new List<int>();
        foreach (var x in Option<int>.None) values.Add(x);
        await Assert.That(values).IsEmpty();
    }

    // Result AsEnumerable

    [Test]
    public async Task ResultForeach_Ok_YieldsValueOnce()
    {
        var values = new List<int>();
        foreach (var x in Ok(3).AsEnumerable()) values.Add(x);
        await Assert.That(values).IsSequenceEqualTo([3]);
    }

    [Test]
    public async Task ResultForeach_Err_YieldsNothing()
    {
        var values = new List<int>();
        foreach (var x in Err().AsEnumerable()) values.Add(x);
        await Assert.That(values).IsEmpty();
    }

    [Test]
    public async Task ResultAsEnumerable_LinqWorks()
    {
        await Assert.That(Ok(2).AsEnumerable().Select(x => x * 10).ToArray()).IsSequenceEqualTo([20]);
    }

    [Test]
    public async Task ResultAsEnumerable_Default_YieldsNothing()
    {
        await Assert.That(default(Result<int, TestBaseError>).AsEnumerable().ToArray()).IsEmpty();
    }

    // AsSlice (span-returning code runs in sync helpers: spans cannot live across await)

    private static int[] SliceInt(Result<int, TestBaseError> r) => r.AsSlice().ToArray();

    private static int[] SliceArray(Result<int[], TestBaseError> r) => r.AsSlice().ToArray();

    private static string SliceString(Result<string, TestBaseError> r) => r.AsSlice().ToString();

    [Test]
    public async Task AsSlice_Ok_ReturnsSingleElement()
    {
        await Assert.That(SliceInt(Ok(5))).IsSequenceEqualTo([5]);
    }

    [Test]
    public async Task AsSlice_Err_ReturnsEmpty()
    {
        await Assert.That(SliceInt(Err())).IsEmpty();
    }

    [Test]
    public async Task AsSlice_ArrayOk_ReturnsArrayElements()
    {
        var r = Result<int[], TestBaseError>.Ok([1, 2, 3]);
        await Assert.That(SliceArray(r)).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task AsSlice_ArrayErr_ReturnsEmpty()
    {
        var r = Result<int[], TestBaseError>.Error(new TestBaseError());
        await Assert.That(SliceArray(r)).IsEmpty();
    }

    [Test]
    public async Task AsSlice_StringOk_ReturnsChars()
    {
        var r = Result<string, TestBaseError>.Ok("abc");
        await Assert.That(SliceString(r)).IsEqualTo("abc");
    }

    [Test]
    public async Task AsSlice_StringErr_ReturnsEmpty()
    {
        var r = Result<string, TestBaseError>.Error(new TestBaseError());
        await Assert.That(SliceString(r)).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task OptionAsSlice_StillResolves()
    {
        await Assert.That(OptionSlice(Option<int>.Some(9))).IsSequenceEqualTo([9]);
    }

    private static int[] OptionSlice(Option<int> opt) => opt.AsSlice().ToArray();
}
