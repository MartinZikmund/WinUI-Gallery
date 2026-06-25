// Minimal shim for the two CsWin32 calls reused MainWindow.xaml.cs makes
// (Windows.Win32.PInvoke.IsDebuggerPresent / DebugBreak). CsWin32 is not used on Uno,
// so we provide cross-platform equivalents via System.Diagnostics.Debugger.

namespace Windows.Win32;

internal static class PInvoke
{
    internal static bool IsDebuggerPresent() => global::System.Diagnostics.Debugger.IsAttached;

    internal static void DebugBreak()
    {
        if (global::System.Diagnostics.Debugger.IsAttached)
        {
            global::System.Diagnostics.Debugger.Break();
        }
    }
}
