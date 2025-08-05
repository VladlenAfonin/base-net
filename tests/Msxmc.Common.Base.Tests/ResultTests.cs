namespace Msxmc.Common.Base.Tests;

public class ResultTests
{
    private const string ZeroDivisionError = "ZeroDivisionError";

    private static Result<int, string> SafeDiv(int a, int b) =>
        b == 0 ? Result.Err<int, string>(ZeroDivisionError) : Result.Ok<int, string>(a / b);

    [Fact]
    public void AndThen_SuccessfulFunctionCall_ReturnsSuccessfulResult()
    {
        var result = SafeDiv(12, 3).AndThen(x => SafeDiv(x, 4));

        Assert.True(result.IsOk);
        Assert.False(result.IsErr);
        Assert.Equal(1, result.Value);
    }

    [Fact]
    public void AndThen_FailedFunctionCall_ReturnsErrorResult()
    {
        var result = SafeDiv(12, 0).AndThen(x => SafeDiv(x, 4));

        Assert.False(result.IsOk);
        Assert.True(result.IsErr);
        Assert.Equal(ZeroDivisionError, result.Error);
    }

    [Fact]
    public void OrElse_OnlySuccessfulCalls_ReturnsSuccessfulResult()
    {
        var result = Result.Ok<int, string>(1).OrElse(_ => Result.Ok<int, string>(2));

        Assert.True(result.IsOk);
        Assert.False(result.IsErr);
        Assert.Equal(1, result.Value);
    }

    [Fact]
    public void OrElse_OnlySuccessfulThenUnsuccessfulCalls_ReturnsSuccessfulResult()
    {
        var result = SafeDiv(1, 0).OrElse(_ => Result.Ok<int, string>(2));

        Assert.True(result.IsOk);
        Assert.False(result.IsErr);
        Assert.Equal(2, result.Value);
    }

    [Fact]
    public void OrElse_OnlyUnsuccessfulCalls_ReturnsSuccessfulResult()
    {
        var result = SafeDiv(1, 0).OrElse(_ => SafeDiv(2, 0));

        Assert.False(result.IsOk);
        Assert.True(result.IsErr);
        Assert.Equal(ZeroDivisionError, result.Error);
    }

    [Fact]
    public void Equals_SameValues_ReturnsTrue()
    {
        var result1 = Result.Ok<int, string>(1);
        var result2 = Result.Ok<int, string>(1);

        Assert.True(result1 == result2);
    }

    [Fact]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var result1 = Result.Ok<int, string>(1);
        var result2 = Result.Ok<int, string>(2);

        Assert.True(result1 != result2);
    }

    [Fact]
    public void Equals_SameErrors_ReturnsTrue()
    {
        var result1 = Result.Err<string, int>(1);
        var result2 = Result.Err<string, int>(1);

        Assert.True(result1 == result2);
    }

    [Fact]
    public void Equals_DifferentErrors_ReturnsFalse()
    {
        var result1 = Result.Err<string, int>(1);
        var result2 = Result.Err<string, int>(2);

        Assert.True(result1 != result2);
    }
}
