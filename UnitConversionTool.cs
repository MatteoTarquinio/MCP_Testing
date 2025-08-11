using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace QuickstartWeatherServer.Tools
{
    [McpServerToolType]
    public static class UnitConversionTool
    {
        [McpServerTool, Description("Converts Specific units between length, weight, and temperature.")]
        public static Task<string> ConvertUnits(
            [Description("The type of conversion: length, weight, or temperature.")] string conversionType,
            [Description("The input value to convert.")] double value,
            [Description("The unit to convert from (e.g. 'meters', 'pounds', 'celsius').")] string fromUnit,
            [Description("The unit to convert to (e.g. 'feet', 'kilograms', 'fahrenheit').")] string toUnit)
        {
            string result;

            try
            {
                result = conversionType.ToLower() switch
                {
                    "length" => ConvertLength(value, fromUnit, toUnit),
                    "weight" => ConvertWeight(value, fromUnit, toUnit),
                    "temperature" => ConvertTemperature(value, fromUnit, toUnit),
                    _ => $"Unknown conversion type '{conversionType}'. Supported types: length, weight, temperature."
                };
            }
            catch (Exception ex)
            {
                result = $"Error during conversion: {ex.Message}";
            }

            return Task.FromResult(result);
        }

        private static string ConvertLength(double value, string from, string to)
        {
            // Units that can be used: meters, feet, inches, kilometers, miles

            double meters = from.ToLower() switch
            {
                "meters" => value,
                "feet" => value * 0.3048,
                "inches" => value * 0.0254,
                "kilometers" => value * 1000,
                "miles" => value * 1609.344,
                _ => throw new ArgumentException($"Unsupported length unit '{from}'.")
            };

            double converted = to.ToLower() switch
            {
                "meters" => meters,
                "feet" => meters / 0.3048,
                "inches" => meters / 0.0254,
                "kilometers" => meters / 1000,
                "miles" => meters / 1609.344,
                _ => throw new ArgumentException($"Unsupported length unit '{to}'.")
            };

            return $"{value} {from} = {converted:F4} {to}";
        }

        private static string ConvertWeight(double value, string from, string to)
        {
            //Units that can be used : kilograms, pounds, grams, ounces

            double kilograms = from.ToLower() switch
            {
                "kilograms" => value,
                "pounds" => value * 0.45359237,
                "grams" => value / 1000,
                "ounces" => value * 0.0283495,
                _ => throw new ArgumentException($"Unsupported weight unit '{from}'.")
            };

            double converted = to.ToLower() switch
            {
                "kilograms" => kilograms,
                "pounds" => kilograms / 0.45359237,
                "grams" => kilograms * 1000,
                "ounces" => kilograms / 0.0283495,
                _ => throw new ArgumentException($"Unsupported weight unit '{to}'.")
            };

            return $"{value} {from} = {converted:F4} {to}";
        }

        private static string ConvertTemperature(double value, string from, string to)
        {
            // Units in temp that can be used: celsius, fahrenheit, kelvin

            double celsius = from.ToLower() switch
            {
                "celsius" => value,
                "fahrenheit" => (value - 32) * 5 / 9,
                "kelvin" => value - 273.15,
                _ => throw new ArgumentException($"Unsupported temperature unit '{from}'.")
            };

            double converted = to.ToLower() switch
            {
                "celsius" => celsius,
                "fahrenheit" => celsius * 9 / 5 + 32,
                "kelvin" => celsius + 273.15,
                _ => throw new ArgumentException($"Unsupported temperature unit '{to}'.")
            };

            return $"{value} {from} = {converted:F2} {to}";
        }
    }
}
