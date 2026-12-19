using NLog;
using Stylet;
using SyncTrayzor.Pages.FileVersions;
using SyncTrayzor.Services.ExplorerIntegration;
using System;

namespace SyncTrayzor.Services.FileVersions
{
    public interface IFileVersionsLauncher
    {
        /// <summary>
        /// Opens a window listing Syncthing's versions of the given file, or of everything beneath the given directory.
        /// Must be called on the UI thread.
        /// </summary>
        void Show(string path, FolderPath folderPath);
    }

    public class FileVersionsLauncher : IFileVersionsLauncher
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private readonly IWindowManager windowManager;
        private readonly Func<FileVersionsViewModel> viewModelFactory;

        public FileVersionsLauncher(IWindowManager windowManager, Func<FileVersionsViewModel> viewModelFactory)
        {
            this.windowManager = windowManager;
            this.viewModelFactory = viewModelFactory;
        }

        public void Show(string path, FolderPath folderPath)
        {
            logger.Info("Showing Syncthing versions for {0}", path);
            var vm = viewModelFactory();
            vm.TargetPath = path;
            vm.FolderPath = folderPath;
            windowManager.ShowWindow(vm);
        }
    }
}
