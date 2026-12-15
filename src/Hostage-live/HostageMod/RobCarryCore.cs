using System;
using System.Collections.Generic;
using System.Linq;

namespace HostageMod;

public static class RobCarryCore
{
	public enum Kind
	{
		None,
		Side,
		Long
	}

	public sealed class Carry
	{
		public int Ped;

		public uint Model;

		public bool Leader;

		public int CashCents;

		public readonly Dictionary<string, int> Items = new Dictionary<string, int>();

		public readonly List<string> GunsGiven = new List<string>();

		public int At;

		public int FarSince = -1;

		public bool LootSeen;

		public bool FullyAtDeath;

		public bool DeadSeen;

		public bool Empty
		{
			get
			{
				if (CashCents <= 0 && Items.Count == 0)
				{
					return GunsGiven.Count == 0;
				}
				return false;
			}
		}

		public string Pretty()
		{
			List<string> parts = new List<string>();
			if (CashCents > 0)
			{
				parts.Add("$" + Dollars(CashCents));
			}
			if (Items.Count > 0)
			{
				parts.Add(Items.Values.Sum() + " valuables (" + string.Join(", ", Items.Select((KeyValuePair<string, int> kv) => kv.Key + " x" + kv.Value)) + ")");
			}
			if (GunsGiven.Count > 0)
			{
				parts.Add("guns " + string.Join(", ", GunsGiven));
			}
			if (parts.Count != 0)
			{
				return string.Join(", ", parts);
			}
			return "nothing";
		}
	}

	public enum Verdict
	{
		Keep,
		Return,
		Lost
	}

	public static bool Enabled = true;

	public static bool TakeGuns = true;

	public static int MaxGunsPerMan = 2;

	public static int GunAmmo = 60;

	public static float EscapeDistance = 300f;

	public static int EscapeMs = 30000;

	public static int MaxAgeMs = 1800000;

	public static float LootRadius = 3f;

	public static readonly string[] Guns = new string[38]
	{
		"WEAPON_REVOLVER_CATTLEMAN", "WEAPON_REVOLVER_CATTLEMAN_MEXICAN", "WEAPON_REVOLVER_CATTLEMAN_PIG", "WEAPON_REVOLVER_CATTLEMAN_JOHN", "WEAPON_REVOLVER_DOUBLEACTION", "WEAPON_REVOLVER_DOUBLEACTION_EXOTIC", "WEAPON_REVOLVER_DOUBLEACTION_GAMBLER", "WEAPON_REVOLVER_DOUBLEACTION_MICAH", "WEAPON_REVOLVER_LEMAT", "WEAPON_REVOLVER_NAVY",
		"WEAPON_REVOLVER_NAVY_CROSSOVER", "WEAPON_REVOLVER_SCHOFIELD", "WEAPON_REVOLVER_SCHOFIELD_GOLDEN", "WEAPON_REVOLVER_SCHOFIELD_CALLOWAY", "WEAPON_PISTOL_M1899", "WEAPON_PISTOL_MAUSER", "WEAPON_PISTOL_SEMIAUTO", "WEAPON_PISTOL_VOLCANIC", "WEAPON_REPEATER_CARBINE", "WEAPON_REPEATER_EVANS",
		"WEAPON_REPEATER_HENRY", "WEAPON_REPEATER_WINCHESTER", "WEAPON_REPEATER_LANCASTER", "WEAPON_RIFLE_BOLTACTION", "WEAPON_RIFLE_SPRINGFIELD", "WEAPON_RIFLE_VARMINT", "WEAPON_RIFLE_ELEPHANT", "WEAPON_SNIPERRIFLE_CARCANO", "WEAPON_SNIPERRIFLE_ROLLINGBLOCK", "WEAPON_SNIPERRIFLE_ROLLINGBLOCK_EXOTIC",
		"WEAPON_SHOTGUN_DOUBLEBARREL", "WEAPON_SHOTGUN_DOUBLEBARREL_EXOTIC", "WEAPON_SHOTGUN_PUMP", "WEAPON_SHOTGUN_REPEATING", "WEAPON_SHOTGUN_SAWEDOFF", "WEAPON_SHOTGUN_SEMIAUTO", "WEAPON_BOW", "WEAPON_BOW_IMPROVED"
	};

	public static Kind KindOf(string weapon)
	{
		if (string.IsNullOrEmpty(weapon))
		{
			return Kind.None;
		}
		string w = weapon.ToUpperInvariant();
		if (!w.StartsWith("WEAPON_"))
		{
			return Kind.None;
		}
		if (w.Contains("KNIFE") || w.Contains("LASSO") || w.Contains("MELEE") || w.Contains("THROWN") || w.Contains("KIT_") || w.Contains("FISHINGROD") || w.Contains("LANTERN") || w.Contains("BINOCULAR") || w.Contains("CAMERA") || w.Contains("MOONSHINEJUG"))
		{
			return Kind.None;
		}
		if (w.Contains("_DUALWIELD"))
		{
			return Kind.None;
		}
		if (w.StartsWith("WEAPON_REVOLVER_") || w.StartsWith("WEAPON_PISTOL_"))
		{
			return Kind.Side;
		}
		if (w.StartsWith("WEAPON_REPEATER_") || w.StartsWith("WEAPON_RIFLE_") || w.StartsWith("WEAPON_SNIPERRIFLE_") || w.StartsWith("WEAPON_SHOTGUN_") || w == "WEAPON_BOW" || w == "WEAPON_BOW_IMPROVED")
		{
			return Kind.Long;
		}
		return Kind.None;
	}

