using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// One installed unit of an asset, within a snapshot.
    /// </summary>
    public class AssetInstance
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The database id of the snapshot.
        /// </summary>
        [JsonProperty("snapshot")]
        public int SnapshotId { get; set; }

        /// <summary>
        /// The database id of the asset.
        /// </summary>
        [JsonProperty("asset")]
        public int AssetId { get; set; }

        /// <summary>
        /// Your own identifier for this unit, such as a tag number.
        /// </summary>
        [JsonProperty("instance_id")]
        public string? InstanceId { get; set; }

        /// <summary>
        /// The full catalog record of the asset.
        /// </summary>
        [JsonProperty("asset_details")]
        public Asset Asset { get; set; } = null!;

        [JsonProperty("location")]
        public string? Location { get; set; }

        [JsonProperty("custom_fields")]
        public Dictionary<string, object?> CustomFields { get; set; } = null!;

        /// <summary>
        /// The optional components added to this unit.
        /// </summary>
        [JsonProperty("optional_components")]
        public List<OptionalComponent> OptionalComponents { get; set; } = new List<OptionalComponent>();

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// An optional component added to one installed unit.
    /// </summary>
    public class OptionalComponent
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The component as the catalog defines it.
        /// </summary>
        [JsonProperty("asset_component")]
        public AssetComponent AssetComponent { get; set; } = null!;

        [JsonProperty("component_name")]
        public string ComponentName { get; set; } = "";

        [JsonProperty("component_type_id")]
        public string ComponentTypeId { get; set; } = "";

        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// What can be written to an <see cref="AssetInstance"/>. <see cref="SnapshotId"/> and
    /// <see cref="AssetId"/> are required to create one.
    /// </summary>
    public class AssetInstanceInput : ResourceInput
    {
        public int? SnapshotId { get => Get<int?>("snapshot"); set => Set("snapshot", value); }

        public int? AssetId { get => Get<int?>("asset"); set => Set("asset", value); }

        public string? InstanceId { get => Get<string?>("instance_id"); set => Set("instance_id", value); }

        public string? Location { get => Get<string?>("location"); set => Set("location", value); }

        /// <summary>
        /// Replaces all of the unit's custom fields.
        /// </summary>
        public Dictionary<string, object?>? CustomFields { get => Get<Dictionary<string, object?>?>("custom_fields"); set => Set("custom_fields", value); }

        /// <summary>
        /// Replaces the unit's optional components.
        /// </summary>
        public List<OptionalComponentInput>? OptionalComponents { get => Get<List<OptionalComponentInput>?>("optional_component_data"); set => Set("optional_component_data", value); }
    }

    /// <summary>
    /// An optional component to add to an installed unit.
    /// </summary>
    public class OptionalComponentInput
    {
        /// <summary>
        /// The <see cref="AssetComponent.Id"/> of a component of the unit's own asset that has
        /// <see cref="AssetComponent.CanAddPerInstance"/> set.
        /// </summary>
        [JsonProperty("asset_component_id")]
        public int AssetComponentId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;
    }
}
