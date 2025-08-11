using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuickstartWeatherServer.Tools;

[McpServerToolType]
//This tool allows me to add reminders to the middle of my screen in a specific amount of time
public static class ReminderTool
{
    [McpServerTool, Description("Sets a local reminder that shows a centered popup.")]
    public static Task<string> SetReminder(
        [Description("The message to display in the reminder.")] string message,
        [Description("Time in minutes until the reminder should appear.")] int minutes = 0,
        [Description("Additional time in seconds until the reminder should appear.")] int seconds = 0)
    {
        if (minutes < 0 || seconds < 0)
            return Task.FromResult("Please provide non-negative values for minutes and seconds.");
        if (minutes == 0 && seconds == 0)
            return Task.FromResult("Please specify a delay greater than zero.");

        int totalMilliseconds = (minutes * 60 + seconds) * 1000;

        var timer = new System.Timers.Timer(totalMilliseconds);
        timer.Elapsed += (sender, args) =>
        {
            ShowCenteredReminder(message);
            timer.Dispose();
        };
        timer.AutoReset = false;
        timer.Start();

        string timeStr = "";
        if (minutes > 0)
            timeStr += $"{minutes} minute" + (minutes > 1 ? "s" : "");
        if (seconds > 0)
            timeStr += (timeStr.Length > 0 ? " and " : "") + $"{seconds} second" + (seconds > 1 ? "s" : "");

        return Task.FromResult($"Reminder set! I’ll remind you in {timeStr}.");
    }

    private static void ShowCenteredReminder(string message)
    {
        new Thread(() =>
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var form = new Form()
            {
                Text = "Reminder",
                Width = 420,
                Height = 180,
                StartPosition = FormStartPosition.CenterScreen,
                TopMost = true,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 30, 30), 
            };

            var label = new Label()
            {
                Text = message,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Padding = new Padding(20),
                AutoSize = false,
            };

            var button = new Button()
            {
                Text = "Dismiss",
                Dock = DockStyle.Bottom,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => form.Close();

            form.Controls.Add(label);
            form.Controls.Add(button);

            Application.Run(form);
        }).Start();
    }
}


