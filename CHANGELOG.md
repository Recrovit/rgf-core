# Release History

## [10.4.0] - Unreleased

### Added

- Core now registers RGF services and the capabilities endpoint through `AddRGF()` without AI runtime dependencies. Applications can enable Recroby with `AddRGFWithRecroby()` from the `Recrovit.RecroGridFramework.AI.Recroby` package.
- The new `GET /api/rgf/capabilities` endpoint reports whether Recroby is enabled and whether the Blazor filter editor can show the **Ignore case** checkbox for `Like` and `NotLike` conditions.
- `AddRGF` supports local ASP.NET Identity in existing MVC hosts through the optional `useLegacyAspNetIdentity` flag, which defaults to `false`.

### Changed

#### Applications

- **Breaking:** In `AddRGF` calls, rename the named argument `singleUserMode` to `allowSingleUserModeFromConfiguration`. The release package now disables single-user mode by default. To retain it, call `AddRGF(allowSingleUserModeFromConfiguration: true)` and set `Recrovit:RecroSec:SingleUserMode=true`.

### Deprecated

- `RgfCore<TEntity>` remains available but now triggers a compiler warning. New Entity classes should inherit from `RgBase<TEntity>` in the `RecroGrid` package.
