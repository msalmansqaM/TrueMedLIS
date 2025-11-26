using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class FolderManager
    {
        private readonly string _downloadedFilesPath;

        public FolderManager(string? basePath = null)
        {
            _downloadedFilesPath = basePath!;
        }
        public void EnsureDownloadedFilesFolderExists()
        {
            if (string.IsNullOrEmpty(_downloadedFilesPath))
            {
                Console.WriteLine("FolderManager - EnsureDownloadedFilesFolderExists - _downloadedFilesPath environment variable is not set. Using default path.");
                return;
            }

            try
            {
                // Extract the directory from the downloadsFolderPath and create it if it doesn't exist
                string directory = Path.GetDirectoryName(_downloadedFilesPath) ?? "Directory Not Created";
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FolderManager - EnsureDownloadedFilesFolderExists - Error while creating the DownloadedFiles folder: {ex.Message}");
            }
        }
    }
}
