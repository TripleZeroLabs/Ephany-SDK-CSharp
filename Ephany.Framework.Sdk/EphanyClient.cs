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
        }

        /// <summary>
        /// Gets the release the server runs. Needs no particular permission.
        /// Returns null if the server is too old to report one (Ephany Framework before 0.2.0).
        /// </summary>
        public async Task<ServerVersion?> GetServerVersionAsync(CancellationToken ct = default)
        {
            try
            {
                using (var response = await _http.GetAsync("version/", ct))
                {
                    if (response.StatusCode == HttpStatusCode.NotFound) return null;

                    return await ReadAsync<ServerVersion>(response);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Network error connecting to Ephany API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets every workspace the signed-in user belongs to, with their role in each.
        /// Requires <see cref="EphanyClientOptions.AuthScheme.UserToken"/>: the API does not list
        /// workspaces for an API key. Requires Ephany Framework 0.2.0 or later.
        /// </summary>
        public async Task<List<Workspace>> GetWorkspacesAsync(CancellationToken ct = default)
        {
            var workspaces = new List<Workspace>();
            PagedResult<Workspace> result;
            int page = 1;

            do
            {
                result = await GetPageAsync<Workspace>("workspaces/", "", page++, MaxPageSize, ct);
                workspaces.AddRange(result.Items);
            }
            while (!string.IsNullOrEmpty(result.NextPageUrl));

            return workspaces;
        }

        /// <summary>
        /// Gets one page of assets from the configured workspace.
        /// </summary>
        public Task<PagedResult<Asset>> GetAssetPageAsync(int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            return GetPageAsync<Asset>(ContentRoute("assets/"), "", page, pageSize, ct);
        }

        /// <summary>
        /// Gets every asset in the configured workspace, page by page.
        /// </summary>
        public async Task<List<Asset>> GetAllAssetsAsync(CancellationToken ct = default)
        {
            var allAssets = new List<Asset>();
            int currentPage = 1;
            bool hasNextPage = true;

            while (hasNextPage)
            {
                var result = await GetAssetPageAsync(currentPage, pageSize: 50, ct);

                if (result.Items != null && result.Items.Count > 0)
                {
                    allAssets.AddRange(result.Items);
                }

                hasNextPage = !string.IsNullOrEmpty(result.NextPageUrl);
                currentPage++;
            }

            return allAssets;
        }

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
            var filter = string.IsNullOrWhiteSpace(keyword) ? "" : $"search={Uri.EscapeDataString(keyword)}&";
            return GetPageAsync<Asset>(ContentRoute("assets/"), filter, page, pageSize, ct);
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

        /// <summary>
        /// Where workspace-owned content is served: under the configured workspace, or on the
        /// deprecated top-level route when none is configured.
        /// </summary>
        private string ContentRoute(string route)
        {
            return string.IsNullOrWhiteSpace(_opts.WorkspaceSlug)
                ? route
                : $"workspaces/{Uri.EscapeDataString(_opts.WorkspaceSlug!.Trim())}/{route}";
        }

        private async Task<PagedResult<T>> GetPageAsync<T>(string route, string filter, int page, int pageSize, CancellationToken ct)
        {
            if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than 0");
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "PageSize must be greater than 0");

            // The server applies the same cap silently; doing it here keeps PagedResult.PageSize true.
            pageSize = Math.Min(pageSize, MaxPageSize);

            try
            {
                using (var response = await _http.GetAsync($"{route}?{filter}page={page}&page_size={pageSize}", ct))
                {
                    var result = await ReadAsync<PagedResult<T>>(response) ?? new PagedResult<T>();

                    result.Items ??= new List<T>();
                    result.PageNumber = page;
                    result.PageSize = pageSize;

                    return result;
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Network error connecting to Ephany API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Reads a JSON response, turning an error status into an exception that carries the
        /// server's own explanation when it gave one.
        /// </summary>
        private async Task<T?> ReadAsync<T>(HttpResponseMessage response) where T : class
        {
            var body = await response.Content.ReadAsStringAsync();

            switch (response.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden:
                    throw new UnauthorizedAccessException(
                        "The Ephany API refused this API Key or User Token. " +
                        (ErrorDetail(body) ?? "It is invalid, expired, or not permitted to do this."));

                case HttpStatusCode.NotFound:
                    // The API answers the same for a workspace that does not exist and one the
                    // caller is not in, so the message has to cover both.
                    var hint = string.IsNullOrWhiteSpace(_opts.WorkspaceSlug)
                        ? "Check the base URL and the page number."
                        : $"Check the base URL, the page number, and that this credential has access to workspace '{_opts.WorkspaceSlug}'.";
                    throw new Exception($"Not found on the Ephany API. {hint} {ErrorDetail(body)}".TrimEnd());
            }

            response.EnsureSuccessStatusCode();

            try
            {
                return JsonConvert.DeserializeObject<T>(body);
            }
            catch (JsonException ex)
            {
                throw new Exception("Failed to parse the response from the server.", ex);
            }
        }

        /// <summary>
        /// The "detail" message of an API error, or null if the body has none.
        /// </summary>
        private static string? ErrorDetail(string body)
        {
            try
            {
                return JObject.Parse(body)["detail"]?.ToString();
            }
            catch (JsonException)
            {
                return null; // Not JSON, e.g. an HTML error page
            }
        }

        public void Dispose()
        {
            _http?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}