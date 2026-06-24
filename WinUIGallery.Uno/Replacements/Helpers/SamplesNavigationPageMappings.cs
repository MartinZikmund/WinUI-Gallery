// Uno replacement for the hand-written SamplesNavigationPageMappings.
// The upstream version maps WinAppSDK windowing sample-support pages (e.g.
// TabViewWindowingSamplePage) that are excluded on Uno. The NavigationView sample's
// in-sample sub-navigation degrades gracefully against an empty map.

using System;
using System.Collections.Generic;

namespace WinUIGallery.Helpers;

public partial class SamplesNavigationPageMappings
{
    public static Dictionary<string, Type> PageDictionary { get; } = new();
}
