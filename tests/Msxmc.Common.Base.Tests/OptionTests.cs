namespace Msxmc.Common.Base.Tests;

public class OptionTests
{
    private static Option<int> SafeDiv(int a, int b) =>
        b == 0 ? Option.None<int>() : Option.Some(a / b);

    [Fact]
    public void AndThen_FunctionReturnsSome_ReturnsSome()
    {
        var option = SafeDiv(12, 3).AndThen(x => SafeDiv(x, 4));

        Assert.True(option.HasValue);
        Assert.Equal(1, option.Value);
    }

    [Fact]
    public void AndThen_FunctionReturnsNone_ReturnsNone()
    {
        var option = SafeDiv(12, 0).AndThen(x => SafeDiv(x, 4));

        Assert.False(option.HasValue);
    }

    [Fact]
    public void OrElse_AllReturnSome_ReturnsSome()
    {
        var option = SafeDiv(2, 2).OrElse(() => SafeDiv(4, 2));

        Assert.True(option.HasValue);
        Assert.Equal(1, option.Value);
    }

    [Fact]
    public void OrElse_ReturnsNoneThenSome_ReturnsSome()
    {
        var option = SafeDiv(4, 0).OrElse(() => SafeDiv(2, 2));

        Assert.True(option.HasValue);
        Assert.Equal(1, option.Value);
    }

    [Fact]
    public void OrElse_AllReturnNone_ReturnsNone()
    {
        var option = SafeDiv(4, 0).OrElse(() => SafeDiv(2, 0));

        Assert.False(option.HasValue);
    }

    [Fact]
    public void Equals_SameValues_ReturnsTrue()
    {
        var result1 = Option.Some(1);
        var result2 = Option.Some(1);

        Assert.True(result1 == result2);
    }

    [Fact]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var result1 = Option.Some(1);
        var result2 = Option.Some(2);

        Assert.True(result1 != result2);
    }

    [Fact]
    public void Equals_BothNone_ReturnsTrue()
    {
        var result1 = Option.None<int>();
        var result2 = Option.None<int>();

        Assert.True(result1 == result2);
    }
}
