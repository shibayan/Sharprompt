# Sharprompt

[![Build](https://github.com/shibayan/Sharprompt/workflows/Build/badge.svg)](https://github.com/shibayan/Sharprompt/actions/workflows/build.yml)
[![Downloads](https://badgen.net/nuget/dt/Sharprompt)](https://www.nuget.org/packages/Sharprompt/)
[![NuGet](https://badgen.net/nuget/v/Sharprompt)](https://www.nuget.org/packages/Sharprompt/)
[![License](https://badgen.net/github/license/shibayan/Sharprompt)](https://github.com/shibayan/Sharprompt/blob/master/LICENSE)

Interactive command-line based application framework for C#

![sharprompt](https://user-images.githubusercontent.com/1356444/62227794-87506e00-b3f7-11e9-84ae-06c9a900448b.gif)

## Features

- Multi-platform support
- Supports the popular prompts (`Input` / `Password` / `Select` / etc)
- Supports model-based prompts
- Validation of input value
- Automatic generation of data source using Enum type
- Customizable symbols and color schema
- Unicode support (Multi-byte characters and Emoji😀🎉)

## Installation

```powershell
Install-Package Sharprompt
```

```sh
dotnet add package Sharprompt
```

## Quick start

```csharp
using Sharprompt;

// Simple input
var name = Prompt.Input<string>("What's your name?");
Console.WriteLine($"Hello, {name}!");

// Password input
var secret = Prompt.Password("Type new password", validators: new[] { Validators.Required(), Validators.MinLength(8) });
Console.WriteLine("Password OK");

// Confirmation
var answer = Prompt.Confirm("Are you ready?", defaultValue: true);
Console.WriteLine($"Your answer is {answer}");
```

## Examples

The project in the folder `samples/Sharprompt.Example` contains all the samples. Please check it.

```sh
dotnet run --project samples/Sharprompt.Example
```

For API selection, model constraints, cancellation, and common mistakes, see the [usage guide](https://shibayan.github.io/Sharprompt/usage-guide). See [automated testing](https://shibayan.github.io/Sharprompt/testing) for a complete example that runs without a terminal:

```sh
dotnet run --project samples/Sharprompt.Automation -f net10.0
```

The documentation is also available as [Markdown](https://shibayan.github.io/Sharprompt/usage-guide.md), with an [llms.txt index](https://shibayan.github.io/Sharprompt/llms.txt). Public API XML documentation is included in the NuGet package.

## Prompt types

### Input

Takes a generic type parameter and performs type conversion as appropriate.

```csharp
using Sharprompt;

var name = Prompt.Input<string>("What's your name?");
Console.WriteLine($"Hello, {name}!");

var number = Prompt.Input<int>("Enter any number");
Console.WriteLine($"Input = {number}");
```

When a default value is provided, pressing <kbd>Enter</kbd> with nothing typed accepts the default. Press <kbd>Tab</kbd> to insert the default value for editing, or <kbd>Backspace</kbd> to dismiss the default — the prompt then behaves as if no default value was provided, so an empty value can be submitted (subject to the usual required check for non-nullable types and any validators).

![input](https://user-images.githubusercontent.com/1356444/62228275-50c72300-b3f8-11e9-8d51-63892e8eeaaa.gif)

### Confirm

```csharp
using Sharprompt;

var answer = Prompt.Confirm("Are you ready?");
Console.WriteLine($"Your answer is {answer}");
```

![confirm](https://user-images.githubusercontent.com/1356444/62229064-e0210600-b3f9-11e9-8c52-b9c9257811c0.gif)

### Password

```csharp
using Sharprompt;

var secret = Prompt.Password("Type new password");
Console.WriteLine("Password OK");
```

![password](https://user-images.githubusercontent.com/1356444/62228952-9fc18800-b3f9-11e9-98ea-3aa52ee84e93.gif)

### Select

```csharp
using Sharprompt;

var city = Prompt.Select("Select your city", new[] { "Seattle", "London", "Tokyo" });
Console.WriteLine($"Hello, {city}!");
```

![select](https://user-images.githubusercontent.com/1356444/62228719-2de93e80-b3f9-11e9-8be5-f19e6ef58aeb.gif)

### MultiSelect (Checkbox)

```csharp
using Sharprompt;

var cities = Prompt.MultiSelect("Which cities would you like to visit?", new[] { "Seattle", "London", "Tokyo", "New York", "Singapore", "Shanghai" }, pageSize: 3);
Console.WriteLine($"You picked {string.Join(", ", cities)}");
```

![multiselect](https://user-images.githubusercontent.com/1356444/127033929-3278e39c-e260-4aed-9c3c-3cfd7d3f3549.gif)

### List

```csharp
using Sharprompt;

var value = Prompt.List<string>("Please add item(s)");
Console.WriteLine($"You picked {string.Join(", ", value)}");
```

![list](https://user-images.githubusercontent.com/1356444/127033968-cf70bd1b-bcd1-4c4f-bdbe-74aae52cdb86.gif)

### Bind (Model-based prompts)

Bind automatically generates a sequence of prompts from a model annotated with `[PromptBindable]`. The model can be a `class` or a `record` (`record class`) with a public parameterless constructor and settable properties (init-only properties are skipped with a `SHARP002` warning). Properties with `[Display(Order)]` are prompted first, in ascending order, followed by the rest in declaration order:

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Sharprompt;

var result = Prompt.Bind<MyFormModel>();

// Input model definition
[PromptBindable]
public class MyFormModel
{
    [Display(Name = "What's your name?")]
    [Required]
    public string Name { get; set; } = "";

    [Display(Name = "Type new password")]
    [DataType(DataType.Password)]
    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";

    [Display(Name = "Select your city")]
    [Required]
    [InlineItems("Seattle", "London", "Tokyo")]
    public string City { get; set; } = "";

    [Display(Name = "Select favorite fruit")]
    [MemberItems(nameof(Fruits))]
    public string Fruit { get; set; } = "";

    [Display(Name = "Are you ready?")]
    public bool? Ready { get; set; }

    public static IEnumerable<string> Fruits => new[] { "Apple", "Banana", "Orange" };
}
```

## Configuration

### Symbols

```csharp
using Sharprompt;

Prompt.Symbols.Prompt = new Symbol("🤔", "?");
Prompt.Symbols.Done = new Symbol("😎", "V");
Prompt.Symbols.Error = new Symbol("😱", ">>");

var name = Prompt.Input<string>("What's your name?");
Console.WriteLine($"Hello, {name}!");
```

### Color schema

```csharp
using Sharprompt;

Prompt.ColorSchema.Answer = ConsoleColor.DarkRed;
Prompt.ColorSchema.Select = ConsoleColor.DarkCyan;

var name = Prompt.Input<string>("What's your name?");
Console.WriteLine($"Hello, {name}!");
```

### Cancellation support

```csharp
using Sharprompt;

// Throw an exception when canceling with Ctrl-C
Prompt.ThrowExceptionOnCancel = true;

try
{
    var name = Prompt.Input<string>("What's your name?");
    Console.WriteLine($"Hello, {name}!");
}
catch (PromptCanceledException)
{
    Console.WriteLine("Prompt canceled");
}

// Cancel from code with a CancellationToken (throws OperationCanceledException)
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

var answer = Prompt.Confirm(options => options.Message = "Are you ready?", cts.Token);
```

## Validators

Sharprompt provides built-in validators that can be used with the `validators` parameter.

```csharp
using Sharprompt;

var secret = Prompt.Password("Type new password", validators: new[] { Validators.Required(), Validators.MinLength(8) });
```

| Validator | Description |
|-----------|-------------|
| `Validators.Required()` | Ensures the input is not empty |
| `Validators.MinLength(length)` | Ensures the input has at least the specified number of characters |
| `Validators.MaxLength(length)` | Ensures the input does not exceed the specified number of characters |
| `Validators.RegularExpression(pattern)` | Ensures the input matches the specified regular expression |

## Additional features

### Enum type support

```csharp
using Sharprompt;
using System.ComponentModel.DataAnnotations;

var value = Prompt.Select<MyEnum>("Select enum value");
Console.WriteLine($"You selected {value}");

public enum MyEnum
{
    [Display(Name = "First value")]
    First,
    [Display(Name = "Second value")]
    Second,
    [Display(Name = "Third value")]
    Third
}
```

### Unicode support

Sharprompt uses Unicode 17.0 data to estimate terminal column widths and to move the cursor or delete text by grapheme cluster.

```csharp
using Sharprompt;
using System.Text;

// Prefer UTF-8 as the output encoding
Console.OutputEncoding = Encoding.UTF8;

var name = Prompt.Input<string>("What's your name?");
Console.WriteLine($"Hello, {name}!");
```

![unicode support](https://user-images.githubusercontent.com/1356444/89803983-86a3f900-db6e-11ea-8fc8-5b6f9ef5644f.gif)

### Fluent interface support

```csharp
using Sharprompt;

using Sharprompt.Fluent;

// Use fluent interface
var city = Prompt.Select<string>(o => o.WithMessage("Select your city")
                                       .WithItems(new[] { "Seattle", "London", "Tokyo" })
                                       .WithDefaultValue("Seattle"));
```

## Supported platforms

- Windows
  - Command Prompt
  - PowerShell
  - Windows Terminal
- Linux (Ubuntu, etc)
  - Windows Terminal (WSL 2)
- macOS
  - Terminal.app

## Contributing

Please see [CONTRIBUTING.md](CONTRIBUTING.md) for local setup, validation commands, and pull request expectations.

## Security

Please see [SECURITY.md](SECURITY.md) for how to report vulnerabilities privately.

## License

This project is licensed under the [MIT License](https://github.com/shibayan/Sharprompt/blob/master/LICENSE)
