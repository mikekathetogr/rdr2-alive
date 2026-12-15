using System;

namespace OutfitMod;

internal interface IPersonSink
{
	void Show(string id, string text, Action action, bool enabled = true);
}
