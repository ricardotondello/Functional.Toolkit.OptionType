namespace Functional.Toolkit.OptionType;

/// <summary>
/// Provides extension methods for working with the Option type.
/// </summary>
public static class OptionExtensions
{
    /// <summary>Extensions for an <see cref="Option{T}"/> that holds a value type.</summary>
    /// <typeparam name="T">The type of the value held by the Option.</typeparam>
    /// <param name="option">The Option instance.</param>
    extension<T>(Option<T> option) where T : struct
    {
        /// <summary>
        /// Returns the value of the Option if it has a value (Some), or null if it is empty (None).
        /// </summary>
        /// <returns>The value of the Option or null.</returns>
        public T? ValueOrNull() =>
            option.HasValue ? option.Value : null;

        /// <summary>
        /// Returns the value of the Option if it has a value (Some), or the default value of the underlying type if it is empty (None),
        /// for example 0 for an empty <c>Option&lt;int&gt;</c>. Use <c>ValueOrNull</c> to get null instead.
        /// </summary>
        /// <returns>The value of the Option or the default value.</returns>
        public T? ValueOrDefault() =>
            option.HasValue ? option.Value : default;

        /// <summary>
        /// Returns the value of the Option if it has a value (Some), or a fallback value if it is empty (None).
        /// </summary>
        /// <param name="fallback">The fallback value.</param>
        /// <returns>The value of the Option or the fallback value.</returns>
        public T? ValueOr(T fallback) =>
            option.HasValue ? option.Value : fallback;
    }

    /// <summary>Extensions for an <see cref="Option{T}"/>.</summary>
    /// <typeparam name="T">The type of the value held by the Option.</typeparam>
    /// <param name="option">The Option instance.</param>
    extension<T>(Option<T> option)
    {
        /// <summary>
        /// Executes the specified action if the Option has a value (Some). Returns the original Option.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        /// <returns>The original Option.</returns>
        public Option<T> WhenSome(Action<T> action)
        {
            if (option.HasValue)
            {
                action(option.Value);
            }

            return option;
        }

        /// <summary>
        /// Asynchronously executes the specified action if the Option has a value (Some). Returns the original Option wrapped in a task.
        /// </summary>
        /// <param name="action">The async action to be executed.</param>
        /// <returns>A task representing the original Option.</returns>
        public async Task<Option<T>> WhenSome(Func<T, Task> action)
        {
            if (option.HasValue)
            {
                await action(option.Value);
            }

            return option;
        }

        /// <summary>
        /// Executes the specified action if the Option is empty (None). Returns the original Option.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        /// <returns>The original Option.</returns>
        public Option<T> WhenNone(Action action)
        {
            if (option.IsNone)
            {
                action();
            }

            return option;
        }

        /// <summary>
        /// Asynchronously executes the specified action if the Option is empty (None). Returns the original Option wrapped in a task.
        /// </summary>
        /// <param name="action">The async action to be executed.</param>
        /// <returns>A task representing the original Option.</returns>
        public async Task<Option<T>> WhenNone(Func<Task> action)
        {
            if (option.IsNone)
            {
                await action();
            }

            return option;
        }

        /// <summary>
        /// Executes the specified action regardless of whether the Option has a value or is empty. Returns the original Option.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        /// <returns>The original Option.</returns>
        public Option<T> WhenAny(Action<Option<T>> action)
        {
            action(option);

            return option;
        }

        /// <summary>
        /// Applies the specified function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied to the Option's value.</param>
        /// <returns>A new Option containing the result of the function.</returns>
        public Option<T> OnSome(Func<T, Option<T>> fn) =>
            option.HasValue ? fn(option.Value) : option;

        /// <summary>
        /// Applies the specified asynchronous function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The asynchronous function to be applied to the Option's value.</param>
        /// <returns>A task representing the new Option containing the result of the function.</returns>
        public Task<Option<T>> OnSome(Func<T, Task<Option<T>>> fn) =>
            option.HasValue ? fn(option.Value) : Task.FromResult(option);

        /// <summary>
        /// Applies the specified function to the Option if it is empty (None), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied when the Option is empty.</param>
        /// <returns>A new Option resulting from the function.</returns>
        public Option<T> OnNone(Func<Option<T>> fn) => option.IsNone ? fn() : option;

        /// <summary>
        /// Applies the specified asynchronous function to the Option if it is empty (None), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The asynchronous function to be applied when the Option is empty.</param>
        /// <returns>A task representing the new Option resulting from the function.</returns>
        public Task<Option<T>> OnNone(Func<Task<Option<T>>> fn) =>
            option.IsNone ? fn() : Task.FromResult(option);

        /// <summary>
        /// Applies the specified function to the Option regardless of whether it has a value or is empty, and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied.</param>
        /// <returns>A new Option resulting from the function.</returns>
        public Option<T> OnAny(Func<Option<T>> fn) => fn();

        /// <summary>
        /// Applies the specified function to the Option regardless of whether it has a value or is empty, and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied.</param>
        /// <returns>A new Option resulting from the function.</returns>
        public Option<T> OnAny(Func<Option<T>, Option<T>> fn) => fn(option);

