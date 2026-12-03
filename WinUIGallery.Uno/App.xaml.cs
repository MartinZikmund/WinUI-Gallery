// Uno head bootstrap for the WinUI Gallery.
// Pairs (by x:Class="WinUIGallery.App") with the local App.xaml (a copy of the upstream
// resources). The upstream App.xaml.cs is excluded because it depends on WinAppSDK-only APIs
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

    /// <summary>
    /// Wires Uno's internal logging into Microsoft.Extensions.Logging. Add a provider
    /// (e.g. a console provider) to the factory to surface logs while debugging.
    /// </summary>
    public static void InitializeLogging()
    {
#if DEBUG
        var factory = LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Warning);
            builder.AddFilter("Uno", LogLevel.Warning);
            builder.AddFilter("Microsoft", LogLevel.Warning);
        });

        global::Uno.Extensions.LogExtensionPoint.AmbientLoggerFactory = factory;

#if HAS_UNO
        global::Uno.UI.Adapter.Microsoft.Extensions.Logging.LoggingAdapter.Initialize();
#endif
#endif
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        WindowHelper.TrackWindow(MainWindow);

        _ = EnsureWindowAsync(args.Arguments?.Trim() ?? string.Empty);
    }

    private async Task EnsureWindowAsync(string launchArguments)
    {
        try
        {
            MainWindow.Activate();
            await ControlInfoDataSource.Instance.GetGroupsAsync();
            await IconsDataSource.Instance.LoadIcons();

            MainWindow.AddNavigationMenuItems();
            ThemeHelper.Initialize();

            // Same routing as upstream's launch arguments: a group or item id opens that page.
            var targetPageType = typeof(HomePage);
            if (ControlInfoDataSource.Instance.Groups.Any(g => g.UniqueId == launchArguments))
            {
                targetPageType = typeof(SectionPage);
            }
            else if (ControlInfoDataSource.Instance.Groups.Any(g => g.Items.Any(i => i.UniqueId == launchArguments)))
            {
                targetPageType = typeof(ItemPage);
            }

            MainWindow.Navigate(targetPageType, targetPageType == typeof(HomePage) ? string.Empty : launchArguments);

            if (targetPageType == typeof(HomePage) &&
                MainWindow.NavigationView.MenuItems.Count > 0 &&
                MainWindow.NavigationView.MenuItems[0] is NavigationViewItem firstItem)
            {
                firstItem.IsSelected = true;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during window initialization: {ex}");
            global::System.Diagnostics.Debug.WriteLine($"Error during window initialization: {ex}");
        }
    }
}
