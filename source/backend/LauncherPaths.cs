namespace RusherLauncher.Backend;

public static class LauncherPaths
{
    // Directory containing RusherLauncher.exe
    public static readonly string Root =
        AppContext.BaseDirectory;

    // Subdirectories
    public static readonly string Logs =
        Path.Combine(Root, "logs");

    public static readonly string Game =
        Path.Combine(Root, "game");

    public static readonly string User =
        Path.Combine(Root, "user");

    public static readonly string Updater =
        Path.Combine(Root, "updater");

    // Launcher settings
    public static readonly string SettingsFile =
        Path.Combine(Root, "settings.json");

    // Initialize directories
    public static void Initialize()
    {
        Directory.CreateDirectory(Logs);
        Directory.CreateDirectory(Game);
        Directory.CreateDirectory(User);
        Directory.CreateDirectory(Updater);
    }
}