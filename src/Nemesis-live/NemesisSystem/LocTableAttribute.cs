using System;

namespace NemesisSystem;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class LocTableAttribute : Attribute
{
	public string Prefix { get; }

	public LocTableAttribute(string prefix)
	{
		Prefix = prefix;
	}
}
