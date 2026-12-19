# Changelog

All notable changes to **Cirreum.Exceptions** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Breaking

- Targets `net11.0` only. Applications on `net8.0`, `net9.0` or `net10.0` stay on 1.x. See
  [MIGRATION-v2.md](MIGRATION-v2.md).
- References `Cirreum.Result` 3.
## [1.2.0] - 2026-12-19

### Added

- `BadRequestException`, `ConcurrencyException`, `ConflictException`, `ForbiddenAccessException` and
  `UnauthenticatedAccessException` have a constructor that takes the original exception, so it is not
  lost when one exception is converted to another.

### Fixed

- `ApiException.Message` is the model's title when the API sent no detail. It was empty, or .NET's
  "Exception of type ... was thrown."
- `ExceptionModel.Failures` is empty when the API sends `"failures": null`. Reading
  `ApiException.Failures` threw.
- The README listed types that do not exist and the wrong status for `ConcurrencyException`.
## [1.1.1] - 2026-10-25

### Updated

- Updated NuGet packages.

## [1.1.0] - 2026-06-05

### Added

- `NotFoundException` now implements `Cirreum.IErrorState`, exposing its lookup
  keys as serializable `string`→`string` error state under a single `"keys"`
  entry. When a `Result` carrying a `NotFoundException` failure is serialized
  (e.g. by a distributed query cache), the keys survive the round-trip onto
  `SurrogateResultException.State` instead of being lost. Empty keys write
  nothing to the wire.
- Reference to `Cirreum.Result` `2.0.0` (Foundation/L0), which provides the
  `IErrorState` contract and the `Result` System.Text.Json converter.

## [1.0.4]

Baseline release. Prior history predates this changelog.
