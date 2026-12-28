using System;
using System.IO;

namespace Ephany.Framework.Sdk.Models
{
    /// <summary>
    /// A file to send to the API. It can be sent once: its stream is closed afterwards.
    /// </summary>
    public class FileUpload
    {
        public FileUpload(string fileName, Stream content)
        {
            FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
            Content = content ?? throw new ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// The file's name, with its extension and without a folder.
        /// </summary>
        public string FileName { get; }

        public Stream Content { get; }

        /// <summary>
        /// Opens a file on disk for sending.
        /// </summary>
        public static FileUpload FromPath(string path) => new FileUpload(Path.GetFileName(path), File.OpenRead(path));
    }
}
