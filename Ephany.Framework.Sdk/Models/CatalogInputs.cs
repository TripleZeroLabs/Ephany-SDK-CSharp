using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// What can be written to an <see cref="Asset"/>. <see cref="TypeId"/>, <see cref="Name"/>, <see cref="Model"/> and
    /// <see cref="ManufacturerId"/> are required to create one. Set the image with
    /// <see cref="AssetResource.SetCatalogImageAsync"/>.
    /// </summary>
    public class AssetInput : ResourceInput
    {
        /// <summary>
        /// Unique in the workspace, regardless of case from Framework 0.5.0 on.
        /// </summary>
        public string? TypeId { get => Get<string?>("type_id"); set => Set("type_id", value); }

        public int? ManufacturerId { get => Get<int?>("manufacturer_id"); set => Set("manufacturer_id", value); }

        /// <summary>
        /// The database id of a category, or null for none.
        /// </summary>
        public int? CategoryId { get => Get<int?>("category_id"); set => Set("category_id", value); }

        public string? Model { get => Get<string?>("model"); set => Set("model", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Description { get => Get<string?>("description"); set => Set("description", value); }

        public string? Url { get => Get<string?>("url"); set => Set("url", value); }

        /// <summary>
        /// Requires <see cref="InputUnits"/>.
        /// </summary>
        public double? OverallHeight { get => Get<double?>("overall_height"); set => Set("overall_height", value); }

        /// <summary>
        /// Requires <see cref="InputUnits"/>.
        /// </summary>
        public double? OverallWidth { get => Get<double?>("overall_width"); set => Set("overall_width", value); }

        /// <summary>
        /// Requires <see cref="InputUnits"/>.
        /// </summary>
        public double? OverallDepth { get => Get<double?>("overall_depth"); set => Set("overall_depth", value); }

        /// <summary>
        /// Each key must be defined as an <see cref="AssetAttribute"/>. An update changes the keys given and
        /// keeps the rest.
        /// </summary>
        public Dictionary<string, object?>? CustomFields { get => Get<Dictionary<string, object?>?>("custom_fields"); set => Set("custom_fields", value); }

        /// <summary>
        /// Replaces the asset's files. The ids are those of <see cref="AssetFile"/> records.
        /// </summary>
        public List<int>? FileIds { get => Get<List<int>?>("file_ids"); set => Set("file_ids", value); }

        /// <summary>
        /// The units of the measurements being written (e.g., "length": "ft", "mass": "kg"). Required when
        /// writing a dimension or a custom field with a unit. To send back values that were read, pass the
        /// <see cref="Asset.DisplayUnits"/> they came with.
        /// </summary>
        public Dictionary<string, string>? InputUnits { get => Get<Dictionary<string, string>?>("input_units"); set => Set("input_units", value); }

        /// <summary>
        /// Replaces the assets this one is assembled from.
        /// </summary>
        public List<AssetComponentInput>? Components { get => Get<List<AssetComponentInput>?>("component_data"); set => Set("component_data", value); }
    }

    /// <summary>
    /// A component to put in an assembly.
    /// </summary>
    public class AssetComponentInput
    {
        /// <summary>
        /// The database id of the component asset.
        /// </summary>
        [JsonProperty("child_asset_id")]
        public int ChildAssetId { get; set; }

        [JsonProperty("quantity_required")]
        public int QuantityRequired { get; set; } = 1;

        /// <summary>
        /// Whether a project can add more of it to an individual installed asset.
        /// </summary>
        [JsonProperty("can_add_per_instance")]
        public bool CanAddPerInstance { get; set; }
    }

    /// <summary>
    /// What can be written to a <see cref="Category"/>. <see cref="Name"/> is required to create one.
    /// </summary>
    public class CategoryInput : ResourceInput
    {
        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Description { get => Get<string?>("description"); set => Set("description", value); }
    }

    /// <summary>
    /// What can be written to a <see cref="Manufacturer"/>. <see cref="Name"/> and, from Framework 0.5.0,
    /// <see cref="Code"/> are required to create one.
    /// Set the logo with <see cref="ManufacturerResource.SetLogoAsync"/>.
    /// </summary>
    public class ManufacturerInput : ResourceInput
    {
        /// <summary>
        /// Up to 4 characters, unique in the workspace regardless of case. Get an unused one from
        /// <see cref="ManufacturerResource.SuggestCodeAsync"/>. Servers before Framework 0.5.0 ignore it.
        /// </summary>
        public string? Code { get => Get<string?>("code"); set => Set("code", value); }

        /// <summary>
        /// When an update changes <see cref="Code"/>, also change it at the start of the Type IDs of the
        /// manufacturer's assets. If any new Type ID is taken, nothing is saved. Without this, Type IDs stay
        /// as they are. Preview it with <see cref="ManufacturerResource.GetTypeIdChangesAsync"/>.
        /// </summary>
        public bool? UpdateTypeIds { get => Get<bool?>("update_type_ids"); set => Set("update_type_ids", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Url { get => Get<string?>("url"); set => Set("url", value); }
    }
}
