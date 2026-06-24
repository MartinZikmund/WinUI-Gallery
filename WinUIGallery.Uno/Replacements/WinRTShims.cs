// Shim for the CsWinRT AOT-binding attribute used by the gallery's data models
// (Models/ControlInfoData.cs). Not present in this Uno version; no-op here.

using System;

namespace WinRT;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
internal sealed class GeneratedBindableCustomPropertyAttribute : Attribute
{
}
