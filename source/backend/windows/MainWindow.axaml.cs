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


    // LAUNCH GAME
    private async void LaunchButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!File.Exists(LauncherPaths.SettingsFile))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Configuration missing",
                "Please configure Rusher Engine and the game directory in Settings.");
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
                "Settings error",
                "Unable to read launcher settings.\n\n" + ex.Message);
            return;
        }

        // GAME DIRECTORY
        string gameDirectory = settings?.GamePath?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(gameDirectory) ||
            !Directory.Exists(gameDirectory))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Game directory missing",
                "The ONRUSH game directory is missing or invalid.\n\n" +
                "Please select it again in Settings.");
            return;
        }

        // EBOOT.BIN
        string ebootPath = Path.Combine(gameDirectory, "eboot.bin");

        if (!File.Exists(ebootPath))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Game executable missing",
                "eboot.bin could not be found in the selected game directory.\n\n" +
                ebootPath);
            return;
        }

        // RUSHER ENGINE
        string executable = settings?.ShadExecutable?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(executable) ||
            executable != Path.GetFileName(executable) ||
            executable.Contains('/') ||
            executable.Contains('\\') ||
            (OperatingSystem.IsWindows() &&
             !executable.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Invalid Rusher Engine configuration",
                "Check the Rusher Engine executable filename in Settings.");
            return;
        }

        string executablePath =
            Path.Combine(LauncherPaths.Root, executable);

        if (!File.Exists(executablePath))
        {
            await LauncherDialogs.ShowErrorAsync(
                "Rusher Engine not found",
                "The configured executable could not be found:\n\n" +
                executablePath);
            return;
        }

        // START PROCESS
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = LauncherPaths.Root,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(ebootPath);

            Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            await LauncherDialogs.ShowErrorAsync(
                "Launch failed",
                "Rusher Engine could not be started.\n\n" + ex.Message);
        }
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