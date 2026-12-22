# 🚀 Functional.Toolkit.OptionType

[![Build](https://github.com/ricardotondello/Functional.Toolkit.OptionType/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/ricardotondello/Functional.Toolkit.OptionType/actions/workflows/dotnet.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.Toolkit.OptionType&metric=alert_status)](https://sonarcloud.io/dashboard?id=ricardotondello_Functional.Toolkit.OptionType)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.Toolkit.OptionType&metric=coverage)](https://sonarcloud.io/component_measures?id=ricardotondello_Functional.Toolkit.OptionType&metric=coverage)
[![NuGet latest version](https://badgen.net/nuget/v/Functional.Toolkit.OptionType/latest)](https://nuget.org/packages/Functional.Toolkit.OptionType)
[![NuGet downloads](https://img.shields.io/nuget/dt/Functional.Toolkit.OptionType)](https://www.nuget.org/packages/Functional.Toolkit.OptionType)

Functional.Toolkit.OptionType is a lightweight library that provides an implementation of the Option type in C#.
An `Option<T>` represents a value that may or may not be present: it is either Some, with a value, or None.
This reduces the number of null checks in your code and makes a missing value explicit.

## Installation 🚀

```shell
dotnet add package Functional.Toolkit.OptionType
```

## Usage 🛠️

```csharp
using Functional.Toolkit.OptionType;
```

### Create an Option

```csharp
public record Customer(string Name);
```

```csharp
var some = Option.Some(new Customer("Ann"));
var none = Option.None<Customer>();

// None when the value is null, Some otherwise
var maybe = Option.From(FindCustomer("Bob"));

// Values are also converted implicitly
Option<int> number = 42;
```

### Read the value

```csharp
if (some.HasValue)
{
    Console.WriteLine(some.Value.Name); // Value throws InvalidOperationException when the Option is None
}

// Only for value types
var emptyNumber = Option.None<int>();
int? orNull = emptyNumber.ValueOrNull();       // null
int? orDefault = emptyNumber.ValueOrDefault(); // 0
int? orFallback = emptyNumber.ValueOr(10);     // 10
```

### React to an Option

The `When` methods execute an action and return the original Option:

```csharp
maybe
    .WhenSome(customer => Console.WriteLine($"Found {customer.Name}"))
    .WhenNone(() => Console.WriteLine("Not found"))
    .WhenAny(option => Console.WriteLine($"Has a value? {option.HasValue}"));
```

### Transform and chain

`Map` converts the value. The `On` methods continue with the Option returned by the function:

```csharp
Option<int> nameLength = maybe.Map(customer => customer.Name.Length);

var customerOrGuest = maybe.OnNone(() => Option.Some(new Customer("Guest")));
```

### Async

The `Async` methods work on a `Task<Option<T>>`, so you await only once:

```csharp
var result = await GetCustomerAsync("Ann")
    .WhenSomeAsync(customer => SendEmailAsync(customer))
    .WhenNoneAsync(() => LogMissingAsync())
    .WhenAnyAsync(option => Console.WriteLine($"Has a value? {option.HasValue}"));
```

### Available methods

| | `Option<T>` | `Task<Option<T>>` |
|---|---|---|
| Read the value | `ValueOrNull`, `ValueOrDefault`, `ValueOr` | |
| Execute an action | `WhenSome`, `WhenNone`, `WhenAny` | `WhenSomeAsync`, `WhenNoneAsync`, `WhenAnyAsync` |
| Continue with another Option | `OnSome`, `OnNone`, `OnAny` | `OnSomeAsync`, `OnNoneAsync`, `OnAnyAsync` |
| Convert the value | `Map` | `MapAsync` |

`WhenSome`, `WhenNone`, `OnSome` and `OnNone` also accept async delegates.

> `OnAnyAsync(() => ...)` does not await the source task. Use `OnAnyAsync(option => ...)` when the first operation must finish before the next one starts.

## Compatibility 🧩

The package targets .NET Standard 2.1, so it works with .NET Core 3.0 and later, including all current .NET versions. It has no runtime dependencies.

The extension methods are written with the C# 14 `extension` block syntax. The compiler still emits regular extension methods, so you can call them from projects that use an older C# version. Only building this repository requires the .NET 10 SDK or later.

## Contributing

Contributions are welcome! If you find a bug or have a feature request, please open an issue on GitHub.
If you would like to contribute code, please fork the repository and submit a pull request.

## License

Functional.Toolkit.OptionType is licensed under the MIT License. 
See [LICENSE](https://github.com/ricardotondello/Functional.Toolkit.OptionType/blob/main/LICENSE) for more information.

## Support

<a href="https://www.buymeacoffee.com/ricardotondello" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>
