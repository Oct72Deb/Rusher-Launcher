using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using RusherLauncher.Backend;

namespace RusherLauncher.Backend.Windows;

public partial class MainWindow : Window
{
    private sealed class LauncherSettings
    {
        public string GamePath { get; set; } = "";
        public string ShadExecutable { get; set; } = "";
    }

    public MainWindow()
    {
        InitializeComponent();
    }

    // LAUNCH VALIDATION
    private async void LaunchButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!File.Exists(LauncherPaths.SettingsFile))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Rusher Engine is not configured",
                "No Rusher Engine executable has been configured.\\n\\n" +
                "Open Settings and enter the executable filename.");
            return;
        }

        LauncherSettings? settings;

        try
        {
            string json = File.ReadAllText(LauncherPaths.SettingsFile);
            settings = JsonSerializer.Deserialize<LauncherSettings>(json);
        }
        catch (Exception ex)
        {
            await LauncherDialogs.ShowErrorAsync(
                "Unable to read settings",
                "Rusher Launcher could not read settings.json.\\n\\n" + ex.Message);
            return;
        }

        string executable = settings?.ShadExecutable?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(executable))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Rusher Engine is not configured",
                "The Rusher Engine executable is missing from your settings.\\n\\n" +
                "Open Settings and enter its filename.");
            return;
        }

        if (executable != Path.GetFileName(executable) ||
            executable.Contains('/') ||
            executable.Contains('\\\\') ||
            !executable.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Invalid executable path",
                "The configured Rusher Engine filename is invalid.\\n\\n" +
                "Check the executable filename in Settings.");
            return;
        }

        string executablePath = Path.Combine(LauncherPaths.Root, executable);

        if (!File.Exists(executablePath))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Rusher Engine not found",
                $"The configured executable could not be found:\\n\\n{executablePath}\\n\\n" +
                "Make sure the executable is in the Rusher Launcher directory and check its filename in Settings.");
            return;
        }

        await LauncherDialogs.ShowInformationAsync(
            "Rusher Engine",
            "Rusher Engine was found successfully.\\n\\n" +
            "The actual game launch command still needs to be connected.");
    }

    // OPEN EXTERNAL URL
    private static void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }

    // DISCORD
    private void DiscordButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        OpenUrl("https://discord.gg/eS6UJtpVB6");
    }

    // GITHUB
    private void GitHubButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        OpenUrl("https://github.com/Oct72Deb/Rusher-Launcher");
    }

    // HOME PAGE
    private void HomeButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        HomeView.IsVisible = true;
        UpdatesView.IsVisible = false;
        SettingsView.IsVisible = false;
    }

    // UPDATES PAGE
    private void UpdatesButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        HomeView.IsVisible = false;
        UpdatesView.IsVisible = true;
        SettingsView.IsVisible = false;
    }

    // SETTINGS PAGE
    private void SettingsButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        HomeView.IsVisible = false;
        UpdatesView.IsVisible = false;
        SettingsView.IsVisible = true;
    }
}