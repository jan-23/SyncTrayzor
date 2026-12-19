using NLog;
using Stylet;
using SyncTrayzor.Localization;
using SyncTrayzor.Properties;
using SyncTrayzor.Services;
using SyncTrayzor.Services.ExplorerIntegration;
using SyncTrayzor.Services.FileVersions;
using SyncTrayzor.Syncthing;
using SyncTrayzor.Syncthing.ApiClient;
using SyncTrayzor.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace SyncTrayzor.Pages.FileVersions
{
    public class FileVersionViewModel
    {
        public string Key { get; }
        public string DisplayPath { get; }
        public DateTimeOffset VersionTime { get; }
        public string VersionTimeDisplay => VersionTime.LocalDateTime.ToString("g");
        public string ModTimeDisplay { get; }
        public string Size { get; }

        public FileVersionViewModel(string key, FileVersion version)
        {
            Key = key;
            DisplayPath = key.Replace('/', Path.DirectorySeparatorChar);
            VersionTime = version.VersionTime;
            ModTimeDisplay = version.ModTime.LocalDateTime.ToString("g");
            Size = FormatUtils.BytesToHuman(version.Size, 1);
        }
    }

    /// <summary>
    /// Lists the versions Syncthing's file versioning kept of a file, or of everything in a directory, and restores them
    /// </summary>
    public class FileVersionsViewModel : Screen
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private readonly ISyncthingManager syncthingManager;
        private readonly IWindowManager windowManager;
        private readonly IProcessStartProvider processStartProvider;
        private readonly CancellationTokenSource cts = new();

        public string TargetPath { get; set; }
        public FolderPath FolderPath { get; set; }

        public bool IsDirectory { get; private set; }
        public string FolderDisplay { get; private set; }
        public string CurrentFileDisplay { get; private set; }

        public bool IsLoading { get; private set; }
        public string StatusMessage { get; private set; }
        public bool HasStatusMessage => !String.IsNullOrEmpty(StatusMessage);

        public BindableCollection<FileVersionViewModel> Versions { get; } = new();

        public FileVersionsViewModel(ISyncthingManager syncthingManager, IWindowManager windowManager, IProcessStartProvider processStartProvider)
        {
            this.syncthingManager = syncthingManager;
            this.windowManager = windowManager;
            this.processStartProvider = processStartProvider;
        }

        protected override void OnInitialActivate()
        {
            var name = Path.GetFileName(TargetPath.TrimEnd(Path.DirectorySeparatorChar));
            DisplayName = Localizer.F(Resources.FileVersionsView_Title, String.IsNullOrEmpty(name) ? TargetPath : name);
            IsDirectory = Directory.Exists(TargetPath);

            var label = syncthingManager.Folders.TryFetchById(FolderPath.FolderId, out var folder) ? folder.Label : FolderPath.FolderId;
            FolderDisplay = Localizer.F(Resources.FileVersionsView_Folder, label, FolderPath.Root);

            _ = LoadAsync();
        }

        protected override void OnClose()
        {
            cts.Cancel();
        }

        public bool CanReload => !IsLoading;
        public Task Reload() => LoadAsync();

        private async Task LoadAsync()
        {
            if (IsLoading)
                return;

            IsLoading = true;
            Versions.Clear();
            UpdateCurrentFileDisplay();

            try
            {
                if (syncthingManager.State != SyncthingState.Running)
                {
                    StatusMessage = Resources.FileVersionsView_SyncthingNotRunning;
                    return;
                }

                StatusMessage = Resources.FileVersionsView_Loading;
                var allVersions = await syncthingManager.FetchFileVersionsAsync(FolderPath.FolderId, cts.Token);

                var versions = allVersions
                    .Where(x => FileVersionKeys.Matches(x.Key, FolderPath.RelativePath))
                    .SelectMany(x => x.Value.Select(v => new FileVersionViewModel(x.Key, v)))
                    .OrderBy(x => x.DisplayPath, StringComparer.CurrentCultureIgnoreCase)
                    .ThenByDescending(x => x.VersionTime)
                    .ToList();

                Versions.AddRange(versions);
                StatusMessage = versions.Count == 0 ? Resources.FileVersionsView_NoVersions : null;
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                // Window closed
            }
            catch (Exception e) when (e is HttpRequestException || e is RestEase.ApiException || e is TaskCanceledException || e is InvalidOperationException)
            {
                logger.Warn(e, "Failed to load versions for {0}", TargetPath);
                StatusMessage = Localizer.F(Resources.FileVersionsView_LoadFailed, ErrorMessage(e));
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void UpdateCurrentFileDisplay()
        {
            if (IsDirectory)
            {
                CurrentFileDisplay = null;
                return;
            }

            var info = new FileInfo(TargetPath);
            CurrentFileDisplay = info.Exists
                ? Localizer.F(Resources.FileVersionsView_CurrentFile, info.LastWriteTime.ToString("g"), FormatUtils.BytesToHuman(info.Length, 1))
                : Resources.FileVersionsView_CurrentFileMissing;
        }

        public async Task Restore(FileVersionViewModel version)
        {
            if (version == null || IsLoading)
                return;

            var result = windowManager.ShowMessageBox(
                Localizer.F(Resources.FileVersionsView_ConfirmRestore_Message, version.DisplayPath, version.VersionTimeDisplay),
                Resources.FileVersionsView_ConfirmRestore_Title,
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var errors = await syncthingManager.RestoreFileVersionsAsync(FolderPath.FolderId,
                    new Dictionary<string, DateTimeOffset>() { [version.Key] = version.VersionTime });

                if (errors.TryGetValue(version.Key, out var error) && !String.IsNullOrEmpty(error))
                    ShowRestoreError(version, error);
            }
            catch (Exception e) when (e is HttpRequestException || e is RestEase.ApiException || e is TaskCanceledException || e is InvalidOperationException)
            {
                logger.Warn(e, "Failed to restore {0} @ {1}", version.Key, version.VersionTime);
                ShowRestoreError(version, ErrorMessage(e));
            }

            await LoadAsync();
        }

        public void ShowInFolder()
        {
            if (IsDirectory)
                processStartProvider.ShowFolderInExplorer(TargetPath);
            else if (File.Exists(TargetPath))
                processStartProvider.ShowFileInExplorer(TargetPath);
            else if (Path.GetDirectoryName(TargetPath) is { } parent && Directory.Exists(parent))
                processStartProvider.ShowFolderInExplorer(parent);
        }

        public void Close()
        {
            RequestClose();
        }

        private void ShowRestoreError(FileVersionViewModel version, string error)
        {
            windowManager.ShowMessageBox(
                Localizer.F(Resources.FileVersionsView_RestoreFailed_Message, version.DisplayPath, error),
                Resources.FileVersionsView_RestoreFailed_Title,
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private static string ErrorMessage(Exception e)
        {
            // Syncthing returns the reason (e.g. "folder has no versioner") as the response body
            if (e is RestEase.ApiException apiException && !String.IsNullOrWhiteSpace(apiException.Content))
                return apiException.Content.Trim();
            return e.Message;
        }
    }
}
