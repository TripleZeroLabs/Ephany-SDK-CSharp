using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// Values to write to the API. Only the properties you assign are sent, so an update leaves the
    /// others as they are. Assigning null is different from not assigning: it clears the value.
    /// </summary>
    [JsonConverter(typeof(ResourceInputConverter))]
    public abstract class ResourceInput
    {
        private const string DateFormat = "yyyy-MM-dd";

        internal Dictionary<string, object?> Values { get; } = new Dictionary<string, object?>();

        private protected T Get<T>(string name) => Values.TryGetValue(name, out var value) ? (T)value! : default!;

        private protected void Set(string name, object? value) => Values[name] = value;

        private protected DateTime? GetDate(string name) =>
            Get<string?>(name) is string text ? DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture) : (DateTime?)null;

        private protected void SetDate(string name, DateTime? value) =>
            Set(name, value?.ToString(DateFormat, CultureInfo.InvariantCulture));
    }

    internal class ResourceInputConverter : JsonConverter
    {
        public override bool CanRead => false;

        public override bool CanConvert(Type objectType) => typeof(ResourceInput).IsAssignableFrom(objectType);

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
            serializer.Serialize(writer, ((ResourceInput)value!).Values);

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Keeps date-only values free of a time when a model is written back out as JSON.
    /// </summary>
    internal class DateOnlyConverter : Newtonsoft.Json.Converters.IsoDateTimeConverter
    {
        public DateOnlyConverter() => DateTimeFormat = "yyyy-MM-dd";
    }
}
