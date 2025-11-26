using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    /// <summary>
    /// Responsible for loading configuration files for all clients.
    /// Scans the Clients directory, reads each ClientConfigSettings.json,
    /// and stores them as a collection of environment configurations.
    /// </summary>
    public class ClientConfigSettingsLoader
    {
        private readonly Dictionary<string, ClientConfigSettingsModel> _clientConfigs = new();

        /// <summary>
        /// Loads all client configuration files from the Clients directory.
        /// </summary>
        public void Initialize()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string clientsDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Tests\Configs\Clients"));

            if (!Directory.Exists(clientsDir))
                throw new DirectoryNotFoundException($"Clients directory not found at: {clientsDir}");

            string[] clientFolders = Directory.GetDirectories(clientsDir);

            foreach (string clientFolder in clientFolders)
            {
                string clientName = Path.GetFileName(clientFolder);
                string configFilePath = Path.Combine(clientFolder, "ClientConfigSettings.json");

                if (!File.Exists(configFilePath))
                {
                    Console.WriteLine($"⚠️ Skipping {clientName}: ClientConfigSettings.json not found.");
                    continue;
                }

                try
                {
                    string json = File.ReadAllText(configFilePath);
                    var config = JsonConvert.DeserializeObject<ClientConfigSettingsModel>(json);

                    if (config == null)
                    {
                        Console.WriteLine($"⚠️ Failed to deserialize configuration for {clientName}.");
                        continue;
                    }

                    _clientConfigs[clientName] = config;
                    Console.WriteLine($"✅ Loaded configuration for client: {clientName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error loading config for {clientName}: {ex.Message}");
                }
            }

            if (_clientConfigs.Count == 0)
                throw new Exception("No valid client configurations were loaded.");
        }

        /// <summary>
        /// Retrieves configuration for a specific client.
        /// </summary>
        public ClientConfigSettingsModel GetClientConfig(string clientName)
        {
            if (_clientConfigs.TryGetValue(clientName, out var config))
                return config;

            throw new KeyNotFoundException($"Configuration for client '{clientName}' not found. Make sure it's loaded.");
        }

        /// <summary>
        /// Returns all loaded client configurations.
        /// </summary>
        public IReadOnlyDictionary<string, ClientConfigSettingsModel> GetAllClientConfigs() => _clientConfigs;
    }
}