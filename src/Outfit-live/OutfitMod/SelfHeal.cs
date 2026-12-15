using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class SelfHeal
{
	private static readonly HashSet<string> LightTypes = new HashSet<string>(StringComparer.Ordinal) { "Flesh", "Bruise" };

	public static string SeriousLabel(string type)
	{
		switch (type ?? "")
		{
		case "Flesh":
		case "Bruise":
			return null;
		case "Fracture":
			return "broken bone";
		case "Concussion":
			return "concussion";
		case "Aorta":
		case "VenaCava":
		case "NeckArtery":
		case "FemoralArtery":
		case "BrachialArtery":
			return "artery";
		default:
			return "organ";
		}
	}

	public static void ParseWounds(string q, SelfHealView v)
	{
		if (v == null || string.IsNullOrEmpty(q))
		{
			return;
		}
		string[] array = q.Split(';');
		foreach (string kv in array)
		{
			switch (kv)
			{
			case "state=dead":
				v.Alive = false;
				continue;
			case "down=1":
			case "ko=1":
			case "unconscious=1":
			case "cantstand=1":
			case "lfd=1":
				v.WoundsDown = true;
				continue;
			case "nopulse=1":
				v.NoPulse = true;
				v.WoundsDown = true;
				continue;
			case "revivable=1":
				v.Revivable = true;
				continue;
			}
			if (kv.StartsWith("blood=", StringComparison.Ordinal))
			{
				if (float.TryParse(kv.Substring(6), NumberStyles.Float, CultureInfo.InvariantCulture, out var b))
				{
					v.Blood = b;
				}
				continue;
			}
			if (kv.StartsWith("shock=", StringComparison.Ordinal))
			{
				if (int.TryParse(kv.Substring(6), NumberStyles.Integer, CultureInfo.InvariantCulture, out var s))
				{
					v.Shock = s;
				}
				continue;
			}
			if (!kv.StartsWith("wounds=", StringComparison.Ordinal))
			{
				continue;
			}
			int open = 0;
			int light = 0;
			int serious = 0;
			string why = null;
			string[] array2 = kv.Substring(7).Split('|');
			foreach (string w in array2)
			{
				if (w.Length == 0)
				{
					continue;
				}
				int at = w.IndexOf('@');
				string type = ((at < 0) ? w : w.Substring(0, at));
				bool closed = w.IndexOf("+bandaged", StringComparison.Ordinal) >= 0 || w.IndexOf("+sealed", StringComparison.Ordinal) >= 0;
				string s2 = SeriousLabel(type);
				if (s2 != null)
				{
					serious++;
					if (why == null)
					{
						why = s2;
					}
				}
				else if (!closed)
				{
					open++;
					light++;
				}
			}
			v.OpenWounds = open;
			v.OpenLight = light;
			v.Serious = serious;
			v.SeriousWhy = why;
		}
	}

	public static bool Hurt(SelfHealCfg c, SelfHealView v)
	{
		if (v != null)
		{
			if (v.OpenLight <= 0 && !(v.Blood < c.BloodBelow))
			{
				return v.Health01 < c.HpBelow;
			}
			return true;
		}
		return false;
	}

	public static string SeriousWhy(SelfHealCfg c, SelfHealView v)
	{
		if (v == null)
		{
			return "gone";
		}
		if (v.Serious > 0)
		{
			return v.SeriousWhy ?? "organ";
		}
		if (v.Blood < c.SeriousBloodBelow)
		{
			return "lost a lot of blood";
		}
		if (v.Shock >= c.SeriousShock)
		{
			return "in shock";
		}
		return null;
	}

	public static string Block(SelfHealCfg c, SelfHealView v)
	{
		if (c == null || !c.Enabled)
		{
			return "off";
		}
		if (v == null || !v.Exists || !v.Alive)
		{
			return "gone";
		}
		if (v.Mission)
		{
			return "story mission";
		}
		if (v.WoundsDown)
		{
			return "down (Wounds owns him)";
		}
		if (v.Posted)
		{
			return "posted";
		}
		if (v.Mounted || v.InVehicle)
		{
			return "riding";
		}
		if (v.Ragdoll || v.Writhe)
		{
			return "on the ground";
		}
		if (v.Hogtied || v.Carried)
		{
			return "tied / carried";
		}
		if (v.HeldByOther)
		{
			return "another mod holds him";
		}
		if (v.Arresting)
		{
			return "holding a man";
		}
		if (v.OnJob)
		{
			return "on an order";
		}
		if (v.InCombat)
		{
			return "fighting";
		}
		if (v.PlayerInCombat)
		{
			return "you are fighting";
		}
		if (v.PlayerMounting)
		{
			return "you are riding";
		}
		if (v.CalmForMs < c.CalmMs)
		{
			return "not calm yet";
		}
		if (!Hurt(c, v))
		{
			return "not hurt";
		}
		string s = SeriousWhy(c, v);
		if (s != null)
		{
			return "needs a doctor (" + s + ")";
		}
		if (c.PerDay <= 0 || v.UsedToday >= c.PerDay)
		{
			return "patch-up limit reached today";
		}
		if (v.CoolLeftMs > 0)
		{
			return "just patched up";
		}
		if (c.NeedMeds && SelfHealMeds.Pick(v.PocketLeft, v.CampLeft, c.CampUnits) == MedSource.None)
		{
			return "no bandages (pockets + camp stash empty)";
		}
		return null;
	}

	public static SelfHealStep Decide(SelfHealCfg c, SelfHealView v)
	{
		if (c == null || !c.Enabled || v == null || !v.Exists || v.Mission)
		{
			return SelfHealStep.None;
		}
		if (v.NoPulse && v.Revivable)
		{
			return SelfHealStep.Down;
		}
		if (!v.Alive)
		{
			return SelfHealStep.None;
		}
		if (v.WoundsDown)
		{
			return SelfHealStep.Down;
		}
		if (Hurt(c, v) && SeriousWhy(c, v) != null)
		{
			return SelfHealStep.NeedsHelp;
		}
		string b = Block(c, v);
		if (b == "no bandages (pockets + camp stash empty)")
		{
			return SelfHealStep.NoMeds;
		}
		if (b != null)
		{
			return SelfHealStep.None;
		}
		return SelfHealStep.Heal;
	}

	public static bool CapReached(SelfHealCfg c, int running)
	{
		return running >= Math.Max(0, c.MaxAtOnce);
	}

	public static SelfHealEnd Check(SelfHealCfg c, SelfHealView v, int startHp, int hpNow, int startedAt, int now, bool stillMine)
	{
		if (c == null || !c.Enabled)
		{
			return SelfHealEnd.Disabled;
		}
		if (v == null || !v.Exists || !v.Alive)
		{
			return SelfHealEnd.Gone;
		}
		if (v.Mission)
		{
			return SelfHealEnd.Mission;
		}
		if (v.WoundsDown || v.Ragdoll || v.Writhe)
		{
			return SelfHealEnd.Down;
		}
		if (v.InCombat || v.PlayerInCombat)
		{
			return SelfHealEnd.Fight;
		}
		if (startHp > 0 && hpNow > 0 && hpNow < startHp - Math.Max(1, c.HitHp))
		{
			return SelfHealEnd.Hit;
		}
		if (v.Mounted || v.InVehicle || v.PlayerMounting)
		{
			return SelfHealEnd.Mounted;
		}
		if (!stillMine || v.OnJob || v.Arresting || v.Posted)
		{
			return SelfHealEnd.Called;
		}
		if (v.HeldByOther || v.Hogtied || v.Carried)
		{
			return SelfHealEnd.Held;
		}
		if (now - startedAt >= c.HealMs)
		{
			return SelfHealEnd.Done;
		}
		return SelfHealEnd.None;
	}

	public static int HpAfter(SelfHealCfg c, int hp, int maxHp)
	{
		if (maxHp <= 0)
		{
			return hp;
		}
		int target = (int)Math.Round((float)maxHp * Math.Max(0f, Math.Min(1f, c.HpTo)));
		return Math.Min(maxHp, Math.Max(hp, target));
	}

	public static bool AskWounds(SelfHealCfg c, SelfHealView v)
	{
		if (v != null && SeriousWhy(c, v) == null)
		{
			if (v.OpenLight <= 0)
			{
				return v.Blood < 100f;
			}
			return true;
		}
		return false;
	}

	public static string Why(SelfHealEnd e)
	{
		return e switch
		{
			SelfHealEnd.Done => "patched up", 
			SelfHealEnd.Disabled => "self-heal turned off", 
			SelfHealEnd.Mission => "story mission", 
			SelfHealEnd.Gone => "gone / dead", 
			SelfHealEnd.Down => "went down (Wounds owns him)", 
			SelfHealEnd.Fight => "fight started", 
			SelfHealEnd.Hit => "hit while patching", 
			SelfHealEnd.Mounted => "mounting up", 
			SelfHealEnd.Called => "called away", 
			SelfHealEnd.Held => "taken by someone", 
			SelfHealEnd.Moved => "moved", 
			SelfHealEnd.NoMeds => "no bandages left by the time he finished", 
			_ => "", 
		};
	}

	public static string DoneMsg(string name)
	{
		return (string.IsNullOrEmpty(name) ? "Your man" : name) + " patched himself up.";
	}

	public static string LedgerLine(bool enabled, int doneToday, IList<string> patching, IList<string> needDoctor)
	{
		if (!enabled)
		{
			return null;
		}
		int p = patching?.Count ?? 0;
		int d = needDoctor?.Count ?? 0;
		if (doneToday <= 0 && p == 0 && d == 0)
		{
			return null;
		}
		List<string> parts = new List<string>();
		if (doneToday > 0)
		{
			parts.Add(doneToday + " patched up today");
		}
		if (p > 0)
		{
			parts.Add("now: " + string.Join(", ", patching));
		}
		if (d > 0)
		{
			parts.Add("needs a doctor: " + string.Join(", ", needDoctor));
		}
		return "  Crew self-heal: " + string.Join(" - ", parts);
	}

	public static int UsedToday(Dictionary<string, int> used, ref long usedDay, long today, string key)
	{
		if (used == null)
		{
			return 0;
		}
		if (usedDay != today)
		{
			used.Clear();
			usedDay = today;
		}
		if (key == null || !used.TryGetValue(key, out var i))
		{
			return 0;
		}
		return i;
	}

	public static void Spend(Dictionary<string, int> used, string key)
	{
		if (used != null && key != null)
		{
			used.TryGetValue(key, out var i);
			used[key] = i + 1;
		}
	}
}
