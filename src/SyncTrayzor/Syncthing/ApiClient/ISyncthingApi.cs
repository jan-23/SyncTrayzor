using RestEase;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SyncTrayzor.Syncthing.ApiClient
{
    public interface ISyncthingApi
    {
        [Header("X-API-Key")]
        string ApiKey { get; set; }

        [Get("/rest/events")]
        Task<List<Event>> FetchEventsAsync(int since, string events, CancellationToken cancellationToken);

        [Get("/rest/events")]
        Task<List<Event>> FetchEventsLimitAsync(int since, int limit, string events, CancellationToken cancellationToken);

        [Get("/rest/config")]
        Task<Config> FetchConfigAsync();

        [Post("/rest/system/shutdown")]
        Task ShutdownAsync();

        [Post("/rest/db/scan")]
        Task ScanAsync(string folder, string sub);

        [Get("/rest/system/status")]
        Task<SystemInfo> FetchSystemInfoAsync(CancellationToken cancellationToken);

        [Get("/rest/system/connections")]
        Task<Connections> FetchConnectionsAsync(CancellationToken cancellationToken);

        [Get("/rest/system/version")]
        Task<SyncthingVersion> FetchVersionAsync(CancellationToken cancellationToken);

        [Post("/rest/system/restart")]
        Task RestartAsync();

        [Get("/rest/db/status")]
        Task<FolderStatus> FetchFolderStatusAsync(string folder, CancellationToken cancellationToken);

        [Get("/rest/system/debug")]
        Task<DebugFacilitiesSettings> FetchDebugFacilitiesAsync();

        [Post("/rest/system/debug")]
        Task SetDebugFacilitiesAsync(string enable, string disable);

        [Post("/rest/system/pause")]
        Task PauseDeviceAsync(string device);

        [Post("/rest/system/resume")]
        Task ResumeDeviceAsync(string device);

        [Patch("/rest/config/folders/{id}")]
        Task PatchFolderAsync([Path] string id, [Body] object patch);

        [Get("/rest/db/ignores")]
        Task<Ignores> FetchIgnoresAsync(string folder, CancellationToken cancellationToken);

        [Post("/rest/db/ignores")]
        Task<Ignores> SetIgnoresAsync(string folder, [Body] Ignores ignores, CancellationToken cancellationToken);

        [Get("/rest/db/file")]
        Task<DbFile> FetchFileAsync(string folder, string file, CancellationToken cancellationToken);

        [Get("/rest/db/browse")]
        Task<List<TreeEntry>> BrowseAsync(string folder, string prefix, int levels, string dirsonly, CancellationToken cancellationToken);

        [Get("/rest/db/need")]
        Task<FolderNeed> FetchNeedAsync(string folder, int page, int perpage, CancellationToken cancellationToken);

        [Get("/rest/folder/versions")]
        Task<Dictionary<string, List<FileVersion>>> FetchFileVersionsAsync(string folder, CancellationToken cancellationToken);

        [Post("/rest/folder/versions")]
        Task<Dictionary<string, string>> RestoreFileVersionsAsync(string folder, [Body] Dictionary<string, DateTimeOffset> versions);
    }
}
