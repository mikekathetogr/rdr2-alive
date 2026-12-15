using System;
using System.Linq;

namespace OutfitMod;

// 0.7.513 (Mike 12 Dec 23:24 / 23:43 / 23:44 / 23:57 "why for the lords sake cant they keep one fucking name"):
// a man had two names - the one Nemesis showed over his head (Alva Youngblood, Alpheus Holcomb) and the one Outfit
// stored when he joined (Rufus Vance, Abe Slade), and Outfit then wrote its name over Nemesis'.
// Now the name you saw first wins for life: if Nemesis' table already has a real name for that man, the join keeps it,
// and a freshly joined member whose stored name differs is renamed to it instead of overwriting Nemesis.
// Members who joined earlier keep the name they have now (no second rename).
// Log [ONENAME]. Kill switch: Outfit.ini OneLifeName=false.
public sealed partial class OutfitScript
{
	private const int OneLifeFreshMin07513 = 90;

	// The name Nemesis showed for this ped when it is a real name, else null.
	private string LifeName07513(int ped)
	{
		if (!Cfg.OneLifeName07513 || ped == 0)
		{
			return null;
		}
		return NemTableName07511(ped);
	}

	// Join paths: replace an Outfit-picked name with the one Nemesis already shows.
	private string KeepLifeName07513(int ped, string name, string where)
	{
		string life = LifeName07513(ped);
		if (life == null || string.Equals(life, name, StringComparison.OrdinalIgnoreCase))
		{
			return name;
		}
		Log.Info("[ONENAME] ped " + ped + " (" + where + "): keeps the name you saw, " + life + " (Outfit had " + (name ?? "-") + ")");
		return life;
	}

	// ClaimName: a member who only just joined under another name takes Nemesis' name instead. Returns the name to claim.
	private string ClaimLifeName07513(int ped, string name)
	{
		string life = LifeName07513(ped);
		if (life == null || string.Equals(life, name, StringComparison.OrdinalIgnoreCase))
		{
			return name;
		}
		try
		{
			long gm = GameMin();
			Member m = Store.Data.Members?.FirstOrDefault((Member x) => x != null && x.State != "dead" && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
			if (m == null || gm - m.JoinedMin > OneLifeFreshMin07513 || gm < m.JoinedMin)
			{
				return name;
			}
			if (Store.Data.Members.Any((Member x) => x != m && x != null && x.State != "dead" && string.Equals(x.Name, life, StringComparison.OrdinalIgnoreCase)))
			{
				return name;
			}
			Log.Info("[ONENAME] member " + (m.Id ?? "?") + " '" + name + "' -> '" + life + "' (ped " + ped + ", the name Nemesis showed)");
			m.Name = life;
			Store.Dirty();
			return life;
		}
		catch
		{
			return name;
		}
	}
}

