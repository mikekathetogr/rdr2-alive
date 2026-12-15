using System;

namespace OutfitMod;

// 0.7.497 (Mike 12 Dec 20:52 Q24: "check his log he said hell ride with me wtf then he fell down"): the release roll said
// JOINS ("I'll ride with you"), but the recruit step couldn't take him (he was down, bleeding out) - so he stayed a loose
// stranger, and the turn fallback wrongly marked another of your men (Irvin) a turncoat. Now, when he says he'll ride with
// you but can't be taken on right away, he goes on the willing list - the same as a man you patched up who wants to join:
// lock on and tap the ride key when he's up. If he's bleeding, Wounds stabilizes him so he doesn't die on the spot.
// Kill switch: Outfit.ini JoinsReallyRecruit=false.
public sealed partial class OutfitScript
{
	private void JoinsWilling07497(int ped, string name)
	{
		_willing.Add(ped);
		bool stab = false;
		try
		{
			if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.Command") is Func<string, int, string, bool> cmd)
			{
				stab = cmd("stabilize", ped, "");
			}
		}
		catch
		{
		}
		Log.Info("[JOINS] " + (name ?? ("ped " + ped)) + " said he'll ride with you - recruit couldn't take him yet, on the willing list" + (stab ? ", Wounds stabilized him" : ""));
		Report((name ?? "He") + " says he'll ride with you. \"You could've finished me.\" Lock on to him and tap " + RideKeyName() + " to take him on" + (stab ? " - he's patched enough not to bleed out." : "."));
	}
}
