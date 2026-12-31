# Baubit.Traceability

[![CircleCI](https://dl.circleci.com/status-badge/img/circleci/TpM4QUH8Djox7cjDaNpup5/2zTgJzKbD2m3nXCf5LKvqS/tree/master.svg?style=svg)](https://dl.circleci.com/status-badge/redirect/circleci/TpM4QUH8Djox7cjDaNpup5/2zTgJzKbD2m3nXCf5LKvqS/tree/master)
[![codecov](https://codecov.io/gh/pnagoorkar/Baubit.Traceability/branch/master/graph/badge.svg)](https://codecov.io/gh/pnagoorkar/Baubit.Traceability)<br/>
[![NuGet](https://img.shields.io/nuget/v/Baubit.Traceability.svg)](https://www.nuget.org/packages/Baubit.Traceability/)
[![NuGet](https://img.shields.io/nuget/dt/Baubit.Traceability.svg)](https://www.nuget.org/packages/Baubit.Traceability) <br/>
![.NET Standard 2.0](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?logo=dotnet&logoColor=white)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)<br/>
[![Known Vulnerabilities](https://snyk.io/test/github/pnagoorkar/Baubit.Traceability/badge.svg)](https://snyk.io/test/github/pnagoorkar/Baubit.Traceability)

**Failures as values, with the story attached.** `Result` and `Result<T>` are C# unions: an operation either `Succeeded` or `Failed`, and every step can record why.

- Exhaustive `switch`: the compiler knows there are exactly two cases
- `Bind` chains that stop at the first failure and keep the trail
- Typed errors with causes, metadata and timestamps
- Zero dependencies, .NET Standard 2.0

```bash
dotnet add package Baubit.Traceability
```

```csharp
using Baubit.Traceability;

Result<int> ParsePort(string text) =>
    Result.Try(() => int.Parse(text))
          .Bind(port => port is > 0 and <= 65535
              ? Result.Ok(port).WithSuccess(new DefaultSuccess("Port accepted"))
              : Result.Fail<int>($"Port {port} is out of range"));

string message = ParsePort("70000") switch
{
    Succeeded<int> ok => $"Listening on {ok.Value}",
    Failed failed     => failed.Reasons[0].Message,   // "Port 70000 is out of range"
};
```

Pattern matching on the cases needs C# 15: the default for `net11.0`, or `<LangVersion>15</LangVersion>` with the .NET 11 SDK. Everything else (`IsSuccess`, `Unwrap`, `Bind`, ...) works from older C# versions.

## Create

```csharp
using Baubit.Traceability;

int id = 7;

Result ok           = Result.Ok();
Result<int> number  = Result.Ok(42);
Result failed       = Result.Fail("Disk is full");             // or an IError, or many
Result<int> noValue = Result.Fail<int>("Disk is full");
Result guard        = Result.FailIf(id <= 0, "Id must be positive");
Result check        = Result.OkIf(id > 0, "Id must be positive");
Result<int> parsed  = Result.Try(() => int.Parse("abc"));      // exception becomes ExceptionalError
```

## Read

```csharp
using Baubit.Traceability;

Result<int> result = Result.Fail<int>("Not found");

bool failed = result.IsFailed;           // also IsSuccess
int orZero = result.ValueOrDefault;      // 0 when failed

foreach (IError error in result.Errors)  // also Successes, Reasons
    Console.WriteLine($"{error.CreationTime:O} {error.Message}");

if (result.IsSuccess)
    Console.WriteLine(result.Unwrap());  // Unwrap() throws InvalidOperationException when failed
```

## Chain

`Bind` runs the next step only on success and merges the reasons of both steps. It has synchronous and `Task` overloads.

```csharp
using Baubit.Traceability;

Result<string> receipt = await Validate(5)
    .Bind(() => Reserve(5))              // Result       -> Result<int>
    .Bind(orderId => Charge(orderId));   // Result<int>  -> Task<Result<string>>

Console.WriteLine(receipt);
// Result { IsSuccess = True, Reasons = [Stock reserved, Card charged] }

Result Validate(int quantity) => Result.FailIf(quantity <= 0, "Quantity must be positive");

Result<int> Reserve(int quantity) =>
    Result.Ok(1001).WithSuccess(new DefaultSuccess("Stock reserved"));

async Task<Result<string>> Charge(int orderId)
{
    await Task.Yield();
    return Result.Ok($"R-{orderId}").WithSuccess(new DefaultSuccess("Card charged"));
}
```

## Typed errors

Derive from `Error`, `Success` or `Reason` to make outcomes queryable instead of matching strings. `DefaultError`, `DefaultSuccess` and `ExceptionalError` cover the general cases.

```csharp
using Baubit.Traceability;
using Baubit.Traceability.Errors;
using System.Linq;

var cause = new DefaultError("Connection refused");
Result result = Result.Fail(new UserNotFound(7, cause));

var notFound = result.Errors.OfType<UserNotFound>().First();
Console.WriteLine(notFound.Metadata["UserId"]);  // 7
Console.WriteLine(notFound.Reasons[0].Message);  // Connection refused

public class UserNotFound : Error
{
    public UserNotFound(int userId, IError cause)
        : base(new List<IError> { cause },
               $"User {userId} was not found",
               new Dictionary<string, object> { ["UserId"] = userId })
    {
    }
}
```

## Cross exception boundaries

`Try` turns exceptions into failures. `ThrowIfFailed` turns failures into a `FailedOperationException` that carries the result, so no reasons are lost.

```csharp
using Baubit.Traceability;
using Baubit.Traceability.Exceptions;

try
{
    Result.Fail("Payment declined").ThrowIfFailed();   // also works on Task<Result>
}
catch (FailedOperationException ex)
{
    Console.WriteLine(ex.Result.Errors[0].Message);    // Payment declined
}
```

## Extensions

| Method | Effect |
|---|---|
| `ThrowIfFailed()` | Throws on failure, otherwise returns the result |
| `AddSuccessIfPassed(successes)` | Adds successes if succeeded |
| `AddReasonIfFailed(reasons)` | Adds reasons if failed |
| `AddErrorIfFailed(errors)` | Adds errors if failed |
| `UnwrapReasons()` | Returns reasons, expanding those carried by a caught `FailedOperationException` |
| `GetNonErrors()` | Same, without the errors |
| `disposables.Dispose()` | Disposes every item of an `IList<IDisposable>`; each exception becomes an error of the returned result |

## Good to know

- **The case decides the outcome, not the reasons.** `Result.Ok().WithError(error)` is still successful. Use `Result.Fail` to fail.
- **Results are mutable.** `With...` and `Add...` methods change the reasons in place, and copies of a result share them.
- **`Result` converts implicitly to `Result<T>`.** A successful one holds `default(T)`, so `return Result.Ok();` from a `Result<User>` method is a success with a `null` user.
- **`default(Result)` is failed** and has no reasons.

## Upgrading from FluentResults-based versions

This is a breaking change.

| Before | Now |
|---|---|
| `using FluentResults;` | `using Baubit.Traceability;` |
| `AError`, `AReason`, `ASuccess` | `Error`, `Reason`, `Success` |
| `new Error(message)`, `new Success(message)` | `new DefaultError(message)`, `new DefaultSuccess(message)` |
| `result.Value` | `result.Unwrap()` |
| `result.Errors.Add(error)` | `result.WithError(error)` |
| An added error fails the result | The outcome does not change |
| `Map(f)` | `Bind(x => Result.Ok(f(x)))` |
| `HasError<T>()` | `Errors.OfType<T>().Any()` |
| `CausedBy(cause)` | `new DefaultError(message, cause)` |

`Merge`, `WithMetadata` and FluentResults logging are not provided.

## Acknowledgments

[FluentResults](https://github.com/altmann/FluentResults) laid the foundations for the ideas Baubit.Traceability stands on: outcomes as values that carry their errors, successes and reasons. Thank you to [@altmann](https://github.com/altmann) and the contributors.

## Feedback

[Issues](https://github.com/pnagoorkar/Baubit.Traceability/issues) and pull requests are welcome. [MIT licensed](https://github.com/pnagoorkar/Baubit.Traceability/blob/master/LICENSE).
