using Ephany.Framework.Sdk.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Ephany.Framework.Sdk
{
    /// <summary>
    /// Where a resource is served.
    /// </summary>
    internal enum RouteScope
    {
        /// <summary>Under the workspace, with the deprecated top-level route as a read-only fallback.</summary>
        Content,

        /// <summary>Under the workspace only.</summary>
        Workspace,

        /// <summary>At the top level; it belongs to no workspace.</summary>
        Server
    }

    /// <summary>
    /// One kind of record on the API, such as projects: reading and deleting.
    /// </summary>
    public class Resource<T> where T : class
    {
        private readonly string _route;
        private readonly RouteScope _scope;

        private protected EphanyClient Client { get; }

        internal Resource(EphanyClient client, string route, RouteScope scope = RouteScope.Content)
        {
            Client = client;
            _route = route;
            _scope = scope;
        }

        private protected string ReadRoute(string path = "") => Client.Route(_route + path, _scope, write: false);

        private protected string WriteRoute(string path = "") => Client.Route(_route + path, _scope, write: true);

        /// <summary>
        /// Gets one page of records.
        /// </summary>
        /// <param name="page">The page number, from 1.</param>
        /// <param name="pageSize">Records per page, at most <see cref="EphanyClient.MaxPageSize"/>.</param>
        /// <param name="query">What to search for, filter by and sort by; null for everything.</param>
        /// <param name="ct">Cancels the request.</param>
        public Task<PagedResult<T>> GetPageAsync(int page = 1, int pageSize = 20, ListQuery? query = null, CancellationToken ct = default) =>
            Client.GetPageAsync<T>(ReadRoute(), query, page, pageSize, ct);

        /// <summary>
        /// Gets every record that matches, page by page.
        /// </summary>
        public Task<List<T>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default) =>
            Client.GetAllPagesAsync<T>(ReadRoute(), query, ct);

        /// <summary>
        /// Gets one record by its database id.
        /// </summary>
        public Task<T> GetAsync(int id, CancellationToken ct = default) =>
            Client.SendAsync<T>(HttpMethod.Get, ReadRoute($"{id}/"), null, ct);

        /// <summary>
        /// Permanently deletes a record, and whatever the server deletes with it (a project's snapshots,
        /// for example).
        /// </summary>
        public Task DeleteAsync(int id, CancellationToken ct = default) =>
            Client.SendAsync(HttpMethod.Delete, WriteRoute($"{id}/"), null, ct);

        /// <summary>
        /// Replaces one file field of a record, or clears it when <paramref name="file"/> is null.
        /// </summary>
        private protected Task<T> SetFileAsync(int id, string field, FileUpload? file, CancellationToken ct)
        {
            var route = WriteRoute($"{id}/");
            return Client.SendAsync<T>(EphanyClient.Patch, route,
                file == null
                    ? EphanyClient.Json(new Dictionary<string, object?> { [field] = null })
                    : EphanyClient.Multipart(field, file), ct);
        }
    }

    /// <summary>
    /// One kind of record on the API, such as projects: reading, creating, updating and deleting.
    /// </summary>
    public class Resource<T, TInput> : Resource<T> where T : class where TInput : ResourceInput
    {
        internal Resource(EphanyClient client, string route, RouteScope scope = RouteScope.Content) : base(client, route, scope) { }

        /// <summary>
        /// Creates a record and returns it as the server stored it.
        /// </summary>
        public Task<T> CreateAsync(TInput input, CancellationToken ct = default)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            return Client.SendAsync<T>(HttpMethod.Post, WriteRoute(), EphanyClient.Json(input), ct);
        }

        /// <summary>
        /// Changes the properties assigned on <paramref name="input"/>, leaves the rest, and returns the
        /// record as the server stored it.
        /// </summary>
        public Task<T> UpdateAsync(int id, TInput input, CancellationToken ct = default)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            return Client.SendAsync<T>(EphanyClient.Patch, WriteRoute($"{id}/"), EphanyClient.Json(input), ct);
        }
    }

    /// <summary>
    /// The catalog.
    /// </summary>
    public class AssetResource : Resource<Asset, AssetInput>
    {
        internal AssetResource(EphanyClient client) : base(client, "assets/") { }

        /// <summary>
        /// Gets where an asset is installed across every project, and what replacing it would cost.
        /// </summary>
        public Task<AssetSummary> GetSummaryAsync(int id, CancellationToken ct = default) =>
            Client.SendAsync<AssetSummary>(HttpMethod.Get, ReadRoute($"{id}/summary/"), null, ct);

        /// <summary>
        /// Gets every category in one request. <see cref="Category.Description"/> is not filled in.
        /// </summary>
        public Task<List<Category>> GetCategoriesAsync(CancellationToken ct = default) =>
            Client.SendAsync<List<Category>>(HttpMethod.Get, ReadRoute("all_categories/"), null, ct);

        /// <summary>
        /// Gets every manufacturer in one request.
        /// </summary>
        public Task<List<Manufacturer>> GetManufacturersAsync(CancellationToken ct = default) =>
            Client.SendAsync<List<Manufacturer>>(HttpMethod.Get, ReadRoute("all_manufacturers/"), null, ct);

        /// <summary>
        /// Replaces an asset's catalog image, or removes it when <paramref name="image"/> is null.
        /// </summary>
        public Task<Asset> SetCatalogImageAsync(int id, FileUpload? image, CancellationToken ct = default) =>
            SetFileAsync(id, "catalog_img", image, ct);
    }

    /// <summary>
    /// The companies that make assets.
    /// </summary>
    public class ManufacturerResource : Resource<Manufacturer, ManufacturerInput>
    {
        internal ManufacturerResource(EphanyClient client) : base(client, "manufacturers/") { }

        /// <summary>
        /// Gets an unused <see cref="ManufacturerInput.Code"/> based on a manufacturer's name. It is not
        /// reserved, so creating the manufacturer can still fail if someone takes it first. Needs
        /// Framework 0.5.0.
        /// </summary>
        public async Task<string> SuggestCodeAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A name is required.", nameof(name));
            var suggestion = await Client.SendAsync<SuggestedCode>(HttpMethod.Get,
                ReadRoute($"suggest_code/?name={Uri.EscapeDataString(name)}"), null, ct).ConfigureAwait(false);
            return suggestion.Code;
        }

        /// <summary>
        /// Gets what changing a manufacturer's <see cref="ManufacturerInput.Code"/> would do to its assets'
        /// Type IDs, without changing anything. To do it, update the manufacturer with
        /// <see cref="ManufacturerInput.UpdateTypeIds"/>. Needs Framework 0.5.0.
        /// </summary>
        public Task<TypeIdChanges> GetTypeIdChangesAsync(int id, string newCode, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(newCode)) throw new ArgumentException("A code is required.", nameof(newCode));
            return Client.SendAsync<TypeIdChanges>(HttpMethod.Get,
                ReadRoute($"{id}/type_id_changes/?new_code={Uri.EscapeDataString(newCode)}"), null, ct);
        }

        private class SuggestedCode
        {
            [JsonProperty("code")]
            public string Code { get; set; } = "";
        }

        /// <summary>
        /// Replaces a manufacturer's logo, or removes it when <paramref name="image"/> is null.
        /// </summary>
        public Task<Manufacturer> SetLogoAsync(int id, FileUpload? image, CancellationToken ct = default) =>
            SetFileAsync(id, "logo", image, ct);
    }

    /// <summary>
    /// Files that assets can have attached. Attach one with <see cref="AssetInput.FileIds"/>.
    /// </summary>
    public class AssetFileResource : Resource<AssetFile>
    {
        internal AssetFileResource(EphanyClient client) : base(client, "files/") { }

        /// <summary>
        /// Uploads a file.
        /// </summary>
        public Task<AssetFile> UploadAsync(FileUpload file, AssetFileCategory category, CancellationToken ct = default)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));
            var route = WriteRoute();
            return Client.SendAsync<AssetFile>(HttpMethod.Post, route, EphanyClient.Multipart("file", file, ("category", Code(category))), ct);
        }

        /// <summary>
        /// Replaces a file's content, keeping its id and category.
        /// </summary>
        public Task<AssetFile> ReplaceAsync(int id, FileUpload file, CancellationToken ct = default) =>
            SetFileAsync(id, "file", file ?? throw new ArgumentNullException(nameof(file)), ct);

        /// <summary>
        /// Changes what kind of file it is marked as.
        /// </summary>
        public Task<AssetFile> SetCategoryAsync(int id, AssetFileCategory category, CancellationToken ct = default) =>
            Client.SendAsync<AssetFile>(EphanyClient.Patch, WriteRoute($"{id}/"),
                EphanyClient.Json(new Dictionary<string, object?> { ["category"] = Code(category) }), ct);

        private static string Code(AssetFileCategory category) => category switch
        {
            AssetFileCategory.CutSheet => "PDS",
            AssetFileCategory.CadFile => "DWG",
            AssetFileCategory.RevitFamily => "RFA",
            AssetFileCategory.Other => "ETC",
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        };
    }

    /// <summary>
    /// The portfolio.
    /// </summary>
    public class ProjectResource : Resource<Project, ProjectInput>
    {
        internal ProjectResource(EphanyClient client) : base(client, "projects/") { }

        /// <summary>
        /// Creates a snapshot on a project, holding everything a prototype calls for.
        /// </summary>
        /// <param name="projectId">The project to add the snapshot to.</param>
        /// <param name="prototypeId">The standard to copy.</param>
        /// <param name="name">The new snapshot's name.</param>
        /// <param name="date">The date the snapshot represents. Only the date is sent.</param>
        /// <param name="includeOptional">False to leave out what the standard marks optional.</param>
        /// <param name="ct">Cancels the request.</param>
        public Task<InstantiateResult> InstantiateAsync(int projectId, int prototypeId, string name, DateTime date, bool includeOptional = true, CancellationToken ct = default) =>
            Client.SendAsync<InstantiateResult>(HttpMethod.Post, WriteRoute($"{projectId}/instantiate/"),
                EphanyClient.Json(new InstantiateInput { PrototypeId = prototypeId, Name = name, Date = date, IncludeOptional = includeOptional }), ct);

        /// <summary>
        /// Replaces a project's image, or removes it when <paramref name="image"/> is null.
        /// </summary>
        public Task<Project> SetPortfolioImageAsync(int id, FileUpload? image, CancellationToken ct = default) =>
            SetFileAsync(id, "portfolio_img", image, ct);

        private class InstantiateInput : ResourceInput
        {
            public int PrototypeId { set => Set("prototype", value); }
            public string Name { set => Set("name", value); }
            public DateTime Date { set => SetDate("date", value); }
            public bool IncludeOptional { set => Set("include_optional", value); }
        }
    }

    /// <summary>
    /// Projects' states at points in time.
    /// </summary>
    public class SnapshotResource : Resource<Snapshot, SnapshotInput>
    {
        internal SnapshotResource(EphanyClient client) : base(client, "snapshots/") { }

        /// <summary>
        /// Compares a snapshot with the standard it was built to. Returns null if it names no standard,
        /// so there is nothing to compare it with.
        /// </summary>
        public async Task<SnapshotDrift?> GetDriftAsync(int id, CancellationToken ct = default)
        {
            try
            {
                return await Client.SendAsync<SnapshotDrift>(HttpMethod.Get, ReadRoute($"{id}/drift/"), null, ct);
            }
            catch (EphanyApiException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Who belongs to the configured workspace. Requires a user token. Only an admin sees or changes
    /// other members.
    /// </summary>
    public class MemberResource : Resource<Member>
    {
        internal MemberResource(EphanyClient client) : base(client, "members/", RouteScope.Workspace) { }

        /// <summary>
        /// Adds an existing user, found by username, in one of the <see cref="WorkspaceRole"/> roles.
        /// </summary>
        public Task<Member> AddByUsernameAsync(string username, string role = WorkspaceRole.Viewer, CancellationToken ct = default) =>
            AddAsync("username", username, role, ct);

        /// <summary>
        /// Adds an existing user, found by email address, in one of the <see cref="WorkspaceRole"/> roles.
        /// </summary>
        public Task<Member> AddByEmailAsync(string email, string role = WorkspaceRole.Viewer, CancellationToken ct = default) =>
            AddAsync("email", email, role, ct);

        /// <summary>
        /// Changes a member's role. The id is the membership's, not the user's.
        /// </summary>
        public Task<Member> SetRoleAsync(int id, string role, CancellationToken ct = default) =>
            Client.SendAsync<Member>(EphanyClient.Patch, WriteRoute($"{id}/"),
                EphanyClient.Json(new Dictionary<string, object?> { ["role"] = role }), ct);

        private Task<Member> AddAsync(string field, string value, string role, CancellationToken ct) =>
            Client.SendAsync<Member>(HttpMethod.Post, WriteRoute(),
                EphanyClient.Json(new Dictionary<string, object?> { [field] = value, ["role"] = role }), ct);
    }
}
