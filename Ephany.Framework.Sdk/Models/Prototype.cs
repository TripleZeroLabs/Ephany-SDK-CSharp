using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// One version of a standard kit of parts: what a site should contain.
    /// </summary>
    public class Prototype
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Identifies the standard across its versions (e.g., "RTL-STD").
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; } = "";

        /// <summary>
        /// The revision of the standard (e.g., "2025.1").
        /// </summary>
        [JsonProperty("version")]
        public string Version { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        /// <summary>
        /// False for a superseded version.
        /// </summary>
        [JsonProperty("is_active")]
        public bool IsActive { get; set; }

        [JsonProperty("items")]
        public List<PrototypeItem> Items { get; set; } = new List<PrototypeItem>();

        [JsonProperty("item_count")]
        public int ItemCount { get; set; }

        /// <summary>
        /// How many units the standard calls for in total.
        /// </summary>
        [JsonProperty("total_units")]
        public int TotalUnits { get; set; }

        /// <summary>
        /// True once a snapshot uses this version, which freezes its items. Create a new version instead.
        /// </summary>
        [JsonProperty("is_locked")]
        public bool IsLocked { get; set; }

        [JsonProperty("snapshot_count")]
        public int SnapshotCount { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// What can be written to a <see cref="Prototype"/>. <see cref="Code"/>, <see cref="Version"/> and
    /// <see cref="Name"/> are required to create one. Add its items with <see cref="EphanyClient.PrototypeItems"/>.
    /// </summary>
    public class PrototypeInput : ResourceInput
    {
        public string? Code { get => Get<string?>("code"); set => Set("code", value); }

        public string? Version { get => Get<string?>("version"); set => Set("version", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Description { get => Get<string?>("description"); set => Set("description", value); }

        public bool? IsActive { get => Get<bool?>("is_active"); set => Set("is_active", value); }
    }

    /// <summary>
    /// One line of a standard: an asset, and how many of it.
    /// </summary>
    public class PrototypeItem
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The database id of the prototype.
        /// </summary>
        [JsonProperty("prototype")]
        public int PrototypeId { get; set; }

        /// <summary>
        /// The database id of the asset.
        /// </summary>
        [JsonProperty("asset")]
        public int AssetId { get; set; }

        [JsonProperty("type_id")]
        public string TypeId { get; set; } = "";

        [JsonProperty("asset_name")]
        public string AssetName { get; set; } = "";

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// False if the asset is optional at a site.
        /// </summary>
        [JsonProperty("is_required")]
        public bool IsRequired { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; } = "";
    }

    /// <summary>
    /// What can be written to a <see cref="PrototypeItem"/>. <see cref="PrototypeId"/> and
    /// <see cref="AssetId"/> are required to create one.
    /// </summary>
    public class PrototypeItemInput : ResourceInput
    {
        public int? PrototypeId { get => Get<int?>("prototype"); set => Set("prototype", value); }

        public int? AssetId { get => Get<int?>("asset_id"); set => Set("asset_id", value); }

        public int? Quantity { get => Get<int?>("quantity"); set => Set("quantity", value); }

        public bool? IsRequired { get => Get<bool?>("is_required"); set => Set("is_required", value); }

        public string? Notes { get => Get<string?>("notes"); set => Set("notes", value); }
    }
}
