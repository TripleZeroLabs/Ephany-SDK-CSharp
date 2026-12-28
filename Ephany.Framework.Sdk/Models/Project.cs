using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A project: work at a site, recorded as a series of snapshots.
    /// </summary>
    public class Project
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Your own identifier for the project. Unique within the workspace.
        /// </summary>
        [JsonProperty("job_id")]
        public string JobId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The URL of the project's image, if it has one.
        /// </summary>
        [JsonProperty("portfolio_img")]
        public string? PortfolioImg { get; set; }

        /// <summary>
        /// The database id of the project's site.
        /// </summary>
        [JsonProperty("site")]
        public int? SiteId { get; set; }

        /// <summary>
        /// The project's site.
        /// </summary>
        [JsonProperty("site_detail")]
        public Site? Site { get; set; }

        [JsonProperty("address_line1")]
        public string AddressLine1 { get; set; } = "";

        [JsonProperty("address_line2")]
        public string AddressLine2 { get; set; } = "";

        [JsonProperty("city")]
        public string City { get; set; } = "";

        [JsonProperty("state")]
        public string State { get; set; } = "";

        [JsonProperty("zip_code")]
        public string ZipCode { get; set; } = "";

        [JsonProperty("country")]
        public string Country { get; set; } = "";

        [JsonProperty("latitude")]
        public decimal? Latitude { get; set; }

        [JsonProperty("longitude")]
        public decimal? Longitude { get; set; }

        [JsonConverter(typeof(DateOnlyConverter))]
        [JsonProperty("go_live_date")]
        public DateTime? GoLiveDate { get; set; }

        /// <summary>
        /// One of <see cref="ProjectStatus"/>, or empty.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; } = "";

        [JsonProperty("custom_fields")]
        public Dictionary<string, object?> CustomFields { get; set; } = null!;

        [JsonProperty("snapshot_count")]
        public int SnapshotCount { get; set; }

        /// <summary>
        /// The project's snapshots, in brief.
        /// </summary>
        [JsonProperty("snapshots")]
        public List<SnapshotReference> Snapshots { get; set; } = new List<SnapshotReference>();

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// A snapshot named in brief inside another record.
    /// </summary>
    public class SnapshotReference
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonConverter(typeof(DateOnlyConverter))]
        [JsonProperty("date")]
        public DateTime Date { get; set; }
    }

    /// <summary>
    /// What can be written to a <see cref="Project"/>. <see cref="JobId"/> and <see cref="Name"/> are
    /// required to create one. Set the image with <see cref="ProjectResource.SetPortfolioImageAsync"/>.
    /// </summary>
    public class ProjectInput : ResourceInput
    {
        public string? JobId { get => Get<string?>("job_id"); set => Set("job_id", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        public string? Description { get => Get<string?>("description"); set => Set("description", value); }

        /// <summary>
        /// The database id of a site, or null for none.
        /// </summary>
        public int? SiteId { get => Get<int?>("site"); set => Set("site", value); }

        public string? AddressLine1 { get => Get<string?>("address_line1"); set => Set("address_line1", value); }

        public string? AddressLine2 { get => Get<string?>("address_line2"); set => Set("address_line2", value); }

        public string? City { get => Get<string?>("city"); set => Set("city", value); }

        public string? State { get => Get<string?>("state"); set => Set("state", value); }

        public string? ZipCode { get => Get<string?>("zip_code"); set => Set("zip_code", value); }

        public string? Country { get => Get<string?>("country"); set => Set("country", value); }

        /// <summary>
        /// At most 6 decimal places.
        /// </summary>
        public decimal? Latitude { get => Get<decimal?>("latitude"); set => Set("latitude", value); }

        /// <summary>
        /// At most 6 decimal places.
        /// </summary>
        public decimal? Longitude { get => Get<decimal?>("longitude"); set => Set("longitude", value); }

        /// <summary>
        /// Only the date is sent.
        /// </summary>
        public DateTime? GoLiveDate { get => GetDate("go_live_date"); set => SetDate("go_live_date", value); }

        /// <summary>
        /// One of <see cref="ProjectStatus"/>, or empty.
        /// </summary>
        public string? Status { get => Get<string?>("status"); set => Set("status", value); }

        /// <summary>
        /// Replaces all of the project's custom fields.
        /// </summary>
        public Dictionary<string, object?>? CustomFields { get => Get<Dictionary<string, object?>?>("custom_fields"); set => Set("custom_fields", value); }
    }

    /// <summary>
    /// The values of <see cref="Project.Status"/>.
    /// </summary>
    public static class ProjectStatus
    {
        public const string Red = "red";
        public const string Yellow = "yellow";
        public const string Green = "green";
        public const string Blue = "blue";
    }
}
