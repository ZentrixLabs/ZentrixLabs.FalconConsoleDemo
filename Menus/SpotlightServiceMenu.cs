using ZentrixLabs.FalconSdk.Services;
using ZentrixLabs.FalconSdk.Configuration;
using ZentrixLabs.FalconConsoleDemo.Models;
using ZentrixLabs.FalconConsoleDemo.Demos;
using ZentrixLabs.FalconConsoleDemo.Utilities;
using Microsoft.Extensions.Logging;

namespace ZentrixLabs.FalconConsoleDemo.Menus
{
    internal class SpotlightServiceMenu
    {
        private readonly CrowdStrikeSpotlightService _spotlightService;
        private readonly CrowdStrikeAuthService _authService;
        private readonly CrowdStrikeOptions _options;
        private readonly ILoggerFactory _loggerFactory;

        public SpotlightServiceMenu(
            CrowdStrikeSpotlightService spotlightService,
            CrowdStrikeAuthService authService,
            CrowdStrikeOptions options,
            ILoggerFactory loggerFactory)
        {
            _spotlightService = spotlightService;
            _authService = authService;
            _options = options;
            _loggerFactory = loggerFactory;
        }

        public async Task ShowAsync()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                ConsoleHelpers.DisplayHeader($"{ConsoleHelpers.EmojiOrText("🔦", "[Spotlight]")} Spotlight Service Options");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("1️⃣ 📝", "1. [IDs]")} Get Vulnerability IDs by AID");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("2️⃣ 🗂️", "2. [Details]")} Get Vulnerability Details by AID");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("3️⃣ 🖥️", "3. [Hosts]")} Get Vulnerability Hosts");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("4️⃣ 🛠️", "4. [Remediations]")} Get Vulnerability Remediations");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("5️⃣ #️⃣", "5. [Counts]")} Get Vulnerability Counts");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("6️⃣ 🧠", "6. [Eval Logic]")} Get Evaluation Logic");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("7️⃣ 🚨", "7. [Alerts]")} Get Falcon Alerts");
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("0️⃣ 🔙", "0. [Back]")} Back to Main Menu");
                Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ExplainSpotlightService.DisplaySpotlightServiceInfo();
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetVulnerabilityIdsAsync(_spotlightService);
                        break;
                    case "2":
                        ExplainSpotlightService.DisplaySpotlightServiceInfo();
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetVulnerabilityDetailsAsync(_spotlightService);
                        break;
                    case "3":
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetVulnerabilityHostsAsync(_spotlightService);
                        break;
                    case "4":
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetVulnerabilityRemediationsAsync(_spotlightService);
                        break;
                    case "5":
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetVulnerabilityCountsAsync(_spotlightService);
                        break;
                    case "6":
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetEvaluationLogicAsync(_spotlightService);
                        break;
                    case "7":
                        if (ConsoleHelpers.ConfirmRun())
                            await SdkDemos.DemoGetAlertsAsync(_authService, _options, _loggerFactory);
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} Invalid choice.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
