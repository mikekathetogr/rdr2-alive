using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class MenuItem
{
	public string Key;

	public string Label;

	public string Detail;

	public string Why;

	public bool On = true;

	public bool Info;

	public Action Act;

	public Func<List<MenuItem>> Sub;

	public string Full;

	public bool Stay;

	public Func<bool> OnBack;

	public Action OnOpen;

	public RichRow Rich;

	public float RichW;

	public bool RichAuto;

	public static MenuItem Row(string key, string label, string detail, bool on, string why, Action act)
	{
		return new MenuItem
		{
			Key = key,
			Label = label,
			Detail = detail,
			On = on,
			Why = (on ? null : why),
			Act = act
		};
	}

	public static MenuItem InfoRow(string key, string label, string detail)
	{
		return new MenuItem
		{
			Key = key,
			Label = label,
			Detail = detail,
			On = true,
			Info = true
		};
	}

	public static MenuItem From(string key, string label, Action act, bool on)
	{
		return new MenuItem
		{
			Key = key,
			Label = label,
			On = on,
			Why = (on ? null : ""),
			Act = act
		};
	}
}
