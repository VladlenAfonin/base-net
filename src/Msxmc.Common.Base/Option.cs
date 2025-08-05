namespace Msxmc.Common.Base;

public class Option
{
    public static Option<TValue> Some<TValue>(TValue value) => Option<TValue>.Some(value);

    public static Option<TValue> None<TValue>() => Option<TValue>.None;
}
