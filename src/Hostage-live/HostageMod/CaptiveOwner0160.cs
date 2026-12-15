using System;
using System.Linq;

namespace HostageMod;

// Stability 14 Dec 2026, owner rewrite part 2 (OWNERSHIP.md: Hostage owns captive state).
// One question, one answer: HostageMod.v1.IsCaptive(ped) = true when the man is your hostage (Hostage list), in your
// captive group, or an Outfit camp/transit captive. Other mods ask this instead of each asking Outfit on its own.
// Nothing is removed: Outfit still publishes OutfitMod.v1.IsCaptive and readers fall back to it.
// Hostage.ini [Owner] CaptiveBus=false withdraws it.
public partial class HostageScript
{
	internal static bool CaptiveBus0160 = true;

	private bool _captiveBusOn0160;

	private void CaptiveOwnerTick0160()
	{
		if (CaptiveBus0160 == _captiveBusOn0160)
		{
			return;
		}
		_captiveBusOn0160 = CaptiveBus0160;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.IsCaptive", CaptiveBus0160 ? new Func<int, bool>(IsCaptiveAny0160) : null);
			Log.Info("[OWNERCHECK] captive bus HostageMod.v1.IsCaptive " + (CaptiveBus0160 ? "published - Hostage answers who is a captive" : "withdrawn"));
		}
		catch
		{
		}
	}

	internal bool IsCaptiveAny0160(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (List.ToArray().Any((Hostage x) => x != null && !x.Finished && x.Ped == ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (_captiveRel != 0 && N.Exists(ped) && N.RelGroup(ped) == _captiveRel)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive") is Func<int, bool> oc && oc(ped);
		}
		catch
		{
			return false;
		}
	}
}
