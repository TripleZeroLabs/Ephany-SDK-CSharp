using Newtonsoft.Json;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A user account.
    /// </summary>
    public class User
    {
        /// <summary>
        /// The unique database identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; } = "";

        [JsonProperty("email")]
        public string Email { get; set; } = "";

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = "";

        [JsonProperty("last_name")]
        public string LastName { get; set; } = "";

        [JsonProperty("settings")]
        public UserSettings Settings { get; set; } = null!;
    }

    /// <summary>
    /// The units a user sees measurements in.
    /// </summary>
    public class UserSettings
    {
        /// <summary>
        /// "mm", "cm", "m", "in" or "ft".
        /// </summary>
        [JsonProperty("length_unit")]
        public string LengthUnit { get; set; } = "";

        /// <summary>
        /// "sq_m" or "sq_ft".
        /// </summary>
        [JsonProperty("area_unit")]
        public string AreaUnit { get; set; } = "";

        /// <summary>
        /// "cu_m" or "cu_ft".
        /// </summary>
        [JsonProperty("volume_unit")]
        public string VolumeUnit { get; set; } = "";

        /// <summary>
        /// "kg" or "lb".
        /// </summary>
        [JsonProperty("mass_unit")]
        public string MassUnit { get; set; } = "";
    }

    /// <summary>
    /// What can be written to a <see cref="User"/>. <see cref="Username"/>, <see cref="Email"/> and
    /// <see cref="Password"/> are required to create one.
    /// </summary>
    public class UserInput : ResourceInput
    {
        public string? Username { get => Get<string?>("username"); set => Set("username", value); }

        public string? Email { get => Get<string?>("email"); set => Set("email", value); }

        public string? Password { get => Get<string?>("password"); set => Set("password", value); }

        public string? FirstName { get => Get<string?>("first_name"); set => Set("first_name", value); }

        public string? LastName { get => Get<string?>("last_name"); set => Set("last_name", value); }

        public UserSettingsInput? Settings { get => Get<UserSettingsInput?>("settings"); set => Set("settings", value); }
    }

    /// <summary>
    /// What can be written to <see cref="UserSettings"/>.
    /// </summary>
    public class UserSettingsInput : ResourceInput
    {
        /// <summary>
        /// "mm", "cm", "m", "in" or "ft".
        /// </summary>
        public string? LengthUnit { get => Get<string?>("length_unit"); set => Set("length_unit", value); }

        /// <summary>
        /// "sq_m" or "sq_ft".
        /// </summary>
        public string? AreaUnit { get => Get<string?>("area_unit"); set => Set("area_unit", value); }

        /// <summary>
        /// "cu_m" or "cu_ft".
        /// </summary>
        public string? VolumeUnit { get => Get<string?>("volume_unit"); set => Set("volume_unit", value); }

        /// <summary>
        /// "kg" or "lb".
        /// </summary>
        public string? MassUnit { get => Get<string?>("mass_unit"); set => Set("mass_unit", value); }
    }

    /// <summary>
    /// The answer to a successful login.
    /// </summary>
    public class LoginResult
    {
        /// <summary>
        /// Use with <see cref="EphanyClientOptions.AuthScheme.UserToken"/>.
        /// </summary>
        [JsonProperty("token")]
        public string Token { get; set; } = "";

        [JsonProperty("user_id")]
        public int UserId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; } = "";
    }
}
