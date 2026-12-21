using Avalonia.Controls;
using Avalonia.Platform.Storage;
using RusherLauncher.Backend;
using System;
using System.IO;
using System.Text.Json;

namespace RusherLauncher.UI.Pages;

public partial class SettingsPage : UserControl
{
    private class LauncherSettings
    {
        public string GamePath { get; set; } = "";
        public string ShadExecutable { get; set; } = "";
    }

    private string SettingsFile => LauncherPaths.SettingsFile;

    public SettingsPage()
    {
        InitializeComponent();
        LoadSettings();
    }

    // GAME FOLDER
    private async void BrowseGameFolder_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        if (topLevel is null)
            return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Select ONRUSH game directory",
                AllowMultiple = false
            });

        if (folders.Count == 0)
            return;

        GamePathTextBox.Text = folders[0].Path.LocalPath;

        SaveSettings();

        PathStatusTextBlock.Text = "Game directory saved successfully.";
    }

    // SAVE SHADPS4 CONFIGURATION
    private async void SaveShadExecutable_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        string executable = ShadExecutableTextBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(executable) ||
            executable != Path.GetFileName(executable) ||
            executable.Contains('/') ||
            executable.Contains('\\') ||
            (OperatingSystem.IsWindows() &&
             !executable.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)))
        {
            ShadStatusTextBlock.Text =
                "Please enter a valid executable filename (.exe).";
            await LauncherDialogs.ShowErrorAsync(
                "Invalid executable",
                "Enter the Rusher Engine executable filename, for example: Rusher-Engine.exe");
            return;
        }

        try
        {
            SaveSettings();
        }
        catch (Exception ex)
        {
            await LauncherDialogs.ShowErrorAsync(
                "Unable to save settings",
                "Rusher Launcher could not save the configuration.\n\n" + ex.Message);
            return;
        }

        string executablePath =
            Path.Combine(LauncherPaths.Root, executable);

        if (File.Exists(executablePath))
        {
            ShadStatusTextBlock.Text = "Rusher Engine executable found successfully.";
            await LauncherDialogs.ShowInformationAsync(
                "Rusher Engine",
                "The Rusher Engine executable was found and its configuration was saved.");
        }
        else
        {
            ShadStatusTextBlock.Text =
                "Configuration saved, but Rusher Engine was not found in the launcher directory.";
            await LauncherDialogs.ShowWarningAsync(
                "Rusher Engine not found",
                "The configuration was saved, but the executable could not be found.\n\n" +
                "Place Rusher Engine in the Rusher Launcher directory or check its filename.");
        }
    }

    // SAVE SETTINGS
    private void SaveSettings()
    {
        Directory.CreateDirectory(LauncherPaths.Root);

        var settings = new LauncherSettings
        {
            GamePath = GamePathTextBox.Text ?? "",
            ShadExecutable = ShadExecutableTextBox.Text?.Trim() ?? ""
        };

        string json = JsonSerializer.Serialize(
            settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(SettingsFile, json);
    }

    // LOAD SETTINGS
    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsFile))
                return;

            string json = File.ReadAllText(SettingsFile);

            var settings =
                JsonSerializer.Deserialize<LauncherSettings>(json);

            if (settings is null)
                return;

            GamePathTextBox.Text = settings.GamePath;
            ShadExecutableTextBox.Text = settings.ShadExecutable;

            if (!string.IsNullOrWhiteSpace(settings.GamePath))
            {
                PathStatusTextBlock.Text =
                    Directory.Exists(settings.GamePath)
                        ? "Game directory found."
                        : "Directory not found. Please select another folder.";
            }

            if (!string.IsNullOrWhiteSpace(settings.ShadExecutable))
            {
                string executablePath =
                    Path.Combine(LauncherPaths.Root, settings.ShadExecutable);

                ShadStatusTextBlock.Text =
                    File.Exists(executablePath)
                        ? "Rusher Engine executable found successfully."
                        : "Configured Rusher Engine executable not found.";
            }
        }
        catch (Exception ex)
        {
            PathStatusTextBlock.Text =
                "Unable to load launcher settings: " + ex.Message;
        }
    }
}