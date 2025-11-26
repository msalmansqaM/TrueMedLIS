using Newtonsoft.Json;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    /// <summary>
    /// Responsible for loading all clients' metadata JSON files.
    /// Each client should have a folder containing its MetaData JSON files.
    /// </summary>
    public class MetaDataLoader
    {
        private static readonly Dictionary<string, MetaDataModel> _metaDataStore = new();

        /// <summary>
        /// Loads all MetaData JSON files from the specified directory.
        /// </summary>
        /// <param name="clientsRootDirectory">Root directory containing client folders.</param>
        public void Initialize(string? clientsRootDirectory = null)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dir = clientsRootDirectory ?? Path.Combine(baseDir, @"..\..\..\Tests\Configs\Clients");

            if (!Directory.Exists(dir))
                throw new DirectoryNotFoundException($"Clients directory not found at: {dir}");

            var clientFolders = Directory.GetDirectories(dir);

            foreach (var clientFolder in clientFolders)
            {
                string clientName = Path.GetFileName(clientFolder);
                var jsonFiles = Directory.GetFiles(clientFolder, "*.json", SearchOption.TopDirectoryOnly);

                foreach (var file in jsonFiles)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var processCollection = JsonConvert.DeserializeObject<ProcessCollection>(json);

                        if (processCollection == null || processCollection.Processes.Count == 0)
                        {
                            Console.WriteLine($"⚠️ No metadata found in file: {file}");
                            continue;
                        }

                        foreach (var process in processCollection.Processes)
                        {
                            string key = $"{clientName}_{process.ProcessName}";
                            _metaDataStore[key] = process;
                            Console.WriteLine($"✅ Loaded metadata for: {key}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error loading metadata file '{file}': {ex.Message}");
                    }
                }
            }

            if (_metaDataStore.Count == 0)
                throw new Exception("No client metadata loaded. Ensure JSON files exist and are valid.");
        }


        /// <summary>
        /// Returns all loaded client metadata.
        /// </summary>
        public static IReadOnlyDictionary<string, MetaDataModel> GetAllMetaData() => _metaDataStore;
    }
}
