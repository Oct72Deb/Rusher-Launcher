using System.Runtime.InteropServices;

namespace RusherLauncher.Backend;

internal static class LinuxDialogs
{
    private const int GTK_DIALOG_MODAL = 1;

    private const int GTK_MESSAGE_INFO = 0;
    private const int GTK_MESSAGE_WARNING = 1;
    private const int GTK_MESSAGE_QUESTION = 2;
    private const int GTK_MESSAGE_ERROR = 3;

    private const int GTK_BUTTONS_OK = 1;
    private const int GTK_BUTTONS_YES_NO = 4;

    private const int GTK_RESPONSE_YES = -8;

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern int gtk_init_check(
        IntPtr argc,
        IntPtr argv);

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr gtk_message_dialog_new(
        IntPtr parent,
        int flags,
        int type,
        int buttons,
        string messageFormat);

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern void gtk_message_dialog_set_text(
        IntPtr dialog,
        string message);

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern void gtk_window_set_title(
        IntPtr window,
        string title);

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern int gtk_dialog_run(IntPtr dialog);

    [DllImport("libgtk-3.so.0", CallingConvention = CallingConvention.Cdecl)]
    private static extern void gtk_widget_destroy(IntPtr widget);

    private static int Show(
        string title,
        string message,
        int messageType,
        int buttons)
    {
        if (gtk_init_check(IntPtr.Zero, IntPtr.Zero) == 0)
        {
            throw new InvalidOperationException(
                "Impossible d'initialiser GTK3.");
        }

        // Le format est volontairement vide.
        // Le texte est défini séparément avec gtk_message_dialog_set_text.
        IntPtr dialog = gtk_message_dialog_new(
            IntPtr.Zero,
            GTK_DIALOG_MODAL,
            messageType,
            buttons,
            "");

        if (dialog == IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "Impossible de créer la boîte de dialogue GTK3.");
        }

        try
        {
            gtk_window_set_title(dialog, title);
            gtk_message_dialog_set_text(dialog, message);

            return gtk_dialog_run(dialog);
        }
        finally
        {
            gtk_widget_destroy(dialog);
        }
    }

    public static void ShowError(string title, string message)
        => Show(title, message, GTK_MESSAGE_ERROR, GTK_BUTTONS_OK);

    public static void ShowWarning(string title, string message)
        => Show(title, message, GTK_MESSAGE_WARNING, GTK_BUTTONS_OK);

    public static void ShowInformation(string title, string message)
        => Show(title, message, GTK_MESSAGE_INFO, GTK_BUTTONS_OK);

    public static bool ShowConfirmation(string title, string message)
        => Show(title, message, GTK_MESSAGE_QUESTION, GTK_BUTTONS_YES_NO)
            == GTK_RESPONSE_YES;
}