using System;

namespace Ephany.Framework.Sdk
{
    /// <summary>
    /// Configuration options for initializing the <see cref="EphanyClient"/>.
    /// </summary>
    public class EphanyClientOptions
    {
        /// <summary>
        /// The root address of the Ephany API (e.g., "https://api.ephany.io"), used exactly as given.
        /// Include a path only if your server has one: Framework releases before 0.4.0 serve the
        /// API under "/api", so they need "https://your-server/api".
        /// A trailing slash is optional.
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// The API Key used for authentication. 
        /// This is sent in the "X-Api-Key" header (or "Authorization" header depending on client config).
        /// </summary>
        public string ApiKey { get; set; }

        /// <summary>
        /// Flags whether the authentication is an API key or authentication token
        /// </summary>
        public AuthScheme Scheme { get; }

        /// <summary>
        /// The slug of the workspace whose content the client reads (e.g., "open-ephany").
        /// Requires Ephany Framework 0.2.0 or later.
        /// <br/>
        /// An API key works only in the workspace it is assigned to. A user token works in every
        /// workspace the user belongs to; see <see cref="EphanyClient.GetWorkspacesAsync"/>.
        /// <br/>
        /// When null or empty, the client uses the Framework's deprecated top-level routes. On
        /// Framework 0.2.0 and later those show the Open Ephany workspace only, and they will be
        /// removed, so set this for any server that has workspaces.
        /// </summary>
        public string? WorkspaceSlug { get; set; }

        /// <summary>
        /// The request timeout in seconds. Defaults to 100 seconds.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 100;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="apiKey"></param>
        /// <param name="scheme"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public EphanyClientOptions(string baseUrl, string apiKey, AuthScheme scheme = AuthScheme.ApiKey)
        {
            BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
            ApiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            Scheme = scheme;
        }

        /// <summary>
        /// Differentiates an API key from a user token
        /// </summary>
        public enum AuthScheme
        {
            ApiKey,     // Machine-to-Machine (X-Api-Key)
            UserToken   // User-to-Machine (Authorization: Token ...)
        }
    }
}