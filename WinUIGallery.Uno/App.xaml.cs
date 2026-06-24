// Uno head bootstrap for the WinUI Gallery.
// Pairs (by x:Class="WinUIGallery.App") with the reused upstream App.xaml, which is
// included as the ApplicationDefinition by build/Reuse.targets. The upstream
// App.xaml.cs is excluded because it depends on WinAppSDK-only APIs
// (AppNotifications, BadgeNotifications, JumpList, Win32 keyboard hook).

using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinUIGallery.Helpers;
using WinUIGallery.Pages;

namespace WinUIGallery;

public partial class App : Application
{
    // Matches the static surface the reused gallery code expects (App.MainWindow).
    internal static MainWindow MainWindow { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        WindowHelper.TrackWindow(MainWindow);

        _ = EnsureWindowAsync();
    }

    private async Task EnsureWindowAsync()
    {
        await ControlInfoDataSource.Instance.GetGroupsAsync();
        await IconsDataSource.Instance.LoadIcons();

        MainWindow.AddNavigationMenuItems();
        ThemeHelper.Initialize();

        MainWindow.Navigate(typeof(HomePage), string.Empty);

        if (MainWindow.NavigationView.MenuItems.Count > 0 &&
            MainWindow.NavigationView.MenuItems[0] is NavigationViewItem firstItem)
        {
            firstItem.IsSelected = true;
        }

        MainWindow.Activate();
    }
}
