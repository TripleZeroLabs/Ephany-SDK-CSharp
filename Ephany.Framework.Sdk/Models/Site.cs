using Newtonsoft.Json;
using System;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A physical location that one or more projects belong to.
    /// </summary>
    public class Site
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Your own identifier for the site (e.g., "RTL-001"). Unique within the workspace.
        /// </summary>
        [JsonProperty("site_id")]
        public string SiteId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        /// <summary>
        /// How many projects are at this site.
        /// </summary>
        [JsonProperty("project_count")]
        public int ProjectCount { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// What can be written to a <see cref="Site"/>. <see cref="SiteId"/> is required to create one.
    /// </summary>
    public class SiteInput : ResourceInput
    {
        public string? SiteId { get => Get<string?>("site_id"); set => Set("site_id", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }
    }
}
