# Ephany .NET SDK

The official .NET client for interacting with the **Ephany Framework**. This SDK provides a strongly-typed wrapper around the Ephany REST API, making it easy to integrate asset management into Revit plugins, Rhino/Grasshopper tools, and standalone .NET applications.

**Backend API Repository:** [TripleZeroLabs/Ephany-Framework](https://github.com/TripleZeroLabs/Ephany-Framework)

## Features
* **Hybrid Authentication:** Seamless support for both Machine-to-Machine (API Key) and User-Interactive (Auth Token) workflows.
* **Asset Browsing:** Search, filter, and paginate through your asset library.
* **The Whole API:** Read and write the catalog, projects, snapshots, standards, vendors, workspace members and users.
* **Type Safety:** Full C# models for every resource.
* **Multi-Targeting:** Compatible with .NET Framework 4.8 (legacy Revit versions) and .NET Framework 8 (for Revit 2025 and up).

## Installation
*Currently in v0.4.0. See the [changelog](https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/blob/master/CHANGELOG.md).*

| SDK | Ephany Framework |
| --- | --- |
| 0.4.x | 0.2.0 and later, tested with 0.5.0. Manufacturer IDs need 0.5.0 |
| 0.2.x, 0.3.x | 0.2.0 and later, tested with 0.4.0 |
| 0.1.0 | Before 0.2.0. On later servers it only sees the Open Ephany workspace |

Install it from [nuget.org](https://www.nuget.org/packages/Ephany.Framework.Sdk):

```
dotnet add package Ephany.Framework.Sdk
```

In Visual Studio, use **Manage NuGet Packages** and search for `Ephany.Framework.Sdk`. Either way,
`Newtonsoft.Json` is installed with it.

## Getting Started

### 1. Authentication
The `EphanyClient` supports two modes of authentication depending on your use case.

The base URL is the root address of your API and is used exactly as given, with or without a
trailing slash. Include a path only if your server has one. Ephany Framework releases before 0.4.0
serve the API under `/api`, so they need `http://127.0.0.1:8000/api`.

#### A. Machine Authentication (API Key)
Use this for scripts, console apps, or background services that run without a user interface.
* **Header Sent:** `X-Api-Key: <your-key>`

```csharp
using Ephany.Framework.Sdk;

// 1. Configure the client with your Base URL and API Key
var opts = new EphanyClientOptions(
    "http://127.0.0.1:8000",        // Your API Base URL
    "your-machine-api-key",         // Your API Key
    EphanyClientOptions.AuthScheme.ApiKey // Explicitly set scheme
)
{
    WorkspaceSlug = "open-ephany"   // The workspace the key is assigned to
};

// 2. Instantiate the client
using (var client = new EphanyClient(opts))
{
    // Ready to make requests
}
```

#### B. User Authentication (Login Token)
Use this for desktop plugins (Revit, AutoCAD, Rhino, etc.) where a user logs in with their credentials.
* **Header Sent:** `Authorization: Token <user-token>`

```csharp
using Ephany.Framework.Sdk;

// Exchange the username and password from your login UI for a token
var login = await EphanyClient.LoginAsync("http://127.0.0.1:8000", username, password);
string userToken = login.Token;

var opts = new EphanyClientOptions(
    "http://127.0.0.1:8000",
    userToken,
    EphanyClientOptions.AuthScheme.UserToken // Sent as "Authorization: Token ..."
)
{
    WorkspaceSlug = "open-ephany" // Any workspace the user belongs to
};

using (var client = new EphanyClient(opts))
{
    // All requests are now authenticated as the logged-in user
}
```

### 2. Workspaces
Since Ephany Framework 0.2.0, every asset belongs to one workspace. Set `WorkspaceSlug` to choose
which one the client reads.

* **An API key** works only in the workspace it was created for
  (`python manage.py create_apikey "My Plugin" --workspace open-ephany`).
* **A user token** works in every workspace the user belongs to. List them to offer a choice:

```csharp
foreach (var workspace in await client.GetWorkspacesAsync())
{
    Console.WriteLine($"{workspace.Name} ({workspace.Slug}): {workspace.Role}");
}
```

Without `WorkspaceSlug` the client uses the Framework's old top-level routes. Those are deprecated,
show Open Ephany only, and will be removed.

To find out which release a server runs, call `GetServerVersionAsync()`. It returns `null` for a
server older than 0.2.0.

### 3. Usage Example: Browsing Assets

```csharp
public async Task LoadFurnitureAsync()
{
    // Setup Client
    var opts = new EphanyClientOptions("http://localhost:8000", "my-key", EphanyClientOptions.AuthScheme.ApiKey)
    {
        WorkspaceSlug = "open-ephany"
    };
    using (var client = new EphanyClient(opts))
    {
        // 1. Search for items
        var results = await client.SearchAssetsAsync("Chair", page: 1, pageSize: 20);
        
        Console.WriteLine($"Found {results.TotalCount} chairs.");

        foreach (var asset in results.Items)
        {
            Console.WriteLine($" - {asset.Name} ({asset.Manufacturer.Name})");
        }

        // 2. Pagination
        if (!string.IsNullOrEmpty(results.NextPageUrl))
        {
            // Load next page logic...
        }
    }
}
```

### 4. Every Other Resource
Each kind of record is a property of the client: `Assets`, `Categories`, `Manufacturers`,
`Attributes`, `AttributeChoices`, `Files`, `Vendors`, `VendorProducts`, `Prototypes`,
`PrototypeItems`, `Sites`, `Projects`, `Snapshots`, `Instances`, `Members` and `Users`. They share the
same methods:

| Method | Does |
| --- | --- |
| `GetPageAsync(page, pageSize, query)` | One page |
| `GetAllAsync(query)` | Everything that matches |
| `GetAsync(id)` | One record |
| `CreateAsync(input)` | Creates a record |
| `UpdateAsync(id, input)` | Changes the properties you assigned, and no others |
| `DeleteAsync(id)` | Deletes permanently |

```csharp
// Search, filter and sort. The server's /docs/ page lists what each resource supports.
var live = await client.Projects.GetAllAsync(
    new ListQuery { Search = "store", Ordering = "-go_live_date" }.Where("status", ProjectStatus.Green));

var project = await client.Projects.CreateAsync(new ProjectInput { JobId = "J-100", Name = "New store" });

// Only the city changes. Assigning null clears a value; leaving it out keeps it.
await client.Projects.UpdateAsync(project.Id, new ProjectInput { City = "Manila" });

// Copy a standard into the project, then compare the result with it
var made = await client.Projects.InstantiateAsync(project.Id, prototypeId, "Phase 1", DateTime.Today);
var drift = await client.Snapshots.GetDriftAsync(made.Snapshot.Id);

// Where an asset is installed, and what replacing it would cost
var summary = await client.Assets.GetSummaryAsync(assetId);

// A manufacturer needs an ID of up to 4 characters. Ask for an unused one
var code = await client.Manufacturers.SuggestCodeAsync("Aurora Systems");
var maker = await client.Manufacturers.CreateAsync(new ManufacturerInput { Name = "Aurora Systems", Code = code });

// Change the ID, and the prefix of its assets' Type IDs with it
await client.Manufacturers.UpdateAsync(maker.Id, new ManufacturerInput { Code = "ARS", UpdateTypeIds = true });
```

**Measurements.** The API converts them to the user's units, given in `asset.DisplayUnits`. Say which
units you are writing in with `InputUnits`:

```csharp
await client.Assets.UpdateAsync(assetId, new AssetInput
{
    OverallHeight = 6.5,
    InputUnits = new Dictionary<string, string> { ["length"] = "ft" }
});
```

**Files.** Upload one, then attach it. `FileIds` replaces the whole list, so include the files to keep:

```csharp
var family = await client.Files.UploadAsync(FileUpload.FromPath(@"C:\Families\Rack.rfa"), AssetFileCategory.RevitFamily);
await client.Assets.UpdateAsync(asset.Id, new AssetInput
{
    FileIds = asset.Files.Select(f => f.Id).Append(family.Id).ToList()
});
```

**What each credential can do.** Writing content requires `WorkspaceSlug`, and an API key or an
Editor's or Admin's user token. `Members`, `Users` and the workspace methods require a user token.

### 5. Errors

| Exception | Means |
| --- | --- |
| `UnauthorizedAccessException` | The credential was refused, or its role does not allow this |
| `EphanyApiException` | The API answered with another error. `StatusCode` is 400 for rejected values and 404 for a missing record; the message says which field and why |
| `InvalidOperationException` | `WorkspaceSlug` is not set and the call needs it |

## Running the sample console app

You need a running Ephany Framework and an API key from it.

1. In your **Ephany Framework** folder, create a key. It works only in the workspace you name:

   ```
   python manage.py create_apikey "SDK sample" --workspace open-ephany
   ```

   On a hosted server, ask an administrator to add one in the admin, under **API clients**.

2. Save the key as a Windows user environment variable named `EPHANY_API_KEY`, then restart
   Visual Studio.

3. Run `Ephany.Framework.Sdk.Console`. It uses `http://127.0.0.1:8000` and the `open-ephany`
   workspace. To change either, edit `launchSettings.json`.

**Never put a key in `launchSettings.json` or any other committed file.** If one is ever
published, deactivate it in the admin; deleting it from the file is not enough.

## License
This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.