using ZentrixLabs.FalconConsoleDemo.Demos;
using ZentrixLabs.FalconConsoleDemo.Models;
using ZentrixLabs.FalconConsoleDemo.Utilities;
using ZentrixLabs.FalconSdk.Configuration;
using ZentrixLabs.FalconSdk.Services;
using Microsoft.Extensions.Logging;

namespace ZentrixLabs.FalconConsoleDemo.Menus;

public class MainMenu
{
    private readonly CrowdStrikeOptions _options;
    private readonly CrowdStrikeAuthService _authService;
    private readonly CrowdStrikeDeviceService _deviceService;
    private readonly CrowdStrikeSpotlightService _spotlightService;
    private readonly ILoggerFactory _loggerFactory;

    public MainMenu(
        CrowdStrikeOptions options,
        CrowdStrikeAuthService authService,
        CrowdStrikeDeviceService deviceService,
        CrowdStrikeSpotlightService spotlightService,
        ILoggerFactory loggerFactory)
    {
        _options = options;
        _authService = authService;
        _deviceService = deviceService;
        _spotlightService = spotlightService;
        _loggerFactory = loggerFactory;
    }

    public async Task ShowAsync()
    {
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine();
            ConsoleHelpers.DisplayHeader($"{ConsoleHelpers.EmojiOrText("🦅", "[Falcon SDK]")} Main Menu");
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("1️⃣ 🔑", "1. [Auth]")} Authentication Service");
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("2️⃣ 🖥️", "2. [Device]")} Device Service");
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("3️⃣ 🔦", "3. [Spotlight]")} Spotlight Service");
            Console.WriteLine($"{ConsoleHelpers.EmojiOrText("0️⃣ 🚪", "0. [Exit]")} Exit");
            Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Choose an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var authMenu = new AuthServiceMenu(_authService, _options, _loggerFactory);
                    await authMenu.ShowAsync();
                    break;
                case "2":
                    var deviceMenu = new DeviceServiceMenu(_deviceService);
                    await deviceMenu.ShowAsync();
                    break;
                case "3":
                    var spotlightMenu = new SpotlightServiceMenu(_spotlightService, _authService, _options, _loggerFactory);
                    await spotlightMenu.ShowAsync();
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("👋", "[Goodbye]")} Thanks for using the ZentrixLabs Falcon SDK Demo!");
                    break;
                default:
                    Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Warning]")} Invalid choice.");
                    break;
            }
        }
    }
}
