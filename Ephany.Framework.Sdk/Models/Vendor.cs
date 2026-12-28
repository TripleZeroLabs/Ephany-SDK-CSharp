using Newtonsoft.Json;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A supplier or distributor.
    /// </summary>
    public class Vendor
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("website")]
        public string Website { get; set; } = "";

        [JsonProperty("contact_email")]
        public string ContactEmail { get; set; } = "";
    }

    /// <summary>
    /// What can be written to a <see cref="Vendor"/>. <see cref="Name"/> is required to create one.
    /// </summary>
    public class VendorInput : ResourceInput
    {
        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Website { get => Get<string?>("website"); set => Set("website", value); }

        public string? ContactEmail { get => Get<string?>("contact_email"); set => Set("contact_email", value); }
    }

    /// <summary>
    /// An asset as one vendor sells it.
    /// </summary>
    public class VendorProduct
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("asset_name")]
        public string AssetName { get; set; } = "";

        [JsonProperty("vendor_name")]
        public string VendorName { get; set; } = "";

        [JsonProperty("sku")]
        public string Sku { get; set; } = "";

        [JsonProperty("cost")]
        public decimal Cost { get; set; }

        [JsonProperty("lead_time_days")]
        public int LeadTimeDays { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; } = "";
    }

    /// <summary>
    /// What can be written to a <see cref="VendorProduct"/>. <see cref="AssetId"/>, <see cref="VendorId"/> and
    /// <see cref="Cost"/> are required to create one.
    /// </summary>
    public class VendorProductInput : ResourceInput
    {
        public int? AssetId { get => Get<int?>("asset_id"); set => Set("asset_id", value); }

        public int? VendorId { get => Get<int?>("vendor_id"); set => Set("vendor_id", value); }

        public string? Sku { get => Get<string?>("sku"); set => Set("sku", value); }

        /// <summary>
        /// At most 2 decimal places.
        /// </summary>
        public decimal? Cost { get => Get<decimal?>("cost"); set => Set("cost", value); }

        public int? LeadTimeDays { get => Get<int?>("lead_time_days"); set => Set("lead_time_days", value); }

        public string? Url { get => Get<string?>("url"); set => Set("url", value); }
    }
}