	public static Dictionary<int, List<string>> Spread(IList<string> guns, int leader, IList<int> men, int maxPerMan)
	{
		Dictionary<int, List<string>> res = new Dictionary<int, List<string>>();
		if (guns == null || guns.Count == 0 || leader == 0)
		{
			return res;
		}
		List<int> order = new List<int> { leader };
		if (men != null)
		{
			foreach (int j in men)
			{
				if (j != 0 && !order.Contains(j))
				{
					order.Add(j);
				}
			}
		}
		int cap = Math.Max(1, maxPerMan);
		foreach (string g in guns)
		{
			Kind i = KindOf(g);
			int pick = 0;
			foreach (int p in order)
			{
				res.TryGetValue(p, out var have);
				if ((have?.Count ?? 0) < cap && (have == null || !have.Any((string h) => KindOf(h) == i)))
				{
					pick = p;
					break;
				}
			}
			if (pick == 0)
			{
				pick = leader;
			}
			if (!res.TryGetValue(pick, out var list))
			{
				list = (res[pick] = new List<string>());
			}
			list.Add(g);
		}
		return res;
	}

	public static string Dollars(int cents)
	{
		return cents / 100 + "." + (Math.Abs(cents) % 100).ToString("00");
	}

	public static Verdict Judge(Carry c, int now, bool exists, uint model, bool dead, int looter, int player, bool fully, float dist, out string why)
	{
		why = "";
		if (c == null)
		{
			why = "no record";
			return Verdict.Lost;
		}
		if (!exists || (c.Model != 0 && model != 0 && model != c.Model))
		{
			why = ((dead || c.DeadSeen) ? "body despawned before you looted it" : "he despawned");
			return Verdict.Lost;
		}
		if (dead)
		{
			if (!c.DeadSeen)
			{
				c.DeadSeen = true;
				c.FullyAtDeath = fully;
			}
			if (looter != 0 && looter == player)
			{
				c.LootSeen = true;
				why = "you are looting his body";
				return Verdict.Keep;
			}
			if (c.LootSeen && looter != player)
			{
				why = "you looted his body";
				return Verdict.Return;
			}
			if (fully && !c.FullyAtDeath && dist <= LootRadius)
			{
				why = "his body was looted with you next to it";
				return Verdict.Return;
			}
			if (now - c.At > MaxAgeMs)
			{
				why = "nobody looted him in " + MaxAgeMs / 60000 + " min";
				return Verdict.Lost;
			}
			return Verdict.Keep;
		}
		if (dist > EscapeDistance)
		{
			if (c.FarSince < 0)
			{
				c.FarSince = now;
			}
			if (now - c.FarSince >= EscapeMs)
			{
				why = "he got away (" + dist.ToString("0") + " m off for " + EscapeMs / 1000 + " s)";
				return Verdict.Lost;
			}
		}
		else
		{
			c.FarSince = -1;
		}
		if (now - c.At > MaxAgeMs)
		{
			why = "he kept it (" + MaxAgeMs / 60000 + " min)";
			return Verdict.Lost;
		}
		return Verdict.Keep;
	}

	public static List<string> GunsToReturn(IEnumerable<string> given, Func<string, bool> mikeHas)
	{
		List<string> res = new List<string>();
		if (given == null)
		{
			return res;
		}
		foreach (string g in given)
		{
			if ((mikeHas == null || !mikeHas(g)) && !res.Contains(g))
			{
				res.Add(g);
			}
		}
		return res;
	}

	public static int FallbackValueCents(string item)
	{
		string w = (item ?? "").ToUpperInvariant();
		if (w.Contains("GOLDBAR_LARGE"))
		{
			return 50000;
		}
		if (w.Contains("GOLDBAR_SMALL"))
		{
			return 25000;
		}
		if (w.Contains("GOLD_NUGGET"))
		{
			return 300;
		}
		if (w.Contains("JEWELRYBAG_LG"))
		{
			return 6000;
		}
		if (w.Contains("JEWELRYBAG_SM"))
		{
			return 3000;
		}
		if (w.Contains("GOLDTOOTH"))
		{
			return 200;
		}
		int b = (w.Contains("PLATINUM") ? 3500 : (w.Contains("GOLD") ? 2500 : (w.Contains("SILVER") ? 1200 : 1000)));
		if (w.Contains("POCKET_WATCH"))
		{
			b += 500;
		}
		return b;
	}
}
