// Uno replacement for WinUIGallery/Helpers/NativeMethods.cs (CsWin32 P/Invoke surface).
// Only the members reused gallery code references cross-platform are provided.

namespace WinUIGallery.Helpers;

internal partial class NativeMethods
{
    // The Uno head ships unpackaged on every target, so there is no MSIX package identity.
    internal static bool IsAppPackaged { get; } = false;
}
