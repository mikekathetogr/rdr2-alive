using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class MenuTab
{
	public string Name;

	public Func<List<MenuItem>> Build;

	public MenuTab(string name, Func<List<MenuItem>> build)
	{
		Name = name;
		Build = build;
	}
}
