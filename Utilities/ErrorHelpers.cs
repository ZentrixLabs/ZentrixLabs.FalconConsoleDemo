using System.Net;
using ZentrixLabs.FalconConsoleDemo.Utilities;
using ZentrixLabs.FalconSdk.Models.Exceptions;

namespace ZentrixLabs.FalconConsoleDemo.Utilities;

/// <summary>
/// Helper class for displaying error information from CrowdStrike API exceptions.
/// </summary>
public static class ErrorHelpers
{
    /// <summary>
    /// Displays detailed error information for a CrowdStrike API exception.
    /// </summary>
    public static void DisplayError(CrowdStrikeApiException? exception)
    {
        if (exception == null)
            return;

        Console.WriteLine();
        Console.WriteLine($"{ConsoleHelpers.EmojiOrText("❌", "[Error]")} {exception.GetType().Name}");
        Console.WriteLine($"   Message: {exception.Message}");
        Console.WriteLine($"   Status Code: {(int)exception.StatusCode} ({exception.StatusCode})");

        // Display specific exception details
        if (exception is CrowdStrikeRateLimitException rateLimitEx && rateLimitEx.RateLimitInfo != null)
        {
            var info = rateLimitEx.RateLimitInfo;
            Console.WriteLine($"   Rate Limit Information:");
            if (info.RetryAfterSeconds.HasValue)
                Console.WriteLine($"     - Retry After: {info.RetryAfterSeconds.Value} seconds");
            if (info.LimitRemaining.HasValue)
                Console.WriteLine($"     - Requests Remaining: {info.LimitRemaining.Value}");
            if (info.LimitTotal.HasValue)
                Console.WriteLine($"     - Total Limit: {info.LimitTotal.Value}");
            if (info.LimitReset.HasValue)
                Console.WriteLine($"     - Reset Time: {info.LimitReset.Value:g}");
        }

        // Display API errors if available
        if (exception.Errors != null && exception.Errors.Count > 0)
        {
            Console.WriteLine($"   API Errors ({exception.Errors.Count}):");
            foreach (var error in exception.Errors)
            {
                if (!string.IsNullOrWhiteSpace(error.Code))
                    Console.WriteLine($"     - [{error.Code}] {error.Message}");
                else
                    Console.WriteLine($"     - {error.Message}");
            }
        }

        // Display raw response if available (truncated)
        if (!string.IsNullOrWhiteSpace(exception.RawResponse))
        {
            var truncated = exception.RawResponse.Length > 500 
                ? exception.RawResponse.Substring(0, 500) + "..." 
                : exception.RawResponse;
            Console.WriteLine($"   Raw Response: {truncated}");
        }
    }

    /// <summary>
    /// Displays a friendly error message based on the exception type.
    /// </summary>
    public static void DisplayFriendlyError(Exception ex)
    {
        Console.WriteLine();
        
        switch (ex)
        {
            case CrowdStrikeAuthenticationException:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔐", "[Auth]")} Authentication Failed");
                Console.WriteLine("   Please verify your Client ID and Client Secret are correct.");
                break;
            
            case CrowdStrikeRateLimitException rateLimitEx:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⏰", "[Rate Limit]")} Rate Limit Exceeded");
                if (rateLimitEx.RetryAfterSeconds.HasValue)
                    Console.WriteLine($"   Please wait {rateLimitEx.RetryAfterSeconds.Value} seconds before retrying.");
                break;
            
            case CrowdStrikeForbiddenException:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🚫", "[Forbidden]")} Access Denied");
                Console.WriteLine("   Your credentials don't have permission to access this resource.");
                break;
            
            case CrowdStrikeNotFoundException:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔍", "[Not Found]")} Resource Not Found");
                Console.WriteLine("   The requested resource could not be found.");
                break;
            
            case CrowdStrikeBadRequestException:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("⚠️", "[Bad Request]")} Invalid Request");
                Console.WriteLine("   The request parameters are invalid or malformed.");
                break;
            
            case CrowdStrikeServerException serverEx:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Server Error]")} Server Error ({(int)serverEx.StatusCode})");
                Console.WriteLine("   The CrowdStrike API encountered an internal error. Please try again later.");
                break;
            
            case CrowdStrikeApiException apiEx:
                DisplayError(apiEx);
                return;
            
            default:
                Console.WriteLine($"{ConsoleHelpers.EmojiOrText("🔥", "[Error]")} An error occurred: {ex.Message}");
                break;
        }
        
        // Show detailed info for any CrowdStrikeApiException
        if (ex is CrowdStrikeApiException detailedEx)
        {
            DisplayError(detailedEx);
        }
    }
}

