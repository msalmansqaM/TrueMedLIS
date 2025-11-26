using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Playwright;
using Newtonsoft.Json;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Shared.Helpers;

namespace TrueMedLIS.Tests.ProcessExecutor
{
    /// <summary>
    /// Makes each test-case run in parallel.
    /// This will execute all processes for each client in parallel, as long as:
    /// EnableParallelExecution = true in your global config.
    /// ClientExecutionRunner supports running browser contexts in parallel.
    /// </summary>
    [TestFixture]
    [Parallelizable(ParallelScope.Children)]
    public class ClientWorkflowTests
    {
        // Executes all clients and all enabled processes using a single browser instance.
        [Test]
        public async Task RunAllClients()
        {
            await ClientExecutionRunner.ExecuteAllClientsAsync(
                processFilter: SkipUserAuthentication(null)
            );
        }

        // Allows targeted execution for specific clients and processes.
        [Test]
        public async Task RunSubsetClients()
        {
            await ClientExecutionRunner.ExecuteAllClientsAsync(
                clientFilter: new[] { "BioGalaxyLabs" },
                processFilter: SkipUserAuthentication(new[] { "CreateLaboratoryRequisition" })
            );
        }

        //-------------------------------------------------------------------------------------------
        /// <summary>
        /// Reads all clients from Configs/Clients and enabled processes from ProcessMapping.json.
        /// Skips the UserAuthentication process automatically.
        /// Returns TestCaseData per client/process combination.
        /// </summary>
        public static IEnumerable<TestCaseData> GetClientProcesses()
        {
            var allClients = Directory.GetDirectories(@"..\..\..\Tests\Configs\Clients");

            foreach (var clientDir in allClients)
            {
                var clientName = Path.GetFileName(clientDir);
                var mappingPath = Path.Combine(clientDir, "ProcessMapping.json");
                if (!File.Exists(mappingPath)) continue;

                var processes = JsonConvert.DeserializeObject<List<ProcessMappingModel>>(File.ReadAllText(mappingPath));
                if (processes == null) continue;

                foreach (var process in processes.Where(p => p.Enabled && !p.ProcessName.Equals("UserAuthentication", StringComparison.OrdinalIgnoreCase)))
                {
                    yield return new TestCaseData(clientName, process.ProcessName)
                        .SetName($"Client: {clientName} > Process: {process.ProcessName}");
                }
            }
        }

        /// <summary>
        /// Executes specific client + process combination.
        /// Skips UserAuthentication automatically.
        /// </summary>
        [Test, TestCaseSource(nameof(GetClientProcesses))]
        public async Task RunClientProcess(string clientName, string processName)
        {
            await ClientExecutionRunner.ExecuteAllClientsAsync(
                clientFilter: new[] { clientName },
                processFilter: SkipUserAuthentication(new[] { processName })
            );
        }
        //-------------------------------------------------------------------------------------------

        /// <summary>
        /// Returns TestCaseData for each client.
        /// Example test name: Client: ClientA
        /// </summary>
        public static IEnumerable<TestCaseData> GetClients()
        {
            var allClients = Directory.GetDirectories(@"..\..\..\Tests\Configs\Clients");
            foreach (var clientDir in allClients)
            {
                var clientName = Path.GetFileName(clientDir);
                yield return new TestCaseData(clientName)
                    .SetName($"Client: {clientName}");
            }
        }

        /// <summary>
        /// Executes all processes for a single client.
        /// Skips UserAuthentication automatically.
        /// </summary>
        [Test, TestCaseSource(nameof(GetClients))]
        public async Task RunClientProcesses(string clientName)
        {
            await ClientExecutionRunner.ExecuteAllClientsAsync(
                clientFilter: new[] { clientName },
                processFilter: SkipUserAuthentication(null)
            );
        }

        //-------------------------------------------------------------------------------------------
        /// <summary>
        /// Helper method to remove "UserAuthentication" from process list.
        /// </summary>
        private static string[]? SkipUserAuthentication(IEnumerable<string>? processes)
        {
            if (processes == null) return null;

            return processes
                .Where(p => !p.Equals("UserAuthentication", StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }
    }
}
