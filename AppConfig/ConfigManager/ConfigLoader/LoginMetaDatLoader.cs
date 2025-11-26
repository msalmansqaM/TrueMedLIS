using Newtonsoft.Json;
using System;
using System.IO;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    public class LoginMetaDatLoader
    {
        private static LoginMetaDataModel? _loginMetaData;

        /// <summary>
        /// Loads the Login metadata JSON from Shared/Resources/LoginMetaData.json
        /// </summary>
        public void Initialize()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string jsonPath = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Tests\Shared\Resources\LoginMetaData.json"));

            if (!File.Exists(jsonPath))
                throw new FileNotFoundException($"Login metadata JSON not found at: {jsonPath}");

            try
            {
                string json = File.ReadAllText(jsonPath);
                _loginMetaData = JsonConvert.DeserializeObject<LoginMetaDataModel>(json);

                if (_loginMetaData?.Processes == null)
                    throw new Exception("Failed to deserialize login metadata JSON or no processes found.");

                Console.WriteLine("✅ Login metadata loaded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading LoginMetaData.json: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Returns the loaded Login metadata
        /// </summary>
        public LoginMetaDataModel GetLoginMetaData()
        {
            if (_loginMetaData == null)
                throw new InvalidOperationException("Login metadata not initialized. Call Initialize() first.");

            return _loginMetaData;
        }
    }
}
