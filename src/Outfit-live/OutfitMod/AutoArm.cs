using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class AutoArm
{
	public const string Held = "held";

	public const string Carried = "carried";

	public const string Chest = "chest";

	public const string None = "none";

	public static int Rank(string w)
	{
		if (string.IsNullOrEmpty(w))
		{
			return 0;
		}
		string i = w.ToUpperInvariant();
		int tie = ((i.Contains("CARCANO") || i.Contains("EVANS") || i.Contains("SEMIAUTO") || i.Contains("M1899") || i.Contains("MAUSER")) ? 8 : ((i.Contains("HENRY") || i.Contains("WINCHESTER") || i.Contains("LEMAT") || i.Contains("SCHOFIELD") || i.Contains("PUMP") || i.Contains("BOLTACTION")) ? 5 : 0));
		if (i.Contains("SNIPERRIFLE") || i.Contains("BOLTACTION") || i.Contains("SPRINGFIELD"))
		{
			return 50 + tie;
		}
		if (i.Contains("REPEATER") || i.StartsWith("WEAPON_RIFLE"))
		{
			return 40 + tie;
		}
		if (i.Contains("SHOTGUN"))
		{
			return 30 + tie;
		}
		if (i.Contains("PISTOL") || i.Contains("LEMAT") || i.Contains("SCHOFIELD"))
		{
			return 20 + tie;
		}
		if (i.Contains("REVOLVER") || i.Contains("CATTLEMAN"))
		{
			return 10 + tie;
		}
		return 1;
	}

	public static string Best(IList<string> guns)
	{
		string best = null;
		int br = -1;
		if (guns == null)
		{
			return null;
		}
		foreach (string gun in guns)
		{
			string w = HandGuns.Name(gun);
			if (!string.IsNullOrEmpty(w))
			{
				int r = Rank(w);
				if (r > br)
				{
					br = r;
					best = w;
				}
			}
		}
		return best;
	}

	public static string HeldPick(string held, IList<string> offer)
	{
		if (string.IsNullOrEmpty(held) || offer == null)
		{
			return null;
		}
		foreach (string g in offer)
		{
			if (string.Equals(g, held, StringComparison.OrdinalIgnoreCase))
			{
				return g;
			}
		}
		return null;
	}

	public static string Source(string heldOffer, string bestCarried, string bestChest)
	{
		if (!string.IsNullOrEmpty(heldOffer))
		{
			return "held";
		}
		if (!string.IsNullOrEmpty(bestCarried))
		{
			return "carried";
		}
		if (!string.IsNullOrEmpty(bestChest))
		{
			return "chest";
		}
		return "none";
	}

	public static string Gun(string heldOffer, string bestCarried, string bestChest)
	{
		return Source(heldOffer, bestCarried, bestChest) switch
		{
			"chest" => bestChest, 
			"carried" => bestCarried, 
			"held" => heldOffer, 
			_ => null, 
		};
	}

	public static bool MayWrite(bool armMenu, bool aliveAwake)
	{
		return !armMenu && aliveAwake;
	}

	public static bool ShowTalkGunRows(bool armMenu)
	{
		return armMenu;
	}

	public static bool ShopGetsArmOption(bool shopMenu, bool manNear)
	{
		return shopMenu && manNear;
	}

	public static string Say(string name, string source, string pretty)
	{
		if (string.IsNullOrEmpty(pretty))
		{
			pretty = "gun";
		}
		return source switch
		{
			"held" => (name ?? "He") + " takes your " + pretty + ".", 
			"carried" => (name ?? "He") + " keeps his " + pretty + " in hand.", 
			"chest" => (name ?? "He") + " takes the " + pretty + " from the chest.", 
			_ => null, 
		};
	}
}
