using System.Diagnostics;
using Avalonia.Controls;

namespace RusherLauncher.Backend.Windows;

public partial class MainWindow : Avalonia.Controls.Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private static void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }

    private void DiscordButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        OpenUrl("https://discord.gg/eS6UJtpVB6");
    }

    private void GitHubButton_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        OpenUrl("https://github.com/Oct72Deb/Rusher-Launcher");
    }
}