# Ephany .NET SDK

The official .NET client for interacting with the **Ephany Framework**. This SDK provides a strongly-typed wrapper around the Ephany REST API, making it easy to integrate asset management into Revit plugins, Rhino/Grasshopper tools, and standalone .NET applications.

**Backend API Repository:** [TripleZeroLabs/Ephany-Framework](https://github.com/TripleZeroLabs/Ephany-Framework)

## Features
* **Hybrid Authentication:** Seamless support for both Machine-to-Machine (API Key) and User-Interactive (Auth Token) workflows.
* **Asset Browsing:** Search, filter, and paginate through your asset library.
* **Type Safety:** Full C# models for Assets, Files, Manufacturers, and Categories.
* **Multi-Targeting:** Compatible with .NET Framework 4.8 (legacy Revit versions) and .NET Framework 8 (for Revit 2025 and up).

## Installation
*Currently in v0.2.0. See the [changelog](https://github.com/TripleZeroLabs/Ephany-SDK-CSharp/blob/master/CHANGELOG.md).*

| SDK | Ephany Framework |
| --- | --- |
| 0.2.x | 0.2.0 and later, tested with 0.4.0 |
| 0.1.0 | Before 0.2.0. On later servers it only sees the Open Ephany workspace |

1.  Download the latest release from the Releases Page.
2.  Add a reference to `Ephany.Framework.Sdk.dll` in your Visual Studio project.
3.  Ensure you have `Newtonsoft.Json` installed via NuGet.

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

// Assume you retrieved this token via your login UI
string userToken = "a1b2c3d4e5f6..."; 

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

## License
This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.