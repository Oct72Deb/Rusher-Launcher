using System.Diagnostics;
using Avalonia.Controls;

namespace RusherLauncher.Backend.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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