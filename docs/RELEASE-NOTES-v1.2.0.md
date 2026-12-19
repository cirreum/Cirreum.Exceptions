# Cirreum.Exceptions 1.2.0 — Keep the Cause, Say What Went Wrong

## Why this release exists

Converting a database or storage error into an application exception lost the original, because most
of these types had nowhere to put it. And an API error without a detail gave a client nothing useful
to log or show.

## What's new

**Every conversion can keep its cause.** Five more exceptions accept the original one:

```csharp
catch (DbException ex) {
    return new ConflictException("The customer still has orders.", ex);
}
```

They are `BadRequestException`, `ConcurrencyException`, `ConflictException`,
`ForbiddenAccessException` and `UnauthenticatedAccessException`. `AlreadyExistsException` already did.

**`ApiException` always has a readable message.** It is the API's detail, then its title, then
"Unknown Error". A server that hides the detail of an unexpected error in production now gives the
client "An error occurred while processing your request." instead of an empty message.

**A null failure list is an empty one.** Some APIs send `"failures": null`; reading
`ApiException.Failures` no longer throws.

## Compatibility

No breaking changes. Code that compared `ApiException.Message` with an empty string will now see the
title. Targets net8.0, net9.0 and net10.0, unchanged.

## See also

- [CHANGELOG.md](CHANGELOG.md)
