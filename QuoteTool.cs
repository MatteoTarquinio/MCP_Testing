using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;

namespace QuickstartWeatherServer.Tools
{
    [McpServerToolType]
    public static class QuoteTool
    {
        //Random Quotes found online
        private static readonly List<string> Quotes = new()
        {
            "The best way to get started is to quit talking and begin doing. — Walt Disney",
            "Don't watch the clock; do what it does. Keep going. — Sam Levenson",
            "Keep your face always toward the sunshine—and shadows will fall behind you. — Walt Whitman",
            "The harder you work for something, the greater you'll feel when you achieve it.",
            "Dream bigger. Do bigger.",
            "Dont stop when youre tired. Stop when youre done.",
            "Success doesnt just find you. You have to go out and get it.",
            "Great things never come from comfort zones.",
            "Push yourself, because no one else is going to do it for you."
        };

        [McpServerTool, Description("Returns a random inspirational quote.")]
        public static Task<string> GetRandomQuote()
        {
            var random = new Random();
            int index = random.Next(Quotes.Count);
            return Task.FromResult(Quotes[index]);
        }
    }
}
