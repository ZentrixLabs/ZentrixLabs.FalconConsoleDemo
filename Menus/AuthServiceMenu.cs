using ZentrixLabs.FalconSdk.Services;
using ZentrixLabs.FalconSdk.Configuration;
using ZentrixLabs.FalconConsoleDemo.Models;
using ZentrixLabs.FalconConsoleDemo.Demos;
using ZentrixLabs.FalconConsoleDemo.Utilities;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace ZentrixLabs.FalconConsoleDemo.Menus;

public class AuthServiceMenu
{
    private readonly CrowdStrikeAuthService _authService;
    private readonly CrowdStrikeOptions _options;
    private readonly ILoggerFactory _loggerFactory;

    public AuthServiceMenu(CrowdStrikeAuthService authService, CrowdStrikeOptions options, ILoggerFactory loggerFactory)
    {
        _authService = authService;
        _options = options;
        _loggerFactory = loggerFactory;
    }

    public async Task ShowAsync()
    {
        ConsoleHelpers.DisplayHeader($"{ConsoleHelpers.EmojiOrText("🔑", "[Auth]")} Authentication Service");

        // Prompt the user for credentials
        Console.WriteLine();
        Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter API Base URL (e.g., https://api.crowdstrike.com): ");
        var baseUrlInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(baseUrlInput))
        {
            _options.BaseUrl = baseUrlInput;
        }

        Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter Client ID: ");
        var clientIdInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(clientIdInput))
        {
            _options.ClientId = clientIdInput;
        }

        Console.Write($"{ConsoleHelpers.EmojiOrText("👉", "[Input]")} Enter Client Secret: ");
        var clientSecretInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(clientSecretInput))
        {
            _options.ClientSecret = clientSecretInput;
        }

        Console.WriteLine();

        ExplainAuthentication.DisplayAuthenticationInfo();

        if (ConsoleHelpers.ConfirmRun())
        {
            // Re-initialize auth service with the updated options and logger
            var updatedAuthService = new CrowdStrikeAuthService(new HttpClient(), Options.Create(_options), _loggerFactory.CreateLogger<CrowdStrikeAuthService>());
            await SdkDemos.DemoAuthenticateAsync(updatedAuthService);
        }
    }
}
