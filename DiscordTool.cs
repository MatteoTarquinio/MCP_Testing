using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace QuickstartWeatherServer.Tools
{
    [McpServerToolType]
    //Opens Discord Locally from my Laptop 
    public static class DiscordTool
    {
        [McpServerTool, Description("Opens the Discord application or a specific Discord URL.")]
        public static Task<string> OpenDiscord(
            [Description("Optional: A specific Discord URL to open, such as a server invite or channel link.")] string? url = null)
        {
            try
            {
                string target = string.IsNullOrWhiteSpace(url) ? "discord://" : url.Trim();



                if (string.IsNullOrWhiteSpace(target))
                {
                    target = "discord://";
                }

                OpenUrl(target);
                return Task.FromResult("Discord opened successfully.");
            }
            catch (Exception ex)
            {
                return Task.FromResult($"Failed to open Discord: {ex.Message}");
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    Process.Start(new ProcessStartInfo("cmd", $"/c start {url}") { CreateNoWindow = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", url);
                }
                else
                {
                    throw new PlatformNotSupportedException("Unsupported OS.");
                }
            }
            catch (Exception e)
            {
                throw new InvalidOperationException($"Failed to open URL: {url}", e);
            }
        }
    }
}
