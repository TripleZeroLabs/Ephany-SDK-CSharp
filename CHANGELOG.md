# Changelog

All notable changes to the Ephany .NET SDK. Versions follow MAJOR.MINOR.PATCH; while MAJOR is 0, a
breaking change bumps MINOR. Each release is tagged `v<version>`, matching `<Version>` in
`Ephany.Framework.Sdk.csproj`.

## [0.4.0] - 2026-12-28

Supports Ephany Framework 0.5.0.

### Added
- `Manufacturer.Code` and `ManufacturerInput.Code`, a manufacturer's ID: up to 4 characters, and
  unique in the workspace regardless of case. Older servers ignore it.
- `Manufacturers.SuggestCodeAsync`, which returns an unused ID based on a name.
- `ManufacturerInput.UpdateTypeIds`, to change the prefix of the manufacturer's Type IDs along with its
  `Code`, and `Manufacturers.GetTypeIdChangesAsync` to preview that.

**Framework 0.5.0 requires `Code` to create a manufacturer.** Code that creates one, with any version
of the SDK, must be updated to send it before the server is.

From Framework 0.5.0, an asset's `TypeId` is also unique regardless of case. Writing one that differs
from another asset's only by case throws `EphanyApiException`.

## [0.3.1] - 2026-12-28

The same code as 0.3.0, packaged for nuget.org.

### Added
- The DLLs are signed by Triple Zero Labs LLC.
- A package icon and search tags.

### Changed
- The README installs the SDK from nuget.org.

## [0.3.0] - 2026-12-28

Covers the rest of the Ephany Framework 0.4.0 API.

### Added
- Resources on `EphanyClient` for reading, creating, updating and deleting: `Assets`, `Categories`,
  `Manufacturers`, `Attributes`, `AttributeChoices`, `Files`, `Vendors`, `VendorProducts`,
  `Prototypes`, `PrototypeItems`, `Sites`, `Projects`, `Snapshots`, `Instances`, `Members`, `Users`.
- `ListQuery`, to search, filter and sort any list.
- `Assets.GetSummaryAsync`, `Assets.GetCategoriesAsync`, `Assets.GetManufacturersAsync`,
  `Projects.InstantiateAsync` and `Snapshots.GetDriftAsync`.
- File uploads: `Files.UploadAsync` and `ReplaceAsync`, `Assets.SetCatalogImageAsync`,
  `Manufacturers.SetLogoAsync` and `Projects.SetPortfolioImageAsync`.
- `EphanyClient.LoginAsync`, and `GetWorkspaceAsync`, `CreateWorkspaceAsync` and
  `RenameWorkspaceAsync`.
- `EphanyApiException`, with the status and the reason the API gave for each rejected field.

### Changed
- Error answers other than 401 and 403 throw `EphanyApiException`. It derives from `Exception`, which
  was thrown before, so existing `catch` blocks still work.
- `GetAllAssetsAsync` asks for 200 assets at a time instead of 50.

## [0.2.0] - 2026-12-28

Supports Ephany Framework 0.4.0. Works with 0.2.0 and later.

### Added
- `EphanyClientOptions.WorkspaceSlug`: reads assets from `/workspaces/{slug}/`, where the Framework
  has kept all content since 0.2.0.
- `EphanyClient.GetWorkspacesAsync()`: the workspaces the signed-in user belongs to, and their role.
- `EphanyClient.GetServerVersionAsync()`: the Framework release the server runs.
- `Asset.Components` and `Category.Description`, which the API already sent.
- The NuGet package includes the README and release notes.

### Changed
- The base URL is documented as the API's root, with no `/api`, as Framework 0.4.0 serves it. A base
  URL ending in `/api` still works, and is required for Framework releases before 0.4.0.
- A refused credential (401 or 403) throws `UnauthorizedAccessException` from every method that
  returns data, including `SearchAssetsAsync`, and the message includes the server's explanation.
- `SearchAssetsAsync` rejects a page or page size below 1, as `GetAssetPageAsync` does.

### Deprecated
- Leaving `WorkspaceSlug` unset. It uses the Framework's top-level routes, which show the Open Ephany
  workspace only and will be removed.

### Fixed
- `pageSize` had no effect: it was sent under a name the API ignores, so every page held 50 items.
  It now works, up to the API's limit of 200 (`EphanyClient.MaxPageSize`). Code that relied on
  getting 50 items without asking for them now gets the default of 20.

## [0.1.0] - 2026-01-06

Initial release.

[0.4.0]: https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/compare/v0.3.1...v0.4.0
[0.3.1]: https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/compare/v0.3.0...v0.3.1
[0.3.0]: https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/releases/tag/v0.1.0
