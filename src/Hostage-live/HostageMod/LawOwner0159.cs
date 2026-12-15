using System;

namespace HostageMod;

// 0.6.159 OWNERSHIP.md: Downed owns the law. Hostage no longer calls the wanted/bounty natives itself - it asks Downed
// (DownedMod.v1.ClearLaw). "pursuit: ..." = wanted only, bounty kept; anything else = full clear (arrest settled).
// Kill switch: Hostage.ini [Captives] OwnerLaw=false (old direct calls).
public partial class HostageScript
{
	internal static bool OwnerLaw0159 = true;

	internal static void LawClear0159(string why, bool settleBounty)
	{
		string key = (settleBounty ? "Hostage " : "pursuit: Hostage ") + why;
		if (OwnerLaw0159)
		{
			try
			{
				if (AppDomain.CurrentDomain.GetData("DownedMod.v1.ClearLaw") is Func<string, bool> f)
				{
					f(key);
					return;
				}
			}
			catch
			{
			}
			Log.Info("[OWNERCHECK] Hostage law clear '" + why + "' skipped - Downed's ClearLaw bus is not up (Downed 0.1.35+ owns the law)");
			return;
		}
		try
		{
			if (settleBounty)
			{
				RDR2.Native.Function.Call(665016653387336985uL, N.PlayerId(), 0); // OWNER-FALLBACK law: OwnerLaw=false only
				RDR2.Native.Function.Call(14370745770113830298uL, N.PlayerId()); // OWNER-FALLBACK law: OwnerLaw=false only
			}
			RDR2.Native.Function.Call(444530670779643165uL, N.PlayerId()); // OWNER-FALLBACK law: OwnerLaw=false only
		}
		catch
		{
		}
	}
}