namespace Functional.Toolkit.OptionType;

/// <summary>
/// A value that may or may not be present. Create it with the methods of <see cref="Option"/>.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
public readonly struct Option<T> : IEquatable<Option<T>>
{
    private static readonly Option<T> Default = new(default, false);

    private readonly T? _value;

    /// <summary>
    /// The value of the Option.
    /// </summary>
    /// <exception cref="InvalidOperationException">The Option is empty (None).</exception>
    public T Value
    {
        get
        {
            if (!HasValue)
            {
                throw new InvalidOperationException();
            }

            return _value!;
        }
    }

    /// <summary>
    /// Whether the Option has a value (Some).
    /// </summary>
    public bool HasValue { get; }

    /// <summary>
    /// Whether the Option is empty (None).
    /// </summary>
    public bool IsNone => !HasValue;

    internal static Option<T> Some(T value) => new(value, true);

    internal static Option<T> None() => Default;

    /// <summary>
    /// Converts a value to an Option: None when it is null, Some otherwise.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    public static implicit operator Option<T>(T? value) => Option.From(value);

    /// <summary>
    /// Two Options are equal when both are empty, or when both have equal values.
    /// </summary>
    /// <param name="other">The Option to compare with.</param>
    /// <returns><c>true</c> if they are equal, otherwise <c>false</c>.</returns>
    public bool Equals(Option<T> other) =>
        !HasValue && !other.HasValue || HasValue && other.HasValue && Value!.Equals(other.Value);

    /// <summary>
    /// Checks whether two Options are equal.
    /// </summary>
    public static bool operator ==(Option<T> a, Option<T> b) => a.Equals(b);

    /// <summary>
    /// Checks whether two Options are different.
    /// </summary>
    public static bool operator !=(Option<T> a, Option<T> b) => !(a == b);

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        return obj is Option<T> option && Equals(option);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        if (!HasValue)
        {
            return 0;
        }

        unchecked
        {
            return (_value!.GetHashCode() * 397) ^ HasValue.GetHashCode();
        }
    }

    /// <summary>
    /// Returns the text <c>Some&lt;Type&gt;(value)</c> or <c>None&lt;Type&gt;</c>.
    /// </summary>
    public override string ToString() =>
        HasValue ? $"Some<{typeof(T).Name}>({Value!.ToString()})" : $"None<{typeof(T).Name}>";

    private Option(T? value, bool hasValue)
    {
        if (hasValue && value == null)
        {
            throw new ArgumentNullException(nameof(value), "Option.Some cannot be assigned a null value");
        }

        _value = value;
        HasValue = hasValue;
    }
}
