using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Msxmc.Common.Base;

public class Option<TValue>
{
    private const int NoneHashCode = 0;

    /// <summary>Value types that this class can hold.</summary>
    private enum Type
    {
        /// <summary>Option has no value.</summary>
        None = 1,

        /// <summary>Option has value.</summary>
        Some = 2,
    }

    /// <summary>Current type.</summary>
    private readonly Type _type;

    /// <summary>
    /// Value this <see cref="Option{TValue}"/> holds.
    /// This is not <see cref="default"/> only if <see cref="_type"/> == <see cref="Type.Some"/>.
    /// </summary>
    private readonly TValue? _value;

    private Option(Type type, TValue? value)
    {
        _type = type;
        _value = value;
    }

    /// <summary>No value.</summary>
    public readonly static Option<TValue> None = new(Type.None, default);

    /// <summary>Create <see cref="Option{TValue}"/> that has a value.</summary>
    /// <param name="value">Value.</param>
    /// <returns>New <see cref="Option{TValue}"/> with value inside.</returns>
    public static Option<TValue> Some(TValue value) => new(Type.Some, value);

    /// <summary>Chain actions on <see cref="Option{TValue}"/>.</summary>
    /// <typeparam name="TNewValue">Next value type.</typeparam>
    /// <param name="func">Function to be applied to value.</param>
    /// <returns>New Option.</returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Option{TValue}"/> type.
    /// </exception>
    public Option<TNewValue> AndThen<TNewValue>(Func<TValue, Option<TNewValue>> func) =>
        _type switch
        {
            Type.None => Option<TNewValue>.None,
            Type.Some => func(_value!),
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>Try next option. If it returns None, return None.</summary>
    /// <param name="func">Function to try.</param>
    /// <returns>
    /// Current Option if it has value, <paramref name="func"/> result otherwise.
    /// </returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Option{TValue}"/> type.
    /// </exception>
    public Option<TValue> OrElse(Func<Option<TValue>> func) =>
        _type switch
        {
            Type.None => func(),
            Type.Some => this,
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>True if this option has value.</summary>
    public bool HasValue => _type == Type.Some;

    /// <summary>Value inside this option.</summary>
    public TValue Value => _value!;

    /// <inheritdoc/>
    public override string ToString() =>
        _type switch
        {
            Type.Some => $"Some({_value})",
            Type.None => "None",
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <inheritdoc/>
    public override int GetHashCode() =>
        _type switch
        {
            Type.Some => _value!.GetHashCode(),
            Type.None => NoneHashCode,
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>Internal equals operator.</summary>
    /// <param name="other">Other result value.</param>
    /// <returns>True if either value or error equal.</returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Option{TValue}"/> type.
    /// </exception>
    private bool Equals(Option<TValue> other)
    {
        if (other._type != _type)
        {
            return false;
        }

        return _type switch
        {
            Type.Some => _value!.Equals(other._value!),
            Type.None => true,
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };
    }

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) =>
        obj is Option<TValue> result && Equals(result);

    public static bool operator ==(Option<TValue> left, Option<TValue> right) => left.Equals(right);

    public static bool operator !=(Option<TValue> left, Option<TValue> right) => !(left == right);

    public static implicit operator Option<TValue>(TValue value) => Option.Some(value);

    public static implicit operator TValue(Option<TValue> option) => option.Value;
}
