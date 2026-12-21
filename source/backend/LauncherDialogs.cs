using System.Runtime.InteropServices;

namespace RusherLauncher.Backend;

public static class LauncherDialogs
{
    private const uint MB_OK = 0x00000000;
    private const uint MB_YESNO = 0x00000004;

    private const uint MB_ICONERROR = 0x00000010;
    private const uint MB_ICONQUESTION = 0x00000020;
    private const uint MB_ICONWARNING = 0x00000030;
    private const uint MB_ICONINFORMATION = 0x00000040;

    private const int IDYES = 6;

    [DllImport("user32.dll", CharSet = CharSet.Unicode,
        EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(
        IntPtr hWnd,
        string text,
        string caption,
        uint type);

    public static Task ShowErrorAsync(string title, string message)
    {
        if (OperatingSystem.IsWindows())
            ShowWindowsMessage(title, message, MB_OK | MB_ICONERROR);
        else if (OperatingSystem.IsLinux())
            LinuxDialogs.ShowError(title, message);
        else
            throw new PlatformNotSupportedException();

        return Task.CompletedTask;
    }

    public static Task ShowWarningAsync(string title, string message)
    {
        if (OperatingSystem.IsWindows())
            ShowWindowsMessage(title, message, MB_OK | MB_ICONWARNING);
        else if (OperatingSystem.IsLinux())
            LinuxDialogs.ShowWarning(title, message);
        else
            throw new PlatformNotSupportedException();

        return Task.CompletedTask;
    }

    public static Task ShowInformationAsync(string title, string message)
    {
        if (OperatingSystem.IsWindows())
            ShowWindowsMessage(title, message, MB_OK | MB_ICONINFORMATION);
        else if (OperatingSystem.IsLinux())
            LinuxDialogs.ShowInformation(title, message);
        else
            throw new PlatformNotSupportedException();

        return Task.CompletedTask;
    }

    public static Task<bool> ShowConfirmationAsync(
        string title,
        string message)
    {
        bool result;

        if (OperatingSystem.IsWindows())
        {
            result = ShowWindowsMessage(
                title,
                message,
                MB_YESNO | MB_ICONQUESTION) == IDYES;
        }
        else if (OperatingSystem.IsLinux())
        {
            result = LinuxDialogs.ShowConfirmation(title, message);
        }
        else
        {
            throw new PlatformNotSupportedException();
        }

        return Task.FromResult(result);
    }

    private static int ShowWindowsMessage(
        string title,
        string message,
        uint type)
    {
        return MessageBox(
            IntPtr.Zero,
            message,
            title,
            type);
    }
}