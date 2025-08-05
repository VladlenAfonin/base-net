using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Msxmc.Common.Base;

public class Result<TValue, TError>
{
    /// <summary>Value types that this class can hold.</summary>
    private enum Type
    {
        /// <summary>Result contains value.</summary>
        Value = 1,

        /// <summary>Result contains error.</summary>
        Error = 2,
    }

    /// <summary>
    /// Type of current result. This specifies which type of data is stored inside.
    /// </summary>
    private readonly Type _type;

    /// <summary>Has value when <see cref="_type"/> == <see cref="Type.Value"/>.</summary>
    private readonly TValue? _value;

    /// <summary>Has value when <see cref="_type"/> == <see cref="Type.Error"/>.</summary>
    private readonly TError? _error;

    private Result(Type type, TValue? value, TError? error)
    {
        _type = type;
        _value = value;
        _error = error;
    }

    /// <summary>Create successful result.</summary>
    /// <param name="value">Value.</param>
    /// <returns>Successful result.</returns>
    public static Result<TValue, TError> Ok(TValue value) => new(Type.Value, value, default);

    /// <summary>Create failed result.</summary>
    /// <param name="error">Error.</param>
    /// <returns>Failed result.</returns>
    public static Result<TValue, TError> Err(TError error) => new(Type.Error, default, error);

    /// <summary>Execute the next operation.</summary>
    /// <typeparam name="TNewValue">New value type.</typeparam>
    /// <param name="func">Function to execute.</param>
    /// <returns>New result.</returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Result{TValue, TError}"/> type.
    /// </exception>
    public Result<TNewValue, TError> AndThen<TNewValue>(
        Func<TValue, Result<TNewValue, TError>> func
    ) =>
        _type switch
        {
            Type.Value => func(_value!),
            Type.Error => Result<TNewValue, TError>.Err(_error!),
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>Execute operation if previous operation failed.</summary>
    /// <typeparam name="TNewError">New error type.</typeparam>
    /// <param name="func">Function to execute.</param>
    /// <returns>New result.</returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Result{TValue, TError}"/> type.
    /// </exception>
    public Result<TValue, TNewError> OrElse<TNewError>(
        Func<TError, Result<TValue, TNewError>> func
    ) =>
        _type switch
        {
            Type.Value => Result<TValue, TNewError>.Ok(_value!),
            Type.Error => func(_error!),
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>Is result successful.</summary>
    public bool IsOk => _type == Type.Value;

    /// <summary>Is result failed.</summary>
    public bool IsErr => !IsOk;

    /// <summary>Value.</summary>
    public TValue Value => _value!;

    /// <summary>Error.</summary>
    public TError Error => _error!;

    /// <inheritdoc/>
    public override string ToString() =>
        _type switch
        {
            Type.Value => $"Ok({_value})",
            Type.Error => $"Err({_error})",
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <inheritdoc/>
    public override int GetHashCode() =>
        _type switch
        {
            Type.Value => _value!.GetHashCode(),
            Type.Error => _error!.GetHashCode(),
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };

    /// <summary>Internal equals operator.</summary>
    /// <param name="other">Other result value.</param>
    /// <returns>True if either value or error equal.</returns>
    /// <exception cref="UnknownTypeException{Type}">
    /// Unreachable. Thrown if unknown <see cref="Result{TValue, TError}"/> type.
    /// </exception>
    private bool Equals(Result<TValue, TError> other)
    {
        if (other._type != _type)
        {
            return false;
        }

        return _type switch
        {
            Type.Value => _value!.Equals(other._value),
            Type.Error => _error!.Equals(other._error),
            _ => throw new UnreachableException($"Unknown type {_type}."), // unreachable
        };
    }

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) =>
        obj is Result<TValue, TError> result && Equals(result);

    public static bool operator ==(Result<TValue, TError> left, Result<TValue, TError> right) =>
        left.Equals(right);

    public static bool operator !=(Result<TValue, TError> left, Result<TValue, TError> right) =>
        !(left == right);
}
