using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SyncTrayzor.Syncthing.ApiClient;
using Xunit;

namespace SyncTrayzor.Tests
{
    public class FileVersionJsonTests
    {
        // Shape of GET /rest/folder/versions: Go time.Time marshals as RFC 3339
        private const string sampleResponse = """
            {
              "Sub\\a.txt": [
                { "versionTime": "2026-11-22T10:15:30+01:00", "modTime": "2026-11-21T08:00:00+01:00", "size": 1234 }
              ]
            }
            """;

        [Fact]
        public void DeserializesVersions_KeepingOffset()
        {
            var versions = JsonConvert.DeserializeObject<Dictionary<string, List<FileVersion>>>(sampleResponse);

            var version = Assert.Single(versions[@"Sub\a.txt"]);
            Assert.Equal(new DateTimeOffset(2026, 11, 22, 10, 15, 30, TimeSpan.FromHours(1)), version.VersionTime);
            Assert.Equal(TimeSpan.FromHours(1), version.VersionTime.Offset);
            Assert.Equal(1234, version.Size);
        }

        [Fact]
        public void SerializesRestoreRequest_AsRfc3339()
        {
            var versions = JsonConvert.DeserializeObject<Dictionary<string, List<FileVersion>>>(sampleResponse);
            var request = new Dictionary<string, DateTimeOffset> { [@"Sub\a.txt"] = versions[@"Sub\a.txt"][0].VersionTime };

            // POST /rest/folder/versions unmarshals map[string]time.Time, which needs RFC 3339
            Assert.Equal("{\"Sub\\\\a.txt\":\"2026-11-22T10:15:30+01:00\"}", JsonConvert.SerializeObject(request));
        }
    }
}
