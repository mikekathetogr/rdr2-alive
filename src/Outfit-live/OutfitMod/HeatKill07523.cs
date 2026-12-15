using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.523 (#29, Mike: Heat hit squads almost never appear). Cause found in Heat.log: zero GRUDGE lines all session -
// no mod ever fed Heat's kill bus, so the grudge never reached the squad threshold. Each gang man you (or your men)
// kill now goes to Heat.v1.RecordKill as a member kill (+5 grudge, maybe a vendetta). Kill switch: Outfit.ini HeatKills=false.
public sealed partial class OutfitScript
{
	private readonly HashSet<int> _heatSent07523 = new HashSet<int>();

	private void HeatKill07523(int ped, string gang)
	{
		if (!Cfg.HeatKills07523 || ped == 0 || string.IsNullOrEmpty(gang) || IsOurGangId(gang))
		{
			return;
		}
		try
		{
			if (!_heatSent07523.Add(ped))
			{
				return;
			}
			if (_heatSent07523.Count > 200)
			{
				_heatSent07523.Clear();
				_heatSent07523.Add(ped);
			}
			if (!(AppDomain.CurrentDomain.GetData("Heat.v1.RecordKill") is Func<string, string, string, string> f))
			{
				return;
			}
			string r = f(gang, gang + ".ped" + ped, "member");
			Log.Info("[HEATKILL] " + gang + " man ped " + ped + " killed -> Heat: " + r);
		}
		catch (Exception ex)
		{
			Log.Dbg("heat kill: " + ex.Message);
		}
	}
}
