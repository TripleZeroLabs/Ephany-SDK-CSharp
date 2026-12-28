using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// The definition of a custom field that assets or their instances can have.
    /// </summary>
    public class AssetAttribute
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The key used in custom fields: lowercase letters, digits and underscores.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        /// <summary>
        /// One of <see cref="AttributeScope"/>.
        /// </summary>
        [JsonProperty("scope")]
        public string Scope { get; set; } = "";

        /// <summary>
        /// One of <see cref="AttributeDataType"/>.
        /// </summary>
        [JsonProperty("data_type")]
        public string DataType { get; set; } = "";

        /// <summary>
        /// One of <see cref="AttributeUnitType"/>: a Revit SpecTypeId, or "none".
        /// </summary>
        [JsonProperty("unit_type")]
        public string UnitType { get; set; } = "";

        /// <summary>
        /// The allowed values, for a choice type.
        /// </summary>
        [JsonProperty("choices")]
        public List<AssetAttributeChoice> Choices { get; set; } = new List<AssetAttributeChoice>();
    }

    /// <summary>
    /// What can be written to an <see cref="AssetAttribute"/>. <see cref="Name"/> is required to create one.
    /// </summary>
    public class AssetAttributeInput : ResourceInput
    {
        public string? Name { get => Get<string?>("name"); set => Set("name", value); }

        /// <summary>
        /// One of <see cref="AttributeScope"/>.
        /// </summary>
        public string? Scope { get => Get<string?>("scope"); set => Set("scope", value); }

        /// <summary>
        /// One of <see cref="AttributeDataType"/>. Changing a choice type to another type deletes its choices.
        /// </summary>
        public string? DataType { get => Get<string?>("data_type"); set => Set("data_type", value); }

        /// <summary>
        /// One of <see cref="AttributeUnitType"/>.
        /// </summary>
        public string? UnitType { get => Get<string?>("unit_type"); set => Set("unit_type", value); }
    }

    /// <summary>
    /// One allowed value of a choice attribute.
    /// </summary>
    public class AssetAttributeChoice
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; } = "";

        /// <summary>
        /// Lower numbers come first.
        /// </summary>
        [JsonProperty("order")]
        public int Order { get; set; }
    }

    /// <summary>
    /// What can be written to an <see cref="AssetAttributeChoice"/>. <see cref="AttributeId"/> and
    /// <see cref="Value"/> are required to create one.
    /// </summary>
    public class AssetAttributeChoiceInput : ResourceInput
    {
        /// <summary>
        /// The attribute the choice belongs to. Fixed once the choice exists.
        /// </summary>
        public int? AttributeId { get => Get<int?>("attribute"); set => Set("attribute", value); }

        public string? Value { get => Get<string?>("value"); set => Set("value", value); }

        public int? Order { get => Get<int?>("order"); set => Set("order", value); }
    }

    /// <summary>
    /// Which records an attribute applies to.
    /// </summary>
    public static class AttributeScope
    {
        public const string AssetType = "type";
        public const string Instance = "instance";
        public const string Both = "both";
    }

    /// <summary>
    /// The kind of value an attribute holds.
    /// </summary>
    public static class AttributeDataType
    {
        public const string Text = "str";
        public const string Integer = "int";
        public const string Decimal = "float";
        public const string Boolean = "bool";
        public const string Choice = "choice";
        public const string MultiChoice = "multi_choice";
    }

    /// <summary>
    /// What an attribute measures, as a Revit SpecTypeId.
    /// </summary>
    public static class AttributeUnitType
    {
        public const string None = "none";
        public const string Length = "autodesk.spec.aec:length-2.0.0";
        public const string Distance = "autodesk.spec.aec:distance-1.0.0";
        public const string Area = "autodesk.spec.aec:area-2.0.0";
        public const string Volume = "autodesk.spec.aec:volume-2.0.0";
        public const string Mass = "autodesk.spec.aec:mass-2.0.0";
        public const string Density = "autodesk.spec.aec:massDensity-2.0.0";
        public const string Angle = "autodesk.spec.aec:angle-2.0.0";
        public const string Slope = "autodesk.spec.aec:slope-2.0.0";
        public const string Number = "autodesk.spec.aec:number-2.0.0";
    }
}
