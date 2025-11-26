using DocumentFormat.OpenXml.InkML;
using Microsoft.Playwright;
using Newtonsoft.Json;
using RapidLEI.AppConfig;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TrueMedLIS.AppConfig;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.UserAuthentication.Stage_Login;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    /// <summary>
    /// Coordinates execution of all client workflows using a single shared browser instance.
    /// Each client runs in an isolated browser context to avoid session interference.
    /// 
    /// </summary>
    public static class ClientExecutionRunner
    {
        private static readonly string ClientsRoot =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Tests\Configs\Clients");

        private static bool isLoggedIn = false;

        /// <summary>
        /// Executes all enabled client workflows using a single shared browser instance.
        /// Each client runs in its own isolated browser context, and each process/stage/variation executes
        /// in a separate page within that context.
        ///
        /// Steps:
        /// 1- Discovers all clients from the Configs/Clients directory.
        /// 2- Loads each client’s configuration and process mapping JSON files.
        ///    Note: If required files (ProcessMapping.json or ClientConfig.json) are missing, execution for that client is skipped.
        /// 3- Creates isolated browser contexts per client to avoid session overlap.
        /// 4- Iterates through all enabled processes, stages, and variations.
        /// 5- Dynamically invokes each Variation.Execute(IPage, ClientConfigSettingsModel).
        ///
        /// ✅ Result: Executes complete end-to-end workflows for all configured clients.
        /// </summary>
        public static async Task ExecuteAllClientsAsync(IEnumerable<string>? clientFilter = null,IEnumerable<string>? processFilter = null)
        {
            if (Setup.Browser == null)
                throw new InvalidOperationException("Browser not initialized. Ensure Setup.SetupMethod() was called before execution.");

            var clients = Directory.GetDirectories(ClientsRoot)
                .Where(c => clientFilter == null || clientFilter.Contains(Path.GetFileName(c)));

            foreach (var clientDir in clients)
            {
                var clientName = Path.GetFileName(clientDir);
                var clientConfigPath = Path.Combine(clientDir, "ClientConfigSettings.json");
                var mappingPath = Path.Combine(clientDir, "ProcessMapping.json");

                if (!File.Exists(clientConfigPath) || !File.Exists(mappingPath))
                {
                    Console.WriteLine($"⚠️ Skipping {clientName} — missing ClientConfig or ProcessMapping.");
                    continue;
                }

                var clientConfig = JsonConvert.DeserializeObject<ClientConfigSettingsModel>(File.ReadAllText(clientConfigPath));
                var processMappings = JsonConvert.DeserializeObject<List<ProcessMappingModel>>(File.ReadAllText(mappingPath));

                if (clientConfig == null || processMappings == null)
                {
                    Console.WriteLine($"⚠️ Skipping {clientName} — invalid configuration format.");
                    continue;
                }

                // Apply process filter if provided
                var filteredProcesses = processMappings
                    .Where(p => p.Enabled && (processFilter == null || processFilter.Contains(p.ProcessName)))
                    .ToList();

                if (!filteredProcesses.Any())
                {
                    Console.WriteLine($"⚠️ No enabled processes for client {clientName} after filtering.");
                    continue;
                }

                await ExecuteClientAsync(clientName, clientConfig, filteredProcesses);
            }
        }

        /// <summary>
        /// Executes all processes and variations for a client.
        /// </summary>
        public static async Task ExecuteClientAsync(string clientName, ClientConfigSettingsModel clientConfig, List<ProcessMappingModel> processes)
        {
            Console.WriteLine($"🏁 Starting execution for client: {clientName}");

            isLoggedIn = false;     //First Reset login state per client


            // Create a new browser context for this client
            var clientContext = await Setup.Browser!.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            });

            var page = await clientContext.NewPageAsync();

            try
            {
                foreach (var process in processes.Where(p => p.Enabled))
                {
                    Console.WriteLine($"⚙️ Running process: {process.ProcessName}");

                    foreach (var stage in process.Stages.Where(s => s.Enabled))
                    {
                        foreach (var variation in stage.Variations.Where(v => v.Enabled))
                        {
                            try
                            {
                                Console.WriteLine($"➡️ {clientName} | {process.ProcessName} | {stage.StageName} | {variation.Name}");

                                // Execute the variation
                                await ExecuteVariationAsync(page, clientConfig, process.ProcessName, stage.StageName, variation.Name);
                            }
                            catch (Exception ex)
                            {
                                string msg = $"❌ Variation failed: Client={clientName}, Process={process.ProcessName}, Stage={stage.StageName}, Variation={variation.Name} | Error: {ex.Message}";
                                Console.WriteLine(msg);

                                // Stop execution immediately by rethrowing with context
                                throw new Exception(msg, ex);
                            }
                        }
                    }
                }

                Console.WriteLine($"✅ Completed execution for client: {clientName}");
            }
            finally
            {
                await clientContext.CloseAsync();
            }
        }

        /// <summary>
        /// Executes a specified variation for a given process and stage, including optional role-based login.
        /// </summary>
        private static async Task ExecuteVariationAsync(IPage page, ClientConfigSettingsModel clientConfig, string processName, string stageName, string variationName)
        {
            // Build full class name
            string classFullName = $"TrueMedLIS.Tests.Processes.{processName}.Stage_{stageName}.Variation_{variationName}";

            // Get type
            Type type = Type.GetType(classFullName)
                        ?? throw new Exception($"Variation class not found: {classFullName}");

            // Find constructor with (IPage, ClientConfigSettingsModel)
            ConstructorInfo? ctor = type.GetConstructor(new Type[] { typeof(IPage), typeof(ClientConfigSettingsModel) });

            if (ctor == null)
                throw new Exception($"No constructor found with (IPage, ClientConfigSettingsModel) in {classFullName}");

            // Create instance using the parameterized constructor
            object instance = ctor.Invoke(new object?[] { page, clientConfig })!;

            // Find Execute() method (no parameters)
            MethodInfo? executeMethod = type.GetMethod("Execute");
            if (executeMethod == null)
                throw new Exception($"Execute() method not found in {classFullName}");

            // Get login info from variation properties if defined
            var loginRoleProp = type.GetProperty("LoginRole");
            var loginUserTypeProp = type.GetProperty("LoginUserType");

            if (!isLoggedIn && loginRoleProp != null && loginUserTypeProp != null)
            {
                string loginRole = loginRoleProp.GetValue(instance)?.ToString() ?? "";
                string loginUserType = loginUserTypeProp.GetValue(instance)?.ToString() ?? "";

                if (!string.IsNullOrEmpty(loginRole) && !string.IsNullOrEmpty(loginUserType))
                {
                    var loginHelper = new Variation_LoginAsCustomRole(page);
                    await loginHelper.ExecuteLoginAsCustomRoleAsync(clientConfig, loginRole, loginUserType);
                    isLoggedIn = true; // prevent relogin for subsequent variations
                }
            }

            // Invoke Execute()
            object? result = executeMethod.Invoke(instance, null);


            if (result is Task task)
                await task;
        }
    }
}
