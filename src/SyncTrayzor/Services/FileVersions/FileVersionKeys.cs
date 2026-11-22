using System;

namespace SyncTrayzor.Services.FileVersions
{
    public static class FileVersionKeys
    {
        /// <summary>
        /// Returns true if a key of GET /rest/folder/versions (a folder-relative path, using the OS separator)
        /// is the given relative path (as produced by FolderPathResolver, using '/'), or lies beneath it.
        /// An empty relative path (the folder root) matches everything.
        /// </summary>
        public static bool Matches(string versionKey, string relativePath)
        {
            if (String.IsNullOrEmpty(relativePath))
                return true;

            var key = versionKey.Replace('\\', '/');
            var path = relativePath.Replace('\\', '/').TrimEnd('/');
            return String.Equals(key, path, StringComparison.OrdinalIgnoreCase) ||
                key.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase);
        }
    }
}
