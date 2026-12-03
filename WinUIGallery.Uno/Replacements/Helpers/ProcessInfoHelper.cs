// Uno replacement for WinUIGallery/Helpers/ProcessInfoHelper.cs.
// Upstream reads product/version metadata from the OS process' main module
// (System.Diagnostics.Process), which throws PlatformNotSupportedException on
// browser-wasm. We read the equivalent metadata from managed assembly attributes,
// which is available on every Uno target.

using System;
using System.Reflection;

namespace WinUIGallery.Helpers;

public static partial class ProcessInfoHelper
{
    private static readonly Assembly _assembly = typeof(ProcessInfoHelper).Assembly;

    public static string Version => GetVersion()?.ToString() ?? string.Empty;

    public static string VersionWithPrefix => $"v{Version}";

    public static string ProductName =>
        _assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product
        ?? _assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title
        ?? "WinUI Gallery";

    public static string ProductNameAndVersion => $"{ProductName} {VersionWithPrefix}";

    public static string Publisher =>
        _assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company
        ?? "Unknown Publisher";

    public static Version? GetVersion() => _assembly.GetName().Version;
}
