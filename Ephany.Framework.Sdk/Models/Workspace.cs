using Newtonsoft.Json;
using System;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A workspace: a set of assets and projects, and the people allowed to use them.
    /// </summary>
    public class Workspace
    {
        /// <summary>
        /// The unique database identifier for the workspace.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The display name of the workspace. It can change; use <see cref="Slug"/> to refer to it.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// The permanent identifier used in URLs and in <see cref="EphanyClientOptions.WorkspaceSlug"/>.
        /// </summary>
        [JsonProperty("slug")]
        public string Slug { get; set; }

        /// <summary>
        /// The signed-in user's role: "viewer" (read), "editor" (change content) or "admin"
        /// (also manage members).
        /// </summary>
        [JsonProperty("role")]
        public string? Role { get; set; }

        /// <summary>
        /// True for the shared workspace every user belongs to.
        /// </summary>
        [JsonProperty("is_open")]
        public bool IsOpen { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
