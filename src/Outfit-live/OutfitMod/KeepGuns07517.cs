using System;
using System.Linq;

namespace OutfitMod;

// 0.7.517 (Mike 12 Dec 23:43 Q11 "where do their weapons go? why do they lose their weapons when joining" -> 00:14 "KEEP THEM").
// The hand-a-gun rule stripped a new man's own guns at his first spawn (Alva Youngblood lost a Cattleman, two
// Double-Actions and a Carbine) and they were simply deleted. Now a man who only just joined keeps the guns he
// carried: they become his own kit (like guns you hand him) before the strip, up to 4.
// Log [KEEPGUNS]. Kill switch: Outfit.ini RecruitKeepsGuns=false.
public sealed partial class OutfitScript
{
	private const int KeepGunsFreshMin07517 = 90;

	private void KeepOwnGuns07517(int ped, Member m)
	{
		if (!Cfg.RecruitKeepsGuns07517 || !Cfg.HandGunsEnabled || m == null || m.StdKit || ped == 0 || m.Handed.Count > 0)
		{
			return;
		}
		long gm = GameMin();
		if (gm - m.JoinedMin > KeepGunsFreshMin07517 || gm < m.JoinedMin)
		{
			return;
		}
		try
		{
			int cap = Math.Max(Cfg.HandGunMax, 4);
			foreach (string w in AllGuns)
			{
				bool has = false;
				try
				{
					has = N.HasWeapon(ped, N.Hash2(w));
				}
				catch
				{
				}
				if (has)
				{
					HandGuns.Add(m.Handed, w, Cfg.HandGunAmmo, cap);
				}
			}
			if (m.Handed.Count > 0)
			{
				Store.Dirty();
				Log.Info("[KEEPGUNS] " + (m.Name ?? "?") + " keeps his own guns: " + string.Join(", ", m.Handed.Select((string e) => Pretty(HandGuns.Name(e)))));
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[KEEPGUNS] " + ex.Message);
		}
	}
}
