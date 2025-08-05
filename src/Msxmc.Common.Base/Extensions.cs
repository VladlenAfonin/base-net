using System.ComponentModel;
using System.Reflection;

namespace Msxmc.Common.Base;

public static class Extensions
{
    public static Option<V> ToOption<V, E>(this Result<V, E> result)
    {
        return result.IsOk ? Option.Some(result.Value) : Option.None<V>();
    }

    public static Option<V> ToOption<V>(this V? x)
    {
        return x is not null ? Option.Some(x) : Option.None<V>();
    }

    public static Option<string> GetDescription<T>(this T x)
        where T : Enum
    {
        var descriptionAttribute = typeof(T)
            .GetField(x.ToString())
            ?.GetCustomAttribute<DescriptionAttribute>();
        if (descriptionAttribute is null)
        {
            return Option.None<string>();
        }

        return Option.Some(descriptionAttribute.Description);
    }

    public static string FinishWithSingleDot(this string x)
    {
        return x.Trim().TrimEnd('.') + '.';
    }
}
