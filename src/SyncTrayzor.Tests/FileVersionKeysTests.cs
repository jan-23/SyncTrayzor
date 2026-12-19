using SyncTrayzor.Services.FileVersions;
using Xunit;

namespace SyncTrayzor.Tests
{
    public class FileVersionKeysTests
    {
        // Keys come from Syncthing with OS separators; relative paths come from FolderPathResolver with '/'
        [Theory]
        [InlineData(@"a.txt", "", true)]
        [InlineData(@"Sub\a.txt", "", true)]
        [InlineData(@"Sub\a.txt", "Sub/a.txt", true)]
        [InlineData(@"sub\A.TXT", "Sub/a.txt", true)]
        [InlineData(@"Sub\a.txt", "Sub", true)]
        [InlineData(@"Sub\deeper\a.txt", "Sub", true)]
        [InlineData(@"Sub\deeper\a.txt", "Sub/", true)]
        [InlineData(@"Subway\a.txt", "Sub", false)]
        [InlineData(@"Sub\a.txt.bak", "Sub/a.txt", false)]
        [InlineData(@"b.txt", "a.txt", false)]
        public void Matches(string key, string relativePath, bool expected)
        {
            Assert.Equal(expected, FileVersionKeys.Matches(key, relativePath));
        }
    }
}
