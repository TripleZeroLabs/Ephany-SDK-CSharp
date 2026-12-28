using Ephany.Framework.Sdk.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers; // Required for Authorization header
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ephany.Framework.Sdk
{
    /// <summary>
    /// The primary client for interacting with the Ephany Framework API.
    /// Supports both User Authentication (Token) and Machine Authentication (API Key).
    /// </summary>
    public class EphanyClient : IDisposable
    {
        /// <summary>
        /// The most items the API returns in one page. Larger page sizes are reduced to this.
        /// </summary>
        public const int MaxPageSize = 200;

        private readonly HttpClient _http;
        private readonly EphanyClientOptions _opts;

        /// <summary>
        /// Initializes a new instance of the <see cref="EphanyClient"/> class.
        /// </summary>
        /// <param name="opts">Configuration options including BaseUrl and the Auth Credential (Key or Token).</param>
        public EphanyClient(EphanyClientOptions opts)
        {
            _opts = opts ?? throw new ArgumentNullException(nameof(opts));

            if (string.IsNullOrWhiteSpace(opts.ApiKey))
            {
                throw new ArgumentException("Authentication credential (ApiKey or Token) is required.", nameof(opts.ApiKey));
            }

            var baseUriStr = opts.BaseUrl.EndsWith("/") ? opts.BaseUrl : opts.BaseUrl + "/";

            _http = new HttpClient
            {
                BaseAddress = new Uri(baseUriStr), // e.g., "http://localhost:8000/"
                Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds)
            };

            // ========================================================================
            // EXPLICIT AUTHENTICATION LOGIC
            // ========================================================================
            // We switch based on the Scheme provided in options, ensuring 100% accuracy.

            switch (opts.Scheme)
            {
                case EphanyClientOptions.AuthScheme.ApiKey:
                    // Machine-to-Machine Auth
                    // Header: "X-Api-Key: <key>"
                    _http.DefaultRequestHeaders.Add("X-Api-Key", opts.ApiKey);
                    break;

                case EphanyClientOptions.AuthScheme.UserToken:
                    // User-to-Server Auth
                    // Header: "Authorization: Token <value>"
                    _http.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Token", opts.ApiKey);
                    break;

                default:
                    // Fallback or throw if you add more schemes later
                    _http.DefaultRequestHeaders.Add("X-Api-Key", opts.ApiKey);
                    break;
            }

            _http.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            Assets = new AssetResource(this);
            Categories = new Resource<Category, CategoryInput>(this, "categories/");
            Manufacturers = new ManufacturerResource(this);
            Attributes = new Resource<AssetAttribute, AssetAttributeInput>(this, "attributes/");
            AttributeChoices = new Resource<AssetAttributeChoice, AssetAttributeChoiceInput>(this, "attribute-choices/");
            Files = new AssetFileResource(this);
            Vendors = new Resource<Vendor, VendorInput>(this, "vendors/");
            VendorProducts = new Resource<VendorProduct, VendorProductInput>(this, "vendor-products/");
            Prototypes = new Resource<Prototype, PrototypeInput>(this, "prototypes/");
            PrototypeItems = new Resource<PrototypeItem, PrototypeItemInput>(this, "prototype-items/");
            Sites = new Resource<Site, SiteInput>(this, "sites/");
            Projects = new ProjectResource(this);
            Snapshots = new SnapshotResource(this);
            Instances = new Resource<AssetInstance, AssetInstanceInput>(this, "instances/");
            Members = new MemberResource(this);
            Users = new Resource<User, UserInput>(this, "users/", RouteScope.Server);
        }

        // ========================================================================
        // RESOURCES
        // ========================================================================
        // Everything a workspace owns can be read without a workspace configured (the deprecated
        // top-level routes), but only written with one.

        /// <summary>The catalog: what a thing is.</summary>
        public AssetResource Assets { get; }

        /// <summary>The groups assets are organized into.</summary>
        public Resource<Category, CategoryInput> Categories { get; }

        /// <summary>The companies that make assets.</summary>
        public ManufacturerResource Manufacturers { get; }

        /// <summary>The definitions of custom fields.</summary>
        public Resource<AssetAttribute, AssetAttributeInput> Attributes { get; }

        /// <summary>The allowed values of choice attributes.</summary>
        public Resource<AssetAttributeChoice, AssetAttributeChoiceInput> AttributeChoices { get; }

        /// <summary>The files assets can have attached.</summary>
        public AssetFileResource Files { get; }

        /// <summary>The suppliers of assets.</summary>
        public Resource<Vendor, VendorInput> Vendors { get; }

        /// <summary>What each vendor sells an asset for.</summary>
        public Resource<VendorProduct, VendorProductInput> VendorProducts { get; }

        /// <summary>Versioned standards: what a site should contain.</summary>
        public Resource<Prototype, PrototypeInput> Prototypes { get; }

        /// <summary>The individual lines of standards.</summary>
        public Resource<PrototypeItem, PrototypeItemInput> PrototypeItems { get; }

        /// <summary>The physical locations projects are at.</summary>
        public Resource<Site, SiteInput> Sites { get; }

        /// <summary>The portfolio: where things are installed.</summary>
        public ProjectResource Projects { get; }

        /// <summary>Projects' states at points in time.</summary>
        public SnapshotResource Snapshots { get; }

        /// <summary>The individual units installed in a snapshot.</summary>
        public Resource<AssetInstance, AssetInstanceInput> Instances { get; }

        /// <summary>Who belongs to the configured workspace. Requires a user token.</summary>
        public MemberResource Members { get; }

        /// <summary>
        /// User accounts. Requires a user token. Staff see every account and can create them; anyone else
        /// sees and changes only their own.
        /// </summary>
        public Resource<User, UserInput> Users { get; }

        /// <summary>
        /// Exchanges a username and password for a user token, to use with
        /// <see cref="EphanyClientOptions.AuthScheme.UserToken"/>.
        /// Throws <see cref="UnauthorizedAccessException"/> if they are wrong.
        /// </summary>
        public static async Task<LoginResult> LoginAsync(string baseUrl, string username, string password, CancellationToken ct = default)
        {
            if (baseUrl == null) throw new ArgumentNullException(nameof(baseUrl));

            var credentials = Json(new Dictionary<string, object?> { ["username"] = username, ["password"] = password });
            try
            {
                using (var http = new HttpClient())
                using (var response = await http.PostAsync(baseUrl.TrimEnd('/') + "/login/", credentials, ct))
                {
                    return await ReadAsync<LoginResult>(response, null);
                }
            }
            catch (EphanyApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new UnauthorizedAccessException(ex.Message, ex);
            }
            catch (HttpRequestException ex)
            {
                throw NetworkError(ex);
            }
        }

        /// <summary>
        /// Gets the release the server runs. Needs no particular permission.
        /// Returns null if the server is too old to report one (Ephany Framework before 0.2.0).
        /// </summary>
        public async Task<ServerVersion?> GetServerVersionAsync(CancellationToken ct = default)
        {
            try
            {
                return await SendAsync<ServerVersion>(HttpMethod.Get, "version/", null, ct);
            }
            catch (EphanyApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        /// <summary>
        /// Gets every workspace the signed-in user belongs to, with their role in each.
        /// Requires <see cref="EphanyClientOptions.AuthScheme.UserToken"/>: the API does not list
        /// workspaces for an API key. Requires Ephany Framework 0.2.0 or later.
        /// </summary>
        public Task<List<Workspace>> GetWorkspacesAsync(CancellationToken ct = default) =>
            GetAllPagesAsync<Workspace>("workspaces/", null, ct);

        /// <summary>
        /// Gets one workspace the signed-in user belongs to. Requires a user token.
        /// </summary>
        public Task<Workspace> GetWorkspaceAsync(string slug, CancellationToken ct = default) =>
            SendAsync<Workspace>(HttpMethod.Get, WorkspaceRoute(slug), null, ct);

        /// <summary>
        /// Creates a workspace with the signed-in user as its admin. Requires a user token.
        /// </summary>
        /// <param name="name">The display name.</param>
        /// <param name="slug">The permanent identifier used in URLs; null to derive it from the name.</param>
        /// <param name="ct">Cancels the request.</param>
        public Task<Workspace> CreateWorkspaceAsync(string name, string? slug = null, CancellationToken ct = default)
        {
            var body = new Dictionary<string, object?> { ["name"] = name };
            if (slug != null) body["slug"] = slug;
            return SendAsync<Workspace>(HttpMethod.Post, "workspaces/", Json(body), ct);
        }

        /// <summary>
        /// Changes a workspace's display name. Its slug never changes. Requires an admin's user token.
        /// </summary>
        public Task<Workspace> RenameWorkspaceAsync(string slug, string name, CancellationToken ct = default) =>
            SendAsync<Workspace>(Patch, WorkspaceRoute(slug), Json(new Dictionary<string, object?> { ["name"] = name }), ct);

        /// <summary>
        /// Gets one page of assets from the configured workspace.
        /// </summary>
        public Task<PagedResult<Asset>> GetAssetPageAsync(int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            return Assets.GetPageAsync(page, pageSize, null, ct);
        }

        /// <summary>
        /// Gets every asset in the configured workspace, page by page.
        /// </summary>
        public Task<List<Asset>> GetAllAssetsAsync(CancellationToken ct = default) => Assets.GetAllAsync(null, ct);

        public async Task<List<Asset>> GetRevitAssetsAsync(CancellationToken ct = default)
        {
            var allAssets = await GetAllAssetsAsync(ct);
            return allAssets.Where(a => a.HasRevitFamily).ToList();
        }

        /// <summary>
        /// Gets one page of the assets in the configured workspace that match a keyword.
        /// </summary>
        public Task<PagedResult<Asset>> SearchAssetsAsync(string keyword, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            return Assets.GetPageAsync(page, pageSize, new ListQuery { Search = keyword }, ct);
        }

        /// <summary>
        /// Downloads a specific file from the Ephany media server to the local file system.
        /// Handles multi-targeting for .NET Framework 4.8 and .NET 8.0+.
        /// </summary>
        public async Task DownloadFileAsync(AssetFile file, string destinationPath, CancellationToken ct = default)
        {
            if (file == null || string.IsNullOrEmpty(file.Url))
                throw new ArgumentException("Invalid file or URL provided.");

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, file.Url))
                {
                    using (var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct))
                    {
                        response.EnsureSuccessStatusCode();

                        using (var responseStream = await response.Content.ReadAsStreamAsync())
                        {
                            using (var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                            {
                                /* DEV NOTE: Handle CopyToAsync signature differences between .NET versions */
#if NET48
                                // .NET Framework 4.8 requires bufferSize as the 2nd argument
                                await responseStream.CopyToAsync(fileStream, 8192, ct);
#else
                                // .NET 8.0+ supports CancellationToken as the 2nd argument
                                await responseStream.CopyToAsync(fileStream, ct);
#endif
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                if (File.Exists(destinationPath)) File.Delete(destinationPath);
                throw;
            }
        }

        // ========================================================================
        // REQUESTS
        // ========================================================================

        /// <summary>
        /// PATCH, which .NET Framework 4.8 has no constant for.
        /// </summary>
        internal static readonly HttpMethod Patch = new HttpMethod("PATCH");

        /// <summary>
        /// The address of a resource: under the configured workspace, on the deprecated read-only
        /// top-level route when none is configured, or always at the top level.
        /// </summary>
        internal string Route(string path, RouteScope scope, bool write)
        {
            if (scope == RouteScope.Server) return path;

            if (!string.IsNullOrWhiteSpace(_opts.WorkspaceSlug))
                return WorkspaceRoute(_opts.WorkspaceSlug!) + path;

            if (write || scope == RouteScope.Workspace)
                throw new InvalidOperationException(
                    $"Set {nameof(EphanyClientOptions)}.{nameof(EphanyClientOptions.WorkspaceSlug)} first: this needs a workspace.");

            return path;
        }

        private static string WorkspaceRoute(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("A workspace slug is required.", nameof(slug));
            return $"workspaces/{Uri.EscapeDataString(slug.Trim())}/";
        }

        internal async Task<PagedResult<T>> GetPageAsync<T>(string route, ListQuery? query, int page, int pageSize, CancellationToken ct)
        {
            if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than 0");
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "PageSize must be greater than 0");

            // The server applies the same cap silently; doing it here keeps PagedResult.PageSize true.
            pageSize = Math.Min(pageSize, MaxPageSize);

            var result = await SendAsync<PagedResult<T>>(HttpMethod.Get,
                $"{route}?{query?.ToQueryString()}page={page}&page_size={pageSize}", null, ct);

            result.Items ??= new List<T>();
            result.PageNumber = page;
            result.PageSize = pageSize;

            return result;
        }

        internal async Task<List<T>> GetAllPagesAsync<T>(string route, ListQuery? query, CancellationToken ct)
        {
            var items = new List<T>();
            PagedResult<T> result;
            int page = 1;

            do
            {
                result = await GetPageAsync<T>(route, query, page++, MaxPageSize, ct);
                items.AddRange(result.Items);
            }
            while (!string.IsNullOrEmpty(result.NextPageUrl));

            return items;
        }

        /// <summary>
        /// Sends a request and reads the JSON it answers with.
        /// </summary>
        internal async Task<T> SendAsync<T>(HttpMethod method, string route, HttpContent? content, CancellationToken ct) where T : class
        {
            try
            {
                using (var request = new HttpRequestMessage(method, route) { Content = content })
                using (var response = await _http.SendAsync(request, ct))
                {
                    return await ReadAsync<T>(response, _opts.WorkspaceSlug);
                }
            }
            catch (HttpRequestException ex)
            {
                throw NetworkError(ex);
            }
        }

        /// <summary>
        /// Sends a request whose answer has no content.
        /// </summary>
        internal async Task SendAsync(HttpMethod method, string route, HttpContent? content, CancellationToken ct)
        {
            try
            {
                using (var request = new HttpRequestMessage(method, route) { Content = content })
                using (var response = await _http.SendAsync(request, ct))
                {
                    ThrowIfError(response, await response.Content.ReadAsStringAsync(), _opts.WorkspaceSlug);
                }
            }
            catch (HttpRequestException ex)
            {
                throw NetworkError(ex);
            }
        }

        internal static HttpContent Json(object body) =>
            new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

        internal static HttpContent Multipart(string field, FileUpload file, params (string Name, string Value)[] fields)
        {
            var form = new MultipartFormDataContent();
            foreach (var (name, value) in fields) form.Add(new StringContent(value), name);
            form.Add(new StreamContent(file.Content), field, file.FileName);
            return form;
        }

        private static Exception NetworkError(HttpRequestException ex) =>
            new Exception($"Network error connecting to Ephany API: {ex.Message}", ex);

        private static async Task<T> ReadAsync<T>(HttpResponseMessage response, string? workspaceSlug) where T : class
        {
            var body = await response.Content.ReadAsStringAsync();
            ThrowIfError(response, body, workspaceSlug);

            try
            {
                return JsonConvert.DeserializeObject<T>(body)
                    ?? throw new Exception("The server sent an empty response.");
            }
            catch (JsonException ex)
            {
                throw new Exception("Failed to parse the response from the server.", ex);
            }
        }

        /// <summary>
        /// Turns an error status into an exception that carries the server's own explanation when it
        /// gave one.
        /// </summary>
        private static void ThrowIfError(HttpResponseMessage response, string body, string? workspaceSlug)
        {
            if (response.IsSuccessStatusCode) return;

            var detail = ErrorDetail(body);
            string message;

            switch (response.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden:
                    throw new UnauthorizedAccessException(
                        "The Ephany API refused this API Key or User Token. " +
                        (detail ?? "It is invalid, expired, or not permitted to do this."));

                case HttpStatusCode.NotFound:
                    // The API answers the same for a workspace that does not exist and one the
                    // caller is not in, so the message has to cover both.
                    message = string.IsNullOrWhiteSpace(workspaceSlug)
                        ? "Not found on the Ephany API. Check the base URL and the id or page number."
                        : $"Not found on the Ephany API. Check the base URL, the id or page number, and that this credential has access to workspace '{workspaceSlug}'.";
                    break;

                case HttpStatusCode.BadRequest:
                    message = "The Ephany API rejected the request.";
                    break;

                default:
                    message = $"The Ephany API answered with an error ({(int)response.StatusCode}).";
                    break;
            }

            throw new EphanyApiException($"{message} {detail}".TrimEnd(), response.StatusCode, body);
        }

        /// <summary>
        /// The messages in an API error, each after the field it is about, or null if there are none.
        /// </summary>
        private static string? ErrorDetail(string body)
        {
            JToken error;
            try
            {
                error = JToken.Parse(body);
            }
            catch (JsonException)
            {
                return null; // Not JSON, e.g. an HTML error page
            }

            if (!(error is JObject fields)) return Messages(error);

            return string.Join(" ", fields.Properties().Select(field =>
                field.Name == "detail" || field.Name == "non_field_errors"
                    ? Messages(field.Value)
                    : $"{field.Name}: {Messages(field.Value)}"));
        }

        private static string Messages(JToken token) => token is JContainer container
            ? string.Join(" ", container.Descendants().OfType<JValue>())
            : token.ToString();

        public void Dispose()
        {
            _http?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}