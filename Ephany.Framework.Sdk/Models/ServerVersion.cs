using Newtonsoft.Json;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// The Ephany Framework release a server runs.
    /// </summary>
    public class ServerVersion
    {
        /// <summary>
        /// The release number, MAJOR.MINOR.PATCH (e.g., "0.4.0").
        /// </summary>
        [JsonProperty("version")]
        public string Version { get; set; }

        /// <summary>
        /// The short hash of the running code, or null if the server does not know it.
        /// </summary>
        [JsonProperty("commit")]
        public string? Commit { get; set; }
    }
}
