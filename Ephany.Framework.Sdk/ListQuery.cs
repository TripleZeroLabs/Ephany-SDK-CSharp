using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ephany.Framework.Sdk
{
    /// <summary>
    /// Narrows and sorts a list. Which filters and sort fields a resource has is in the API's own
    /// documentation, at /docs/ on the server; the API ignores ones it does not know.
    /// </summary>
    /// <example>
    /// <code>new ListQuery { Search = "store", Ordering = "-go_live_date" }.Where("status", "green")</code>
    /// </example>
    public class ListQuery
    {
        private readonly List<KeyValuePair<string, string>> _filters = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Keywords to search for.
        /// </summary>
        public string? Search { get; set; }

        /// <summary>
        /// The field to sort by, with a leading "-" for descending. Separate several with commas.
        /// </summary>
        public string? Ordering { get; set; }

        /// <summary>
        /// Adds a filter (e.g., "status", "green" or "name__icontains", "rack").
        /// </summary>
        public ListQuery Where(string field, object value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            var text = value is bool flag
                ? (flag ? "true" : "false")
                : Convert.ToString(value, CultureInfo.InvariantCulture)!;
            _filters.Add(new KeyValuePair<string, string>(field, text));
            return this;
        }

        /// <summary>
        /// The query string, each part ending in "&amp;", or empty.
        /// </summary>
        internal string ToQueryString()
        {
            var query = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(Search)) Append(query, "search", Search!);
            if (!string.IsNullOrWhiteSpace(Ordering)) Append(query, "ordering", Ordering!);
            foreach (var filter in _filters) Append(query, filter.Key, filter.Value);
            return query.ToString();
        }

        private static void Append(StringBuilder query, string name, string value) =>
            query.Append(Uri.EscapeDataString(name)).Append('=').Append(Uri.EscapeDataString(value)).Append('&');
    }
}
