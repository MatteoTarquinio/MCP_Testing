using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text;

namespace QuickstartWeatherServer.Tools;

[McpServerToolType]
//this tool takes my CV and helps me find job posts with URLs provided
public static class ResumeAnalyzerTool
{
    [McpServerTool, Description("Analyze your resume or LinkedIn summary and get personalized improvement tips with real job search URLs.")]
    public static Task<string> AnalyzeResume(
        [Description("Your resume or LinkedIn summary text.")] string resumeText,
        [Description("Target job title you want to apply for.")] string targetJob)
    {
        if (string.IsNullOrWhiteSpace(resumeText))
            return Task.FromResult("Please provide your resume or summary text.");

        if (string.IsNullOrWhiteSpace(targetJob))
            return Task.FromResult("Please specify the target job title.");

        string cleanedText = CleanText(resumeText);

        
        var keywords = ExtractKeywords(cleanedText);

        var tips = GenerateTips(keywords, targetJob);
        var jobLinks = GenerateJobLinks(targetJob);

        var response = new StringBuilder();

        response.AppendLine($"🔍 **Resume Analysis for \"{targetJob}\"** 🔍\n");
        response.AppendLine($"**Detected Skills & Keywords:** {string.Join(", ", keywords)}\n");
        response.AppendLine("**Improvement Tips:**");
        response.AppendLine(tips);
        response.AppendLine("\n**Relevant Job Listings:**");
        foreach(var link in jobLinks)
        {
            response.AppendLine(link);
        }

        return Task.FromResult(response.ToString());
    }

    private static string CleanText(string input)
    {
        return Regex.Replace(input, @"\s+", " ").Trim().ToLowerInvariant();
    }

    private static string[] ExtractKeywords(string text)
    {
        string[] commonSkills = { "c#", "java", "python", "sql", "javascript", "teamwork", "leadership", "project management", "communication", "problem solving" };
        var found = new System.Collections.Generic.List<string>();

        foreach (var skill in commonSkills)
        {
            if (text.Contains(skill))
                found.Add(skill);
        }

        return found.Count > 0 ? found.ToArray() : new[] { "no recognizable skills detected" };
    }

    private static string GenerateTips(string[] keywords, string job)
    {
        var tips = new StringBuilder();

        if (keywords.Length == 1 && keywords[0] == "no recognizable skills detected")
        {
            tips.AppendLine("- Your resume lacks keywords related to common job skills. Consider adding technical and soft skills relevant to your field.");
        }
        else
        {
            tips.AppendLine("- Great! You have some key skills mentioned. Make sure to tailor your resume to emphasize those most relevant to the target job.");
            tips.AppendLine("- Use action verbs and quantify achievements where possible.");
            tips.AppendLine("- Add keywords from the job description to get past automated resume filters.");
            tips.AppendLine("- Highlight teamwork, leadership, and communication if relevant to the role.");
        }

        tips.AppendLine($"- Research typical requirements for '{job}' roles and adjust your resume accordingly.");

        return tips.ToString();
    }

    private static string[] GenerateJobLinks(string job)
    {
        string query = Uri.EscapeDataString(job);

        return new string[]
        {
            $"Indeed: https://www.indeed.com/jobs?q={query}",
            $"LinkedIn Jobs: https://www.linkedin.com/jobs/search/?keywords={query}",
            $"Glassdoor: https://www.glassdoor.com/Job/jobs.htm?sc.keyword={query}",
            $"Google Jobs: https://www.google.com/search?q={query}+jobs"
        };
    }
}

