using Newtonsoft.Json;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    public class ProcessMappingLoader
    {
        // Key format: ClientName_ProcessName
        private readonly Dictionary<string, ProcessMappingModel> _processMappings = new();

        /// <summary>
        /// Loads process mapping JSON files for each client folder.
        /// </summary>
        /// <param name="clientsRootDirectory">Root directory containing client folders.</param>
        public void Initialize(string? clientsRootDirectory = null)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string rootDir = clientsRootDirectory ?? Path.Combine(baseDir, @"..\..\..\Tests\Configs\Clients");

            if (!Directory.Exists(rootDir))
                throw new DirectoryNotFoundException($"Clients root directory not found: {rootDir}");

            var clientFolders = Directory.GetDirectories(rootDir);

            foreach (var clientFolder in clientFolders)
            {
                string clientName = Path.GetFileName(clientFolder);
                var jsonFiles = Directory.GetFiles(clientFolder, "*.json", SearchOption.TopDirectoryOnly);

                foreach (var file in jsonFiles)
                {
                    // Only load ProcessMapping.json files
                    if (!Path.GetFileName(file).Equals("ProcessMapping.json", StringComparison.OrdinalIgnoreCase))
                        continue;

                    try
                    {
                        string json = File.ReadAllText(file);
                        var processes = JsonConvert.DeserializeObject<List<ProcessMappingModel>>(json);

                        if (processes == null || processes.Count == 0)
                        {
                            Console.WriteLine($"⚠️ No process found in file: {file}");
                            continue;
                        }

                        foreach (var process in processes)
                        {
                            string key = $"{clientName}_{process.ProcessName}";
                            _processMappings[key] = process;
                            Console.WriteLine($"✅ Loaded process: {key}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error loading process file '{file}': {ex.Message}");
                    }
                }
            }

            if (_processMappings.Count == 0)
                throw new Exception("No process mappings loaded. Ensure JSON files exist and are valid.");
        }

        /// <summary>
        /// Retrieves a process mapping for a specific client and process.
        /// </summary>
        public ProcessMappingModel GetProcessMapping(string clientName, string processName)
        {
            string key = $"{clientName}_{processName}";
            if (_processMappings.TryGetValue(key, out var process))
                return process;

            throw new KeyNotFoundException($"Process mapping not found for client '{clientName}', process '{processName}'.");
        }

        /// <summary>
        /// Returns all loaded process mappings.
        /// </summary>
        public IReadOnlyDictionary<string, ProcessMappingModel> GetAllProcessMappings() => _processMappings;
    }
}
