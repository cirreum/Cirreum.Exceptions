# Cirreum.Exceptions

[![NuGet Version](https://img.shields.io/nuget/v/Cirreum.Exceptions.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Exceptions/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Cirreum.Exceptions.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Exceptions/)
[![License](https://img.shields.io/badge/license-MIT-F2F2F2?style=flat-square&labelColor=1F1F1F)](https://github.com/cirreum/Cirreum.Exceptions/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-003D8F?style=flat-square&labelColor=1F1F1F)](https://dotnet.microsoft.com/)

**Application exception types for the Cirreum Framework**

## Overview

**Cirreum.Exceptions** provides the application exceptions used across the Cirreum Framework, and the problem-details model that carries an error from a server to its client.

It is part of the **Base layer**. Its only dependency is `Cirreum.Result`.

## Exception Types

A Cirreum server turns each exception into a problem-details response with this status:

| Exception | Status | Use it when |
|-----------|:------:|-------------|
| `BadRequestException` | 400 | The request is malformed or cannot be processed |
| `UnauthenticatedAccessException` | 401 | The caller is not signed in |
| `ForbiddenAccessException` | 403 | The caller is signed in but not allowed |
| `NotFoundException` | 404 | An item does not exist |
| `ConflictException` | 409 | The request conflicts with the current state |
| `AlreadyExistsException` | 409 | An item with the same identity already exists |
| `ConcurrencyException` | 412 | The item changed since it was read |
| `BatchOperationException` | its `StatusCode` | A batch operation failed |

`ApiException` is the client side: it carries the `ExceptionModel` that an API returned.

## Installation

```bash
dotnet add package Cirreum.Exceptions
```

## Usage

### Returning a failure

Operation handlers return a failed `Result` rather than throwing:

```csharp
using Cirreum.Exceptions;

if (order is null) {
    return new NotFoundException(orderId);
}

if (order.IsShipped) {
    return new ConflictException("The order has already shipped.");
}
```

### Keeping the cause

Pass the original exception when converting one, so logs keep it:

```csharp
catch (DbException ex) {
    return new ConflictException("The customer still has orders.", ex);
}
```

### Not found

`NotFoundException` takes the keys that were looked up. They form the message, and they survive when a `Result` carrying the exception is serialized:

```csharp
new NotFoundException(orderId);            // Item 7 was not found.
new NotFoundException(customerId, orderId); // Items (3 and 7) were not found.
```

### Problem details

`ExceptionModel` is an RFC 9457 problem-details document with a list of failures:

```csharp
var model = new ExceptionModel {
    Title = "Unprocessable Entity",
    Status = 422,
    Detail = "Validation failed",
    Failures = [
        new FailureModel {
            PropertyName = "Email",
            ErrorMessage = "Email address is not valid",
            ErrorCode = "EmailValidator",
            AttemptedValue = "not-an-email"
        }
    ]
};
```

Members the model does not define are kept in `Extensions` as `JsonElement` values.

### Fatal exceptions

`IsFatal` identifies exceptions that should not be handled:

```csharp
try {
    // ...
} catch (Exception ex) when (!ex.IsFatal()) {
    logger.LogError(ex, "Operation failed");
}
```

## Native AOT

The package is marked AOT-compatible. To serialize `ExceptionModel` in an AOT application, include it in a `JsonSerializerContext`.
## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

**Cirreum Foundation Framework**
*Layered simplicity for modern .NET*
