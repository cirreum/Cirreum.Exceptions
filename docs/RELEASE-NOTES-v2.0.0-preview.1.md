# Cirreum.Exceptions 2.0.0-preview.1 — Exceptions on .NET 11

The first preview of Cirreum.Exceptions 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net8.0` and `net9.0` are out of support. `net10.0` applications stay on 1.x,
which continues to be serviced.

**References `Cirreum.Result` 3.0.0-preview.1.** Results are C# unions there, so a failure can be
matched directly by its exception type:

```csharp
var message = result switch {
    Order order => $"Placed {order.Id}",
    NotFoundException => "That order no longer exists.",
    Exception error => error.Message,
};
```

The exception types are the same as in 1.2.0.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still
change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
