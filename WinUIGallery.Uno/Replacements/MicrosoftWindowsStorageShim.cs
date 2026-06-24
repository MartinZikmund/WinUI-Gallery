// Marker so the unused `using Microsoft.Windows.Storage;` in reused gallery files
// (e.g. ProtocolActivationClipboardHelper) resolves on Uno. The real WinAppSDK storage
// types are not provided here — files that actually use them (settings providers, pickers)
// are excluded/replaced. Keeping this empty avoids ambiguity with Windows.Storage.

namespace Microsoft.Windows.Storage;

internal static class UnoStorageNamespaceMarker
{
}
