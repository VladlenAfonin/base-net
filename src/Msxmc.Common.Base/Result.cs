namespace Msxmc.Common.Base;

public static class Result
{
    public static Result<TValue, TError> Ok<TValue, TError>(TValue value) =>
        Result<TValue, TError>.Ok(value);

    public static Result<TValue, TError> Err<TValue, TError>(TError error) =>
        Result<TValue, TError>.Err(error);
}
