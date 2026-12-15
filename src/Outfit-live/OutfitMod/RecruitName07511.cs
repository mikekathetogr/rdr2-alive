using System;
using System.Collections;
using System.Linq;
using System.Reflection;

namespace OutfitMod;

// 0.7.511 (Mike 12 Dec 22:15): a man who joins through Nemesis talk was saved as "He".
// Nemesis passes its pronoun fallback when the talk has no record; Outfit stored it and then
// wrote "He" over Nemesis' real name (Matthias Darnell) in the name table.
// Now: a pronoun/placeholder join name is replaced by the name Nemesis' table already has for that man,
// a placeholder is never written over a real name in that table, and any saved member still called
// "He" is renamed (table name if the game still knows him, else a fresh period name).
// Kill switch: Outfit.ini RecruitRealName=false.
public sealed partial class OutfitScript
{
	// OWNER-FALLBACK names: only when Nemesis has no name for a placeholder member (0.7.537).
	private static readonly string[] _first07511 = { "Amos", "Caleb", "Silas", "Elias", "Jonah", "Wade", "Rufus", "Asa", "Ezra", "Hiram", "Jesse", "Levi", "Moses", "Obed", "Tobias", "Virgil" };

	private static readonly string[] _last07511 = { "Hale", "Pruitt", "Colter", "Brannan", "Sumner", "Tate", "Whitlock", "Garrity", "Mabry", "Rowe", "Stiles", "Keller", "Dunbar", "Hollis", "Pike", "Yates" };

	internal static bool PlaceholderName07511(string n)
	{
		if (string.IsNullOrWhiteSpace(n))
		{
			return true;
		}
		string t = n.Trim().ToLowerInvariant();
		if (t == "she" || t == "they" || t == "a rider" || t == "a stranger" || t == "someone" || t == "your man" || t == "outfit man" || t == "gang man")
		{
			return true;
		}
		return !PostIdentity.RealName(n);
	}

	// The name Nemesis' own table holds for this ped, or null.
	private string NemTableName07511(int ped)
	{
		if (ped == 0 || _nameClaimBroken)
		{
			return null;
		}
		try
		{
			object mod = NemMod();
			if (mod == null)
			{
				return null;
			}
			FieldInfo f = _fNamed ?? mod.GetType().GetField("_named", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			Type t = _tNamed ?? mod.GetType().GetNestedType("Named", BindingFlags.Public | BindingFlags.NonPublic);
			if (f == null || t == null || !(f.GetValue(mod) is IDictionary dict) || !dict.Contains(ped))
			{
				return null;
			}
			object cur = dict[ped];
			string n = (cur != null) ? (t.GetField("Name")?.GetValue(cur) as string) : null;
			return PlaceholderName07511(n) ? null : n.Trim();
		}
		catch
		{
			return null;
		}
	}

	// JoinCrew: swap a placeholder join name for the real one before anything is stored.
	private void RecruitJoinName07511(int ped, JoinCtx c, ref string name)
	{
		if (!Cfg.RecruitRealName07511 || !PlaceholderName07511(name))
		{
			return;
		}
		string real = NemTableName07511(ped);
		Log.Info("[RECRUITNAME] ped " + ped + " join name '" + (name ?? "-") + "' is a placeholder -> " + (real ?? "(none in Nemesis table, Outfit picks his name)") + " (0.7.511)");
		name = real;
		c.Name = real;
	}

	// ClaimName guard: never write a placeholder over the real name Nemesis already has.
	private bool ClaimWouldBlank07511(int ped, string name)
	{
		if (!Cfg.RecruitRealName07511 || !PlaceholderName07511(name))
		{
			return false;
		}
		return NemTableName07511(ped) != null;
	}

	// Saved members still named "He" (or another placeholder): rename once their ped is known.
	private void RepairMemberName07511(int ped, Member m)
	{
		if (!Cfg.RecruitRealName07511 || m == null || !PlaceholderName07511(m.Name))
		{
			return;
		}
		string to = (ped != 0) ? NemTableName07511(ped) : null;
		if (to == null)
		{
			to = NemNewName07537(m.Faction);
		}
		if (to == null)
		{
			// OWNER-FALLBACK names: Nemesis gave nothing.
			int h = Math.Abs((m.Id ?? "x").GetHashCode());
			for (int k = 0; k < 16 && to == null; k++)
			{
				string cand = _first07511[(h + k) % _first07511.Length] + " " + _last07511[(h / 7 + k * 3) % _last07511.Length];
				if (!Store.Data.Members.Any((Member x) => x != m && string.Equals(x.Name, cand, StringComparison.OrdinalIgnoreCase)))
				{
					to = cand;
				}
			}
		}
		if (to == null)
		{
			return;
		}
		Log.Info("[RECRUITNAME] member " + (m.Id ?? "?") + " '" + (m.Name ?? "-") + "' -> '" + to + "' (0.7.511)");
		m.Name = (ped != 0) ? Register07537(ped, to, "member repair") : to;
		Store.Dirty();
	}
}
