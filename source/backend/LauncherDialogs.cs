using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace RusherLauncher.Backend;

public static class LauncherDialogs
{
    public static Task ShowErrorAsync(string title, string message)
        => ShowMessageAsync(title, message, Icon.Error);

    public static Task ShowWarningAsync(string title, string message)
        => ShowMessageAsync(title, message, Icon.Warning);

    public static Task ShowInformationAsync(string title, string message)
        => ShowMessageAsync(title, message, Icon.Info);

    public static async Task<bool> ShowConfirmationAsync(
        string title,
        string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.YesNo,
            Icon.Question);

        return await box.ShowAsync() == ButtonResult.Yes;
    }

    private static Task ShowMessageAsync(
        string title,
        string message,
        Icon icon)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.Ok,
            icon);

        return box.ShowAsync();
    }
}
