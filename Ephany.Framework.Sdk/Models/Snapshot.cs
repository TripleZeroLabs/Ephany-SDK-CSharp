using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A project's state at a point in time.
    /// </summary>
    public class Snapshot
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The database id of the project.
        /// </summary>
        [JsonProperty("project")]
        public int ProjectId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonConverter(typeof(DateOnlyConverter))]
        [JsonProperty("date")]
        public DateTime Date { get; set; }

        /// <summary>
        /// How many asset instances the snapshot holds.
        /// </summary>
        [JsonProperty("instance_count")]
        public int InstanceCount { get; set; }

        /// <summary>
        /// The database id of the standard the snapshot was built to, if any.
        /// </summary>
        [JsonProperty("prototype")]
        public int? PrototypeId { get; set; }

        [JsonProperty("prototype_code")]
        public string? PrototypeCode { get; set; }

        [JsonProperty("prototype_version")]
        public string? PrototypeVersion { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// What can be written to a <see cref="Snapshot"/>. <see cref="ProjectId"/>, <see cref="Name"/> and
    /// <see cref="Date"/> are required to create one.
    /// </summary>
    public class SnapshotInput : ResourceInput
    {
        public int? ProjectId { get => Get<int?>("project"); set => Set("project", value); }

        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        /// <summary>
        /// Only the date is sent.
        /// </summary>
        public DateTime? Date { get => GetDate("date"); set => SetDate("date", value); }

        /// <summary>
        /// The standard the snapshot was built to, or null for none.
        /// </summary>
        public int? PrototypeId { get => Get<int?>("prototype"); set => Set("prototype", value); }
    }

    /// <summary>
    /// How a snapshot differs from the standard it was built to.
    /// </summary>
    public class SnapshotDrift
    {
        [JsonProperty("snapshot")]
        public SnapshotDetail Snapshot { get; set; } = null!;

        [JsonProperty("prototype")]
        public PrototypeReference Prototype { get; set; } = null!;

        [JsonProperty("summary")]
        public DriftSummary Summary { get; set; } = null!;

        /// <summary>
        /// One line per asset that is in the standard, the snapshot, or both.
        /// </summary>
        [JsonProperty("lines")]
        public List<DriftLine> Lines { get; set; } = new List<DriftLine>();
    }

    /// <summary>
    /// A snapshot and the project it belongs to, in brief.
    /// </summary>
    public class SnapshotDetail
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

        [JsonProperty("project")]
        public ProjectReference Project { get; set; } = null!;
    }

    /// <summary>
    /// A project named in brief inside another record.
    /// </summary>
    public class ProjectReference
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("job_id")]
        public string JobId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";
    }

    /// <summary>
    /// A prototype named in brief inside another record.
    /// </summary>
    public class PrototypeReference
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; } = "";

        [JsonProperty("version")]
        public string Version { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";
    }

    /// <summary>
    /// The headline figures of a <see cref="SnapshotDrift"/>.
    /// </summary>
    public class DriftSummary
    {
        /// <summary>
        /// True when nothing required is missing and nothing unexpected is present.
        /// </summary>
        [JsonProperty("is_compliant")]
        public bool IsCompliant { get; set; }

        [JsonProperty("lines_checked")]
        public int LinesChecked { get; set; }

        [JsonProperty("lines_matching")]
        public int LinesMatching { get; set; }

        /// <summary>
        /// Assets with fewer installed than specified.
        /// </summary>
        [JsonProperty("short")]
        public int Short { get; set; }

        /// <summary>
        /// Assets with more installed than specified.
        /// </summary>
        [JsonProperty("over")]
        public int Over { get; set; }

        /// <summary>
        /// Assets installed but not in the standard.
        /// </summary>
        [JsonProperty("unexpected")]
        public int Unexpected { get; set; }

        [JsonProperty("units_expected")]
        public int UnitsExpected { get; set; }

        [JsonProperty("units_actual")]
        public int UnitsActual { get; set; }
    }

    /// <summary>
    /// Expected versus actual for one asset.
    /// </summary>
    public class DriftLine
    {
        [JsonProperty("type_id")]
        public string TypeId { get; set; } = "";

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("expected")]
        public int Expected { get; set; }

        [JsonProperty("actual")]
        public int Actual { get; set; }

        /// <summary>
        /// Actual minus expected; negative means short.
        /// </summary>
        [JsonProperty("delta")]
        public int Delta { get; set; }

        /// <summary>
        /// One of <see cref="DriftStatus"/>.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; } = "";

        /// <summary>
        /// Whether the standard requires the asset. A missing optional asset is not a fault.
        /// </summary>
        [JsonProperty("is_required")]
        public bool IsRequired { get; set; }
    }

    /// <summary>
    /// The values of <see cref="DriftLine.Status"/>.
    /// </summary>
    public static class DriftStatus
    {
        public const string Match = "match";
        public const string Short = "short";
        public const string Over = "over";
        public const string Unexpected = "unexpected";
    }

    /// <summary>
    /// The snapshot made by <see cref="ProjectResource.InstantiateAsync"/>.
    /// </summary>
    public class InstantiateResult
    {
        [JsonProperty("snapshot")]
        public SnapshotDetail Snapshot { get; set; } = null!;

        [JsonProperty("prototype")]
        public PrototypeReference Prototype { get; set; } = null!;

        [JsonProperty("instances_created")]
        public int InstancesCreated { get; set; }
    }
}
