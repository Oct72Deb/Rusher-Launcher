using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace RusherLauncher.Backend;

public static class LauncherDialogs
{
    // ERROR
    public static async Task ShowErrorAsync(
        Window owner,
        string title,
        string message)
    {
        await ShowMessageAsync(owner, title, message, Icon.Error);
    }

    // WARNING
    public static async Task ShowWarningAsync(
        Window owner,
        string title,
        string message)
    {
        await ShowMessageAsync(owner, title, message, Icon.Warning);
    }

    // INFORMATION
    public static async Task ShowInformationAsync(
        Window owner,
        string title,
        string message)
    {
        await ShowMessageAsync(owner, title, message, Icon.Info);
    }

    // CONFIRMATION
    public static async Task<bool> ShowConfirmationAsync(
        Window owner,
        string title,
        string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.YesNo,
            Icon.Question
        );

        var result = await box.ShowWindowDialogAsync(owner);

        return result == ButtonResult.Yes;
    }

    // INTERNAL MESSAGE HANDLER
    private static async Task ShowMessageAsync(
        Window owner,
        string title,
        string message,
        Icon icon)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.Ok,
            icon
        );

        await box.ShowWindowDialogAsync(owner);
    }
}