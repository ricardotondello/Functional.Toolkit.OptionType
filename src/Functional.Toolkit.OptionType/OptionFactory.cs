namespace Functional.Toolkit.OptionType;

/// <summary>
/// Creates <see cref="Option{T}"/> instances.
/// </summary>
public static class Option
{
    /// <summary>
    /// Creates an Option from a value that may be null.
    /// </summary>
    /// <param name="valueOrNull">The value, or null.</param>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <returns>None when the value is null, Some otherwise.</returns>
    public static Option<T> From<T>(T? valueOrNull) => valueOrNull == null ? None<T>() : Some(valueOrNull);

    /// <summary>
    /// Creates an Option from a value that may be null.
    /// </summary>
    /// <param name="valueOrNull">The value, or null.</param>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <returns>None when the value is null, Some otherwise.</returns>
    public static Option<T> From<T>(T? valueOrNull) where T : struct =>
        valueOrNull == null ? None<T>() : Some(valueOrNull.Value);

    /// <summary>
    /// Creates an Option that has a value.
    /// </summary>
    /// <param name="instance">The value.</param>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <returns>An Option holding the value.</returns>
    /// <exception cref="ArgumentNullException">The value is null.</exception>
    public static Option<T> Some<T>(T instance) => Option<T>.Some(instance);

    /// <summary>
    /// Creates an empty Option.
    /// </summary>
    /// <typeparam name="T">The type of the missing value.</typeparam>
    /// <returns>An Option without a value.</returns>
    public static Option<T> None<T>() => Option<T>.None();
}
