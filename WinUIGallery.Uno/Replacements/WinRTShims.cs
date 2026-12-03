// Shim for the CsWinRT AOT-binding attribute used by the gallery's data models
// (Models/ControlInfoData.cs). Not present in this Uno version; no-op here.

using System;

namespace WinRT;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
internal sealed class GeneratedBindableCustomPropertyAttribute : Attribute
{
}

// CsWinRT's COM cast helper (`this.As<ICompositionSupportsSystemBackdrop>()` in the SystemBackdrops
// sample windows). Uno types are plain managed objects, so a regular cast is the equivalent.
internal static class CastExtensions
{
    public static T As<T>(this object value) => (T)value;
}
