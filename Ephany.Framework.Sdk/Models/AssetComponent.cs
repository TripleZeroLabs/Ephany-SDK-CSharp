using Newtonsoft.Json;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// One part of an assembly: another asset, and how many of it are needed.
    /// </summary>
    public class AssetComponent
    {
        /// <summary>
        /// The unique database identifier of this assembly line (not of the component asset).
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The component itself. The API sends a shortened asset here: its files, components,
        /// display units, <see cref="Asset.ManufacturerName"/> and <see cref="Asset.CategoryName"/>
        /// are not filled in.
        /// </summary>
        [JsonProperty("child_asset")]
        public Asset ChildAsset { get; set; }

        /// <summary>
        /// How many of the component the assembly needs.
        /// </summary>
        [JsonProperty("quantity_required")]
        public int QuantityRequired { get; set; }

        /// <summary>
        /// Whether a project can add more of this component to an individual installed asset.
        /// </summary>
        [JsonProperty("can_add_per_instance")]
        public bool CanAddPerInstance { get; set; }
    }
}
