using System.Diagnostics.Contracts;

namespace Msxmc.Common.Base;

[Serializable]
public readonly struct Unit : IEquatable<Unit>, IComparable<Unit>
{
    public static readonly Unit Default = default;

    [Pure]
    public override int GetHashCode() => 0;

    [Pure]
    public override bool Equals(object? obj) => obj is Unit;

    [Pure]
    public override string ToString() => "()";

    [Pure]
    public bool Equals(Unit other) => true;

    [Pure]
    public static bool operator ==(Unit _1, Unit _2) => true;

    [Pure]
    public static bool operator !=(Unit _1, Unit _2) => false;

    [Pure]
    public static bool operator >(Unit _1, Unit _2) => false;

    [Pure]
    public static bool operator >=(Unit _1, Unit _2) => true;

    [Pure]
    public static bool operator <(Unit _1, Unit _2) => false;

    [Pure]
    public static bool operator <=(Unit _1, Unit _2) => true;

    /// <summary>Provide an alternative value to unit.</summary>
    /// <typeparam name="T">Alternative value type.</typeparam>
    /// <param name="anything">Alternative value.</param>
    /// <returns>Alternative value.</returns>
    [Pure]
    public static T Return<T>(T anything) => anything;

    /// <summary>Provide an alternative value to unit.</summary>
    /// <typeparam name="T">Alternative value type.</typeparam>
    /// <param name="anything">Alternative value.</param>
    /// <returns>Alternative value.</returns>
    [Pure]
    public static T Return<T>(Func<T> anything) => anything();

    /// <summary>Always equal.</summary>
    [Pure]
    public int CompareTo(Unit other) => 0;

    [Pure]
    public static Unit operator +(Unit _1, Unit _2) => Default;

    [Pure]
    public static implicit operator ValueTuple(Unit _) => default;

    [Pure]
    public static implicit operator Unit(ValueTuple _) => default;
}
