using ModelContextProtocol.Server;
using System;
using System.Threading.Tasks;
using System.ComponentModel;

namespace QuickstartWeatherServer.Tools
{
    [McpServerToolType]
    public static class TimeTool
    {
        [McpServerTool, Description("Returns the current Local system time.")]
        public static Task<string> GetCurrentTime()
        {
            string currentTime = DateTime.Now.ToString("F");
            return Task.FromResult(currentTime);
        }
    }
}
