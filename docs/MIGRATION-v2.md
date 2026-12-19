# Cirreum.Exceptions v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11 and `Cirreum.Result` 3. The exception types do not change.

## Breaking Changes — Find/Replace Table

| Changed | Replace with |
|---|---|
| `net8.0`, `net9.0`, `net10.0` | `net11.0`. Applications on an earlier version stay on 1.x. |
| `Cirreum.Result` 2.x | `Cirreum.Result` 3.x, which has its own `MIGRATION-v3.md`. |

## New Capabilities

None in this package. The constructors that keep the original exception shipped in 1.2.0.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Follow the `Cirreum.Result` v3 guide** if the application uses `Optional<T>` or tests a result
   with `is IResult`.

## What Didn't Change

- Every public type and member, and every message.
- The JSON shape of `ExceptionModel` and `FailureModel`.
- The `keys` state that `NotFoundException` carries through a serialized result.

## Downstream Package Impact

Every Cirreum package moves to `net11.0` with its own major and re-pins this one. No code change is
needed for it.
