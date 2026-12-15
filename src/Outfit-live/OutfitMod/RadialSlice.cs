using System;

namespace OutfitMod;

internal sealed class RadialSlice
{
	public Func<string> Label;

	public string Sub;

	public Func<bool> On;

	public Func<string> Why;

	public Action Act;
}
