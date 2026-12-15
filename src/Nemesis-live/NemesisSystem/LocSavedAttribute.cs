using System;

namespace NemesisSystem;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
internal sealed class LocSavedAttribute : Attribute
{
}
