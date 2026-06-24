// Uno replacement for WinUIGallery/Helpers/IdleSynchronizer.cs.
// The upstream type is a Win32/WinAppSDK test-automation hook used only by the
// gallery's UI-test harness; on Uno it is a no-op.

namespace WinUIGallery.Helpers;

internal static class IdleSynchronizer
{
    public static void Init()
    {
    }

    public static string TryWait(out string log)
    {
        log = string.Empty;
        return string.Empty;
    }
}
