using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// Where one catalog asset is installed across every project, and what replacing it would cost.
    /// </summary>
    public class AssetSummary
    {
        [JsonProperty("asset")]
        public SummaryAsset Asset { get; set; } = null!;

        [JsonProperty("totals")]
        public SummaryTotals Totals { get; set; } = null!;

        /// <summary>
        /// Null when no vendor sells the asset.
        /// </summary>
        [JsonProperty("replacement")]
        public SummaryReplacement? Replacement { get; set; }

        /// <summary>
        /// Places with at least one installed.
        /// </summary>
        [JsonProperty("sites")]
        public List<SummarySite> Sites { get; set; } = new List<SummarySite>();
    }

    /// <summary>
    /// The asset an <see cref="AssetSummary"/> is about.
    /// </summary>
    public class SummaryAsset
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("type_id")]
        public string TypeId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("manufacturer")]
        public string? Manufacturer { get; set; }

        [JsonProperty("model")]
        public string Model { get; set; } = "";
    }

    /// <summary>
    /// The totals of an <see cref="AssetSummary"/>.
    /// </summary>
    public class SummaryTotals
    {
        /// <summary>
        /// Units installed, counted once each.
        /// </summary>
        [JsonProperty("total_installed")]
        public int TotalInstalled { get; set; }

        [JsonProperty("site_count")]
        public int SiteCount { get; set; }

        /// <summary>
        /// Which snapshots were counted: currently always the latest of each project.
        /// </summary>
        [JsonProperty("basis")]
        public string Basis { get; set; } = "";
    }

    /// <summary>
    /// What replacing every installed unit would cost, at the lowest price on file.
    /// </summary>
    public class SummaryReplacement
    {
        [JsonProperty("vendor")]
        public string Vendor { get; set; } = "";

        [JsonProperty("unit_cost")]
        public decimal UnitCost { get; set; }

        [JsonProperty("lead_time_days")]
        public int LeadTimeDays { get; set; }

        /// <summary>
        /// The lowest unit cost times the units installed.
        /// </summary>
        [JsonProperty("estimated_total")]
        public decimal EstimatedTotal { get; set; }

        /// <summary>
        /// Every vendor's price, cheapest first.
        /// </summary>
        [JsonProperty("quotes")]
        public List<SummaryQuote> Quotes { get; set; } = new List<SummaryQuote>();
    }

    /// <summary>
    /// One vendor's price for the asset.
    /// </summary>
    public class SummaryQuote
    {
        [JsonProperty("vendor")]
        public string Vendor { get; set; } = "";

        [JsonProperty("sku")]
        public string Sku { get; set; } = "";

        [JsonProperty("unit_cost")]
        public decimal UnitCost { get; set; }

        [JsonProperty("lead_time_days")]
        public int LeadTimeDays { get; set; }
    }

    /// <summary>
    /// How many of the asset one project has installed.
    /// </summary>
    public class SummarySite
    {
        /// <summary>
        /// Your own identifier for the site, or null if the project has none.
        /// </summary>
        [JsonProperty("site_id")]
        public string? SiteId { get; set; }

        [JsonProperty("site_name")]
        public string? SiteName { get; set; }

        [JsonProperty("project")]
        public SummaryProject Project { get; set; } = null!;

        /// <summary>
        /// The snapshot that was counted.
        /// </summary>
        [JsonProperty("snapshot")]
        public SnapshotReference Snapshot { get; set; } = null!;

        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// A project in an <see cref="AssetSummary"/>.
    /// </summary>
    public class SummaryProject
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        /// <summary>
        /// One of <see cref="ProjectStatus"/>, or empty.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; } = "";
    }
}
