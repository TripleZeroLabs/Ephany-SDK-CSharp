using System;
using System.Net;

namespace Ephany.Framework.Sdk
{
    /// <summary>
    /// The API answered a request with an error. The message includes the server's explanation. A
    /// refused credential throws <see cref="UnauthorizedAccessException"/> instead.
    /// </summary>
    public class EphanyApiException : Exception
    {
        public EphanyApiException(string message, HttpStatusCode statusCode, string responseBody) : base(message)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }

        /// <summary>
        /// The HTTP status: 400 for values the API rejects, 404 for a record that does not exist.
        /// </summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// The body of the answer. For a 400 it is usually JSON naming each rejected field.
        /// </summary>
        public string ResponseBody { get; }
    }
}
