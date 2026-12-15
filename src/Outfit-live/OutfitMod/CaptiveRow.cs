using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class CaptiveRow
{
	public string Key;

	public string Label;

	public string Detail;

	public string Why;

	public bool On;

	public Action Act;

	public Func<List<CaptiveRow>> Sub;
}
