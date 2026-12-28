using Newtonsoft.Json;
using System;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A user's membership of a workspace.
    /// </summary>
    public class Member
    {
        /// <summary>
        /// The unique database identifier of the membership (not of the user).
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public int UserId { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; } = "";

        [JsonProperty("email")]
        public string Email { get; set; } = "";

        /// <summary>
        /// One of <see cref="WorkspaceRole"/>.
        /// </summary>
        [JsonProperty("role")]
        public string Role { get; set; } = "";

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// What a member of a workspace may do: read, change content, or also manage members.
    /// </summary>
    public static class WorkspaceRole
    {
        public const string Viewer = "viewer";
        public const string Editor = "editor";
        public const string Admin = "admin";
    }
}
