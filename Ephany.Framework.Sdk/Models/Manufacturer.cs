using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// Represents the company or entity responsible for producing an asset.
    /// </summary>
    public class Manufacturer
    {
        /// <summary>
        /// The unique database identifier for the manufacturer.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The ID people give the manufacturer (e.g., "AVAN"), up to 4 characters and unique in its
        /// workspace regardless of case. Null from a Framework before 0.5.0.
        /// </summary>
        [JsonProperty("code")]
        public string? Code { get; set; }

        /// <summary>
        /// The common display name of the manufacturer (e.g., "Avantco").
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// The official website URL for the manufacturer.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// A direct URL to the manufacturer's logo image (usually a PNG or JPG).
        /// </summary>
        [JsonProperty("logo")]
        public string LogoUrl { get; set; }
    }

    /// <summary>
    /// What changing a manufacturer's ID would do to its assets' Type IDs.
    /// </summary>
    public class TypeIdChanges
    {
        [JsonProperty("changes")]
        public List<TypeIdChange> Changes { get; set; } = new List<TypeIdChange>();

        /// <summary>
        /// How many of the manufacturer's assets have a Type ID that would stay as it is.
        /// </summary>
        [JsonProperty("unchanged_count")]
        public int UnchangedCount { get; set; }
    }

    /// <summary>
    /// One asset whose Type ID would change.
    /// </summary>
    public class TypeIdChange
    {
        [JsonProperty("asset_id")]
        public int AssetId { get; set; }

        /// <summary>
        /// The asset's name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("type_id")]
        public string TypeId { get; set; } = "";

        [JsonProperty("new_type_id")]
        public string NewTypeId { get; set; } = "";

        /// <summary>
        /// Whether the new Type ID is too long or belongs to another asset. One conflict stops the whole update.
        /// </summary>
        [JsonProperty("conflict")]
        public bool Conflict { get; set; }
    }
}