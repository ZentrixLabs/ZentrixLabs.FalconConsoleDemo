using System;
using ZentrixLabs.FalconConsoleDemo.Models;
using ZentrixLabs.FalconConsoleDemo.Utilities;
using ZentrixLabs.FalconSdk.Services;
using ZentrixLabs.FalconSdk.Configuration;
using ZentrixLabs.FalconSdk.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ZentrixLabs.FalconConsoleDemo.Demos
{
    public class SdkDemos
    {
        public static async Task DemoAuthenticateAsync(CrowdStrikeAuthService authService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔑", "[Auth]")} Demo: Authentication");

            try
            {
                var token = await authService.GetAccessTokenAsync();
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Successfully authenticated! Token length: {token.Length}");
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetDeviceIdsAsync(CrowdStrikeDeviceService deviceService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔍", "[Device IDs]")} Demo: Get Device IDs by Hostname");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a hostname: ");
            var hostname = Console.ReadLine() ?? "";

            try
            {
                var result = await deviceService.GetDeviceIdsAsync(hostname);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get device IDs.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} No device IDs found for that hostname.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found device IDs:");
                    foreach (var id in result.Data)
                    {
                        Console.WriteLine($" - {id}");
                    }

                    DemoContext.LastUsedAid = result.Data.FirstOrDefault();
                    if (!string.IsNullOrEmpty(DemoContext.LastUsedAid))
                    {
                        Console.WriteLine();
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("💡", "[Tip]")} The first AID has been saved and can be reused in other demos.");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            Console.WriteLine();
            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetDeviceDetailsAsync(CrowdStrikeDeviceService deviceService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔍", "[Device Details]")} Demo: Get Device Details by AID");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a device ID (AID)");
            if (!string.IsNullOrEmpty(DemoContext.LastUsedAid))
            {
                Console.Write($" [{DemoContext.LastUsedAid}]: ");
            }
            else
            {
                Console.Write(": ");
            }

            var input = Console.ReadLine();
            var aid = string.IsNullOrWhiteSpace(input) ? DemoContext.LastUsedAid : input;

            if (string.IsNullOrWhiteSpace(aid))
            {
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} No device ID (AID) provided. Returning to menu.");
                ConsoleHelpers.WaitForUser();
                ConsoleHelpers.ClearScreen();
                return;
            }

            try
            {
                var result = await deviceService.GetDeviceDetailsAsync(aid);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get device details.");
                }
                else if (result.Data == null)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} No details found for this AID.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Device ID: {result.Data.DeviceId}");
                    Console.WriteLine($"   Hostname: {result.Data.Hostname}");
                    Console.WriteLine($"   OS: {result.Data.OSVersion}");
                    Console.WriteLine($"   Kernel: {result.Data.KernelVersion}");
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            Console.WriteLine();
            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetVulnerabilityIdsAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔦", "[Vuln IDs]")} Demo: Get Vulnerability IDs by AID");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a device ID (AID)");
            if (!string.IsNullOrEmpty(DemoContext.LastUsedAid))
            {
                Console.Write($" [{DemoContext.LastUsedAid}]: ");
            }
            else
            {
                Console.Write(": ");
            }

            var input = Console.ReadLine();
            var aid = string.IsNullOrWhiteSpace(input) ? DemoContext.LastUsedAid : input;

            if (string.IsNullOrWhiteSpace(aid))
            {
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} No device ID (AID) provided. Returning to menu.");
                ConsoleHelpers.WaitForUser();
                ConsoleHelpers.ClearScreen();
                return;
            }

            try
            {
                var result = await spotlightService.GetVulnerabilityIdsForHostAsync(aid);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get vulnerability IDs.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No vulnerabilities found for this device.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {result.Data.Count} vulnerability IDs:");
                    foreach (var id in result.Data)
                    {
                        Console.WriteLine($" - {id}");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            Console.WriteLine();
            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetVulnerabilityDetailsAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔦", "[Vuln Details]")} Demo: Get Vulnerability Details by AID");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a device ID (AID)");
            if (!string.IsNullOrEmpty(DemoContext.LastUsedAid))
            {
                Console.Write($" [{DemoContext.LastUsedAid}]: ");
            }
            else
            {
                Console.Write(": ");
            }

            var input = Console.ReadLine();
            var aid = string.IsNullOrWhiteSpace(input) ? DemoContext.LastUsedAid : input;

            if (string.IsNullOrWhiteSpace(aid))
            {
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} No device ID (AID) provided. Returning to menu.");
                ConsoleHelpers.WaitForUser();
                ConsoleHelpers.ClearScreen();
                return;
            }

            try
            {
                var result = await spotlightService.GetVulnerabilityDetailsAsync(aid);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get vulnerability details.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No vulnerability details found for this device.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {result.Data.Count} vulnerabilities:");
                    foreach (var vuln in result.Data)
                    {
                        Console.WriteLine($" - CVE: {vuln.Cve?.Id ?? "N/A"}");
                        Console.WriteLine($"   Severity: {vuln.Severity}");
                        Console.WriteLine($"   Status: {vuln.Status}");
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            Console.WriteLine();
            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }
        public static async Task DemoGetVulnerabilityHostsAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🖥️", "[Hosts]")} Demo: Get Vulnerability Hosts");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a filter (or leave blank for all): ");
            var filter = Console.ReadLine();

            try
            {
                var result = await spotlightService.GetVulnerabilityHostsAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get hosts.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No hosts found.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {result.Data.Count} hosts:");
                    foreach (var host in result.Data)
                    {
                        Console.WriteLine($" - {host.Hostname} (AID: {host.Aid})");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetVulnerabilityRemediationsAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🛠️", "[Remediations]")} Demo: Get Vulnerability Remediations");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a filter (or leave blank for all): ");
            var filter = Console.ReadLine();

            try
            {
                var result = await spotlightService.GetVulnerabilityRemediationsAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get remediations.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No remediations found.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {result.Data.Count} remediations:");
                    foreach (var remediation in result.Data)
                    {
                        Console.WriteLine($" - {remediation.Name} (ID: {remediation.Id})");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetVulnerabilityCountsAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("5️⃣", "[Counts]")} Demo: Get Vulnerability Counts");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a filter (or leave blank for all): ");
            var filter = Console.ReadLine();

            try
            {
                var vulnCount = await spotlightService.GetVulnerabilityCountAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);
                var hostCount = await spotlightService.GetVulnerabilityHostCountAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);
                var remediationCount = await spotlightService.GetVulnerabilityRemediationCountAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);

                if (vulnCount.Success && hostCount.Success && remediationCount.Success)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Vulnerability Count: {vulnCount.Data}");
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Host Count: {hostCount.Data}");
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Remediation Count: {remediationCount.Data}");
                }
                else
                {
                    if (!vulnCount.Success) { ErrorHelpers.DisplayError(vulnCount.StructuredError); }
                    if (!hostCount.Success) { ErrorHelpers.DisplayError(hostCount.StructuredError); }
                    if (!remediationCount.Success) { ErrorHelpers.DisplayError(remediationCount.StructuredError); }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }

        public static async Task DemoGetEvaluationLogicAsync(CrowdStrikeSpotlightService spotlightService)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🧠", "[Eval Logic]")} Demo: Get Evaluation Logic");

            try
            {
                var result = await spotlightService.GetVulnerabilityEvaluationLogicAsync();
                if (!result.Success)
                {
                    if (result.StructuredError != null)
                        ErrorHelpers.DisplayError(result.StructuredError);
                    else if (result.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(result.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get evaluation logic.");
                }
                else if (result.Data == null || result.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No evaluation logic found.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {result.Data.Count} evaluation logic entries:");
                    foreach (var logic in result.Data)
                    {
                        Console.WriteLine($" - {logic.Name} (ID: {logic.Id})");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }
        public static async Task DemoGetAlertsAsync(CrowdStrikeAuthService authService, CrowdStrikeOptions options, ILoggerFactory loggerFactory)
        {
            Console.WriteLine();
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🚨", "[Alerts]")} Demo: Get Falcon Alerts");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter a filter (or leave blank for all): ");
            var filter = Console.ReadLine();

            var httpClient = new HttpClient();
            var alertService = new AlertService(httpClient, authService, Options.Create(options), loggerFactory.CreateLogger<AlertService>());

            try
            {
                var idsResult = await alertService.GetAlertIdsAsync(string.IsNullOrWhiteSpace(filter) ? null : filter);
                if (!idsResult.Success)
                {
                    if (idsResult.StructuredError != null)
                        ErrorHelpers.DisplayError(idsResult.StructuredError);
                    else if (idsResult.Exception != null)
                        ErrorHelpers.DisplayFriendlyError(idsResult.Exception);
                    else
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} Failed to get alerts.");
                }
                else if (idsResult.Data == null || idsResult.Data.Count == 0)
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} No alerts found.");
                }
                else
                {
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("✅", "[Success]")} Found {idsResult.Data.Count} alert IDs.");
                    var detailsResult = await alertService.GetAlertDetailsAsync(idsResult.Data);
                    if (detailsResult.Success && detailsResult.Data != null)
                    {
                        foreach (var alert in detailsResult.Data)
                        {
                            Console.WriteLine($" - [{alert.Severity}] {alert.Name} (ID: {alert.Id}) Host: {alert.Hostname} Status: {alert.Status}");
                        }
                    }
                    else if (!detailsResult.Success)
                    {
                        ErrorHelpers.DisplayError(detailsResult.StructuredError);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelpers.DisplayFriendlyError(ex);
            }

            ConsoleHelpers.WaitForUser();
            ConsoleHelpers.ClearScreen();
        }
    }
}
// This code provides methods for various SDK demos, including authentication, fetching device IDs, and vulnerability details.
// Each method interacts with the respective service and handles user input/output, including error handling and displaying results.