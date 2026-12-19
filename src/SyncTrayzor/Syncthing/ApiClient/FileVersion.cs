using Newtonsoft.Json;
using System;

namespace SyncTrayzor.Syncthing.ApiClient
{
    /// <summary>
    /// One archived version of a file, as returned by GET /rest/folder/versions
    /// </summary>
    public class FileVersion
    {
        [JsonProperty("versionTime")]
        public DateTimeOffset VersionTime { get; set; }

        [JsonProperty("modTime")]
        public DateTimeOffset ModTime { get; set; }

        [JsonProperty("size")]
        public long Size { get; set; }

        public override string ToString()
        {
            return $"<FileVersion VersionTime={VersionTime} ModTime={ModTime} Size={Size}>";
        }
    }
}
