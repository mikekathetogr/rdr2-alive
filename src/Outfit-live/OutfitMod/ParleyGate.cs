using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class ParleyGate
{
	public sealed class TargetFacts
	{
		public bool Exists = true;

		public bool Dead;

		public bool IsPlayer;

		public float Dist;

		public float Range = 3.2f;

		public bool HostageOrHeld;

		public bool Down;

		public bool RaidingPost;

		public bool OwnMan;

		public bool Fleeing;

		public bool InCombatWithYou;

		public bool Melee;

		public string Gang;
	}

	private static readonly HashSet<string> NotRival = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "vdl", "army", "wapiti", "law", "lawmen", "cop" };

	public static bool RivalFaction(string f)
	{
		if (!string.IsNullOrWhiteSpace(f))
		{
			return !NotRival.Contains(f.Trim());
		}
		return false;
	}

	public static string ResolveGang(string nemAffil, string postedGang, string faction, out string via)
	{
		via = null;
		if (!string.IsNullOrWhiteSpace(nemAffil))
		{
			via = "nemesis";
			return nemAffil.Trim().ToLowerInvariant();
		}
		if (!string.IsNullOrWhiteSpace(postedGang) && !string.Equals(postedGang.Trim(), "vdl", StringComparison.OrdinalIgnoreCase))
		{
			via = "posted";
			return postedGang.Trim().ToLowerInvariant();
		}
		if (RivalFaction(faction))
		{
			via = "faction";
			return faction.Trim().ToLowerInvariant();
		}
		return null;
	}

	public static string PlayerWhy(bool parleyEnabled, bool armed, bool onMount, bool carrying)
	{
		if (!parleyEnabled)
		{
			return "Parley is switched off (ParleyEnabled)";
		}
		if (armed)
		{
			return "armed (holster your gun)";
		}
		if (onMount)
		{
			return "you are on a horse";
		}
		if (carrying)
		{
			return "you are carrying something";
		}
		return null;
	}

	public static string TargetWhy(TargetFacts f)
	{
		if (f == null || !f.Exists)
		{
			return "gone";
		}
		if (f.IsPlayer)
		{
			return "that is you";
		}
		if (f.Dead)
		{
			return "dead";
		}
		if (f.Dist > f.Range + 0.4f)
		{
			return "too far (" + f.Dist.ToString("0.0", CultureInfo.InvariantCulture) + " m, range " + f.Range.ToString("0.0", CultureInfo.InvariantCulture) + " m)";
		}
		if (f.HostageOrHeld)
		{
			return "a hostage or held by another mod";
		}
		if (f.OwnMan)
		{
			return "one of your men, or part of a raid / guard scene";
		}
		if (f.Down)
		{
			return "tied, cuffed, hands up, down or being grabbed";
		}
		if (f.RaidingPost)
		{
			return "he is out raiding";
		}
		if (string.IsNullOrEmpty(f.Gang))
		{
			return "not a rival gang man (no post, no Nemesis gang, faction unknown)";
		}
		if (f.Fleeing)
		{
			return "he is fleeing";
		}
		if (f.InCombatWithYou)
		{
			return "he is fighting you";
		}
		if (f.Melee)
		{
			return "he is in a fistfight";
		}
		return null;
	}
}
