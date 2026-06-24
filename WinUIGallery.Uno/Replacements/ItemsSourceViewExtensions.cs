// Shim for Microsoft.UI.Xaml.Controls.ItemsSourceView.IndexOf(object), which the gallery's
// ItemsRepeater sample uses but is not present in this Uno version (uno-private#2154 F8).
// Placed in the Microsoft.UI.Xaml.Controls namespace so it is in scope wherever ItemsSourceView is used.

namespace Microsoft.UI.Xaml.Controls;

internal static class ItemsSourceViewExtensions
{
    public static int IndexOf(this ItemsSourceView view, object item)
    {
        if (view is null)
        {
            return -1;
        }

        for (int i = 0; i < view.Count; i++)
        {
            if (Equals(view.GetAt(i), item))
            {
                return i;
            }
        }

        return -1;
    }
}
