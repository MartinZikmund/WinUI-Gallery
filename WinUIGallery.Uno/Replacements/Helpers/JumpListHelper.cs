// Uno replacement for WinUIGallery/Helpers/JumpListHelper.cs.
// Taskbar JumpLists (Windows.UI.StartScreen) are a Windows-only shell feature; no-op on Uno.

using System.Threading.Tasks;

namespace WinUIGallery.Helpers;

internal static class JumpListHelper
{
    public static Task UpdateJumpListAsync() => Task.CompletedTask;
}
