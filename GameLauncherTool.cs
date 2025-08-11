using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace QuickstartWeatherServer.Tools
{
    [McpServerToolType]
    public static class GameLauncherTool
    {
        // This tool will open apps that I add to the list
        private static readonly Dictionary<string, string> GamePaths = new(StringComparer.OrdinalIgnoreCase)
        {
            { "steam", @"C:\Program Files (x86)\Steam\Steam.exe" },
            { "notepad", "notepad" }, //testing
            
        };

        [McpServerTool, Description("Launches a game or application by name.")]
        public static Task<string> LaunchGame(
            [Description("The name of the game or app to launch.")] string gameName)
        {
            if (!GamePaths.TryGetValue(gameName.Trim(), out var path))
            {
                return Task.FromResult($"Sorry, I don't know how to launch '{gameName}'.");
            }

            try
            {
                LaunchProcess(path);
                return Task.FromResult($"Launching {gameName}...");
            }
            catch (Exception ex)
            {
                return Task.FromResult($"Failed to launch '{gameName}': {ex.Message}");
            }
        }

        private static void LaunchProcess(string path)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start(new ProcessStartInfo("cmd", $"/c start \"\" \"{path}\"") { CreateNoWindow = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Process.Start("xdg-open", path);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start("open", path);
            }
            else
            {
                throw new PlatformNotSupportedException("Unsupported OS.");
            }
        }
    }
}