        /// <summary>
        /// Applies the specified function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <typeparam name="TY">The generic type of the resulting Option.</typeparam>
        /// <param name="fn">The function to be applied to the Option's value.</param>
        /// <returns>A new Option containing the result of the function.</returns>
        public Option<TY> Map<TY>(Func<T, TY?> fn) =>
            option.HasValue ? Option.From(fn(option.Value)) : Option.None<TY>();
    }

    /// <summary>Extensions for a task that produces an <see cref="Option{T}"/>, so async calls can be chained.</summary>
    /// <typeparam name="T">The type of the value held by the Option.</typeparam>
    /// <param name="optionTask">A task representing the Option instance.</param>
    extension<T>(Task<Option<T>> optionTask)
    {
        /// <summary>
        /// Asynchronously executes the specified action if the awaited Option has a value (Some). Returns the original Option wrapped in a task.
        /// </summary>
        /// <param name="action">The async action to be executed.</param>
        /// <returns>A task representing the original Option.</returns>
        public async Task<Option<T>> WhenSomeAsync(Func<T, Task> action)
        {
            var option = await optionTask;
            if (option.HasValue)
            {
                await action(option.Value);
            }

            return option;
        }

        /// <summary>
        /// Asynchronously executes the specified action if the awaited Option is empty (None). Returns the original Option wrapped in a task.
        /// </summary>
        /// <param name="action">The async action to be executed.</param>
        /// <returns>A task representing the original Option.</returns>
        public async Task<Option<T>> WhenNoneAsync(Func<Task> action)
        {
            var option = await optionTask;
            if (option.IsNone)
            {
                await action();
            }

            return option;
        }

        /// <summary>
        /// Asynchronously executes the specified action regardless of whether the awaited Option has a value or is empty. Returns the original Option wrapped in a task.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        /// <returns>A task representing the original Option.</returns>
        public async Task<Option<T>> WhenAnyAsync(Action<Option<T>> action)
        {
            var option = await optionTask;
            action(option);

            return option;
        }

        /// <summary>
        /// Asynchronously applies the specified function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied to the Option's value.</param>
        /// <returns>A task representing the new Option containing the result of the function.</returns>
        public async Task<Option<T>> OnSomeAsync(Func<T, Option<T>> fn)
        {
            var option = await optionTask;
            return option.HasValue ? fn(option.Value) : option;
        }

        /// <summary>
        /// Asynchronously applies the specified function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The asynchronous function to be applied to the Option's value.</param>
        /// <returns>A task representing the new Option containing the result of the function.</returns>
        public async Task<Option<T>> OnSomeAsync(Func<T, Task<Option<T>>> fn)
        {
            var option = await optionTask;
            return option.HasValue ? await fn(option.Value) : option;
        }

        /// <summary>
        /// Asynchronously applies the specified function to the Option if it is empty (None), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied when the Option is empty.</param>
        /// <returns>A task representing the new Option resulting from the function.</returns>
        public async Task<Option<T>> OnNoneAsync(Func<Option<T>> fn)
        {
            var option = await optionTask;
            return option.IsNone ? fn() : option;
        }

        /// <summary>
        /// Asynchronously applies the specified function to the Option if it is empty (None), and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The asynchronous function to be applied when the Option is empty.</param>
        /// <returns>A task representing the new Option resulting from the function.</returns>
        public async Task<Option<T>> OnNoneAsync(Func<Task<Option<T>>> fn)
        {
            var option = await optionTask;
            return option.IsNone ? await fn() : option;
        }

        /// <summary>
        /// Asynchronously applies the specified function to the Option regardless of whether it has a value or is empty, and returns the result as a new Option.
        /// The source task is not awaited, so its result and any exception it throws are ignored.
        /// </summary>
        /// <param name="fn">The asynchronous function to be applied.</param>
        /// <returns>A task representing the new Option resulting from the function.</returns>
        public Task<Option<T>> OnAnyAsync(Func<Task<Option<T>>> fn) => fn();

        /// <summary>
        /// Asynchronously applies the specified function to the Option regardless of whether it has a value or is empty, and returns the result as a new Option.
        /// </summary>
        /// <param name="fn">The function to be applied.</param>
        /// <returns>A task representing the new Option resulting from the function.</returns>
        public async Task<Option<T>> OnAnyAsync(Func<Option<T>, Option<T>> fn)
        {
            var option = await optionTask;
            return fn(option);
        }

        /// <summary>
        /// Asynchronously applies the specified function to the value of the Option if it has a value (Some), and returns the result as a new Option.
        /// </summary>
        /// <typeparam name="TY">The generic type of the resulting Option.</typeparam>
        /// <param name="fn">The function to be applied to the Option's value.</param>
        /// <returns>A task representing the new Option containing the result of the function.</returns>
        public async Task<Option<TY>> MapAsync<TY>(Func<T, TY?> fn)
        {
            var option = await optionTask;
            return option.HasValue ? Option.From(fn(option.Value)) : Option.None<TY>();
        }
    }
}
