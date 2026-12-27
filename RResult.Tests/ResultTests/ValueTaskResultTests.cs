using RResult.Extensions.Functional.Results;
using RResult.Results;

namespace RResult.Tests.ResultTests;

public class ValueTaskResultTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));

    private static ValueTask<int> DoubleLater(int value) => Yield(value * 2);
    private static ValueTask<int> DoubleNow(int value) => ValueTask.FromResult(value * 2);
    private static ValueTask<Result<int, TestBaseError>> OkLater(int value) => Yield(Ok(value));
    private static ValueTask<Result<int, TestBaseError>> OkNow(int value) => ValueTask.FromResult(Ok(value));
    private static ValueTask<Result<int, TestBaseError>> ErrLater(string message = "e") => Yield(Err(message));
    private static ValueTask<Result<int, TestBaseError>> ErrNow(string message = "e") => ValueTask.FromResult(Err(message));

    private static async ValueTask<T> Yield<T>(T value)
    {
        await Task.Yield();
        return value;
    }

    private static async ValueTask NoOpLater() => await Task.Yield();

    // MapAsync (ValueTask)

    [Test]
    public async Task MapAsync_ValueTask_CompletedAndAsync()
    {
        await Assert.That((await Ok(2).MapAsync(DoubleNow)).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Ok(2).MapAsync(DoubleLater)).UnwrapOrThrow()).IsEqualTo(4);
    }

    [Test]
    public async Task MapAsync_ValueTask_ErrDoesNotInvokeCallback()
    {
        var calls = 0;
        int Callback(int x) { calls++; return x; }
        ValueTask<int> Wrapped(int x) => ValueTask.FromResult(Callback(x));

        var result = await Err("boom").MapAsync(Wrapped);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("boom");
        await Assert.That(calls).IsEqualTo(0);
    }

    [Test]
    public async Task MapAsync_ValueTask_DefaultThrows()
    {
        await Assert.That(async () => await default(Result<int, TestBaseError>).MapAsync(DoubleNow))
            .Throws<InvalidOperationException>();
    }

    // MapErrorAsync (ValueTask)

    [Test]
    public async Task MapErrorAsync_ValueTask_CompletedAndAsync()
    {
        ValueTask<NewTypeError> Now(TestBaseError e) => ValueTask.FromResult(new NewTypeError(e.Message + "!"));
        async ValueTask<NewTypeError> Later(TestBaseError e) { await Task.Yield(); return new NewTypeError(e.Message + "?"); }

        await Assert.That((await Err("x").MapErrorAsync(Now)).UnwrapErrorOrThrow().Message).IsEqualTo("x!");
        await Assert.That((await Err("x").MapErrorAsync(Later)).UnwrapErrorOrThrow().Message).IsEqualTo("x?");
        await Assert.That((await Ok(1).MapErrorAsync(Later)).UnwrapOrThrow()).IsEqualTo(1);
    }

    [Test]
    public async Task MapErrorAsync_ValueTask_DefaultThrows()
    {
        ValueTask<NewTypeError> Now(TestBaseError e) => ValueTask.FromResult(new NewTypeError(e.Message));
        await Assert.That(async () => await default(Result<int, TestBaseError>).MapErrorAsync(Now))
            .Throws<InvalidOperationException>();
    }

    // AndThenAsync / OrElseAsync (ValueTask)

    [Test]
    public async Task AndThenAsync_ValueTask_CompletedAndAsync()
    {
        await Assert.That((await Ok(1).AndThenAsync(OkNow)).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That((await Ok(1).AndThenAsync(OkLater)).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That((await Err("first").AndThenAsync(OkLater)).UnwrapErrorOrThrow().Message).IsEqualTo("first");
        await Assert.That((await Ok(1).AndThenAsync(_ => ErrLater("e"))).UnwrapErrorOrThrow().Message).IsEqualTo("e");
    }

    [Test]
    public async Task AndThenAsync_ValueTask_ErrDoesNotInvokeCallback()
    {
        var calls = 0;
        ValueTask<Result<int, TestBaseError>> Counting(int x) { calls++; return OkNow(x); }
        await Err().AndThenAsync(Counting);
        await Assert.That(calls).IsEqualTo(0);
    }

    [Test]
    public async Task AndThenAsync_ValueTask_DefaultThrows()
    {
        await Assert.That(async () => await default(Result<int, TestBaseError>).AndThenAsync(OkNow))
            .Throws<InvalidOperationException>();
    }

    [Test]
    public async Task OrElseAsync_ValueTask_CompletedAndAsync()
    {
        ValueTask<Result<int, TestBaseError>> RecoverNow(TestBaseError _) => OkNow(7);
        ValueTask<Result<int, TestBaseError>> RecoverLater(TestBaseError _) => OkLater(8);

        await Assert.That((await Err().OrElseAsync(RecoverNow)).UnwrapOrThrow()).IsEqualTo(7);
        await Assert.That((await Err().OrElseAsync(RecoverLater)).UnwrapOrThrow()).IsEqualTo(8);
        await Assert.That((await Ok(3).OrElseAsync(RecoverLater)).UnwrapOrThrow()).IsEqualTo(3);
    }

    [Test]
    public async Task OrElseAsync_ValueTask_DefaultThrows()
    {
        ValueTask<Result<int, TestBaseError>> RecoverNow(TestBaseError _) => OkNow(7);
        await Assert.That(async () => await default(Result<int, TestBaseError>).OrElseAsync(RecoverNow))
            .Throws<InvalidOperationException>();
    }

    // InspectAsync / InspectErrorAsync (ValueTask)

    [Test]
    public async Task InspectAsync_ValueTask_CompletedAndAsync()
    {
        var seen = new List<int>();
        ValueTask Now(int x) { seen.Add(x); return ValueTask.CompletedTask; }

        await Ok(1).InspectAsync(Now);
        await Ok(2).InspectAsync(x => { seen.Add(x); return NoOpLater(); });
        await Err().InspectAsync(Now);

        await Assert.That(seen).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task InspectErrorAsync_ValueTask_CompletedAndAsync()
    {
        var seen = new List<string>();
        ValueTask Now(TestBaseError e) { seen.Add(e.Message); return ValueTask.CompletedTask; }

        await Err("a").InspectErrorAsync(Now);
        await Err("b").InspectErrorAsync(e => { seen.Add(e.Message + "!"); return NoOpLater(); });
        await Ok(1).InspectErrorAsync(Now);

        await Assert.That(seen).IsSequenceEqualTo(["a", "b!"]);
    }

    // UnwrapOrElseAsync / MatchAsync (ValueTask)

    [Test]
    public async Task UnwrapOrElseAsync_ValueTask_CompletedAndAsync()
    {
        ValueTask<int> LengthNow(TestBaseError e) => ValueTask.FromResult(e.Message.Length);
        ValueTask<int> LengthLater(TestBaseError e) => Yield(e.Message.Length);

        await Assert.That(await Err("abc").UnwrapOrElseAsync(LengthNow)).IsEqualTo(3);
        await Assert.That(await Err("abcd").UnwrapOrElseAsync(LengthLater)).IsEqualTo(4);
        await Assert.That(await Ok(9).UnwrapOrElseAsync(LengthLater)).IsEqualTo(9);
    }

    [Test]
    public async Task MatchAsync_ValueTask_CompletedAndAsync()
    {
        ValueTask<string> OkNowText(int x) => ValueTask.FromResult($"ok {x}");
        ValueTask<string> ErrLaterText(TestBaseError e) => Yield($"err {e.Message}");

        await Assert.That(await Ok(1).MatchAsync(OkNowText, ErrLaterText)).IsEqualTo("ok 1");
        await Assert.That(await Err("x").MatchAsync(OkNowText, ErrLaterText)).IsEqualTo("err x");
    }

    [Test]
    public async Task MatchAsync_ValueTask_DefaultThrows()
    {
        ValueTask<string> OkNowText(int x) => ValueTask.FromResult($"ok {x}");
        ValueTask<string> ErrNowText(TestBaseError e) => ValueTask.FromResult(e.Message);
        await Assert.That(async () => await default(Result<int, TestBaseError>).MatchAsync(OkNowText, ErrNowText))
            .Throws<InvalidOperationException>();
    }

    // AsyncResult.TryAsync

    [Test]
    public async Task TryAsync_ValueTaskFunc_CompletedAndAsync()
    {
        var now = await AsyncResult.TryAsync(() => ValueTask.FromResult(1), ex => new TestBaseError(ex.Message));
        var later = await AsyncResult.TryAsync(() => Yield(2), ex => new TestBaseError(ex.Message));
        await Assert.That(now.UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(later.UnwrapOrThrow()).IsEqualTo(2);
    }

    [Test]
    public async Task TryAsync_ValueTaskFunc_MapsFailures()
    {
        Func<ValueTask<int>> throwing = () => throw new InvalidOperationException("sync");
        var thrown = await AsyncResult.TryAsync<int, TestBaseError>(throwing, ex => new TestBaseError(ex.Message));
        await Assert.That(thrown.UnwrapErrorOrThrow().Message).IsEqualTo("sync");

        Func<ValueTask<int>> faultingAsync = async () => { await Task.Yield(); throw new InvalidOperationException("async"); };
        var faulted = await AsyncResult.TryAsync<int, TestBaseError>(faultingAsync, ex => new TestBaseError(ex.Message));
        await Assert.That(faulted.UnwrapErrorOrThrow().Message).IsEqualTo("async");
    }

    [Test]
    public async Task TryAsync_ValueTaskFunc_RethrowsCancellation()
    {
        Func<ValueTask<int>> canceling = async () => { await Task.Yield(); throw new OperationCanceledException(); };
        await Assert.That(async () => await AsyncResult.TryAsync<int, TestBaseError>(canceling, ex => new TestBaseError(ex.Message)))
            .Throws<OperationCanceledException>();
    }

    [Test]
    public async Task TryAsync_Task_SyncThrowMapsToError()
    {
        Func<Task<int>> throwing = () => throw new InvalidOperationException("sync");
        var result = await AsyncResult.TryAsync<int, TestBaseError>(throwing, ex => new TestBaseError(ex.Message));
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("sync");
    }

    [Test]
    public async Task TryAsync_Task_FaultedTaskMapsToError()
    {
        var result = await AsyncResult.TryAsync<int, TestBaseError>(
            () => Task.FromException<int>(new InvalidOperationException("faulted")),
            ex => new TestBaseError(ex.Message));
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("faulted");
    }

    [Test]
    public async Task TryAsync_Task_CanceledTaskIsRethrown()
    {
        await Assert.That(async () => await AsyncResult.TryAsync<int, TestBaseError>(
                () => Task.FromCanceled<int>(new CancellationToken(canceled: true)),
                ex => new TestBaseError(ex.Message)))
            .Throws<OperationCanceledException>();
    }

    [Test]
    public async Task TryAsync_ValueTaskFunc_CanceledValueTaskIsRethrown()
    {
        await Assert.That(async () => await AsyncResult.TryAsync<int, TestBaseError>(
                () => ValueTask.FromCanceled<int>(new CancellationToken(canceled: true)),
                ex => new TestBaseError(ex.Message)))
            .Throws<OperationCanceledException>();
    }

    // AsyncResult.TraverseAsync

    [Test]
    public async Task TraverseAsync_ValueTask_AllOk_CompletedAndAsync()
    {
        var now = await new[] { 1, 2, 3 }.TraverseAsync(OkNow);
        var later = await new[] { 1, 2, 3 }.TraverseAsync(OkLater);
        await Assert.That(now.UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
        await Assert.That(later.UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_StopsAtFirstError()
    {
        var processed = new List<int>();
        ValueTask<Result<int, TestBaseError>> Select(int x)
        {
            processed.Add(x);
            return x == 2 ? ErrLater("two") : OkNow(x);
        }

        var result = await new[] { 1, 2, 3 }.TraverseAsync(Select);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("two");
        await Assert.That(processed).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_UnknownCountSource()
    {
        var source = Enumerable.Range(1, 5).Where(x => x % 2 == 1);
        var result = await source.TraverseAsync(OkLater);
        await Assert.That(result.UnwrapOrThrow()).IsSequenceEqualTo([1, 3, 5]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_EmptySource()
    {
        var result = await Array.Empty<int>().TraverseAsync(OkLater);
        await Assert.That(result.UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task TraverseAsync_Task_StopsAtFirstErrorAndReturnsArray()
    {
        var processed = new List<int>();
        Task<Result<int, TestBaseError>> Select(int x)
        {
            processed.Add(x);
            return Task.FromResult(x == 2 ? Err("two") : Ok(x));
        }

        var result = await new[] { 1, 2, 3 }.TraverseAsync(Select);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("two");
        await Assert.That(processed).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_DefaultSelectorResultThrows()
    {
        ValueTask<Result<int, TestBaseError>> Select(int _) => ValueTask.FromResult(default(Result<int, TestBaseError>));
        await Assert.That(async () => await new[] { 1 }.TraverseAsync(Select))
            .Throws<InvalidOperationException>();
    }
}
