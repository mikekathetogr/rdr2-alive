using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NemesisSystem;

internal static class P4DeathReportRules
{
	public const string S1 = "## 1. Hostages";

	public const string S2 = "## 2. Crew";

	public const string S3 = "## 3. Gear and money";

	public const string S4 = "## 4. Map and turf";

	public const string S5 = "## 5. Rats";

	public const string S6 = "## 6. Witnesses";

	private static bool B(string v, bool d)
	{
		if (v == null)
		{
			return d;
		}
		v = v.Trim().ToLowerInvariant();
		switch (v)
		{
		case "true":
		case "1":
		case "yes":
		case "on":
			return true;
		case "false":
		case "0":
		case "no":
		case "off":
			return false;
		default:
			return d;
		}
	}

	private static int I(string v, int d, int lo, int hi)
	{
		if (!int.TryParse((v ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		if (result >= lo)
		{
			if (result <= hi)
			{
				return result;
			}
			return hi;
		}
		return lo;
	}

	public static P4DrCfg Parse(string[] lines)
	{
		P4DrCfg p4DrCfg = new P4DrCfg();
		if (lines == null)
		{
			return p4DrCfg;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[DeathReport]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf('=');
				if (num <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num).Trim().ToLowerInvariant();
				string text3 = text.Substring(num + 1).Trim();
				if (text2 != "folder")
				{
					int num2 = text3.IndexOf(';');
					if (num2 >= 0)
					{
						text3 = text3.Substring(0, num2).Trim();
					}
				}
				switch (text2)
				{
				case "enabled":
					p4DrCfg.Enabled = B(text3, p4DrCfg.Enabled);
					break;
				case "notify":
					p4DrCfg.Notify = B(text3, p4DrCfg.Notify);
					break;
				case "snapshotseconds":
					p4DrCfg.SnapshotMs = I(text3, 3, 1, 30) * 1000;
					break;
				case "baselineseconds":
					p4DrCfg.BaselineMs = I(text3, 60, 5, 600) * 1000;
					break;
				case "settleseconds":
					p4DrCfg.SettleMs = I(text3, 8, 2, 60) * 1000;
					break;
				case "folder":
					if (text3.Length > 0)
					{
						p4DrCfg.Folder = text3;
					}
					break;
				}
			}
		}
		return p4DrCfg;
	}

	public static DateTime Athens(DateTime utc)
	{
		try
		{
			return TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time"));
		}
		catch
		{
		}
		try
		{
			return TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens"));
		}
		catch
		{
		}
		return utc.ToLocalTime();
	}

	public static string FileName(DateTime athens, bool test)
	{
		return "death-" + (test ? "TEST-" : "") + athens.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".md";
	}

	public static string GameClock(int year, int month0, int day, int h, int m)
	{
		if (month0 < 0 || month0 > 11)
		{
			return "unknown";
		}
		return "JanFebMarAprMayJunJulAugSepOctNovDec".Substring(month0 * 3, 3) + " " + day.ToString(CultureInfo.InvariantCulture) + ", " + year.ToString(CultureInfo.InvariantCulture) + " " + h.ToString("00", CultureInfo.InvariantCulture) + ":" + m.ToString("00", CultureInfo.InvariantCulture);
	}

	public static string Money(int cents)
	{
		if (cents < 0)
		{
			return "unknown";
		}
		return "$" + (cents / 100).ToString(CultureInfo.InvariantCulture) + "." + (cents % 100).ToString("00", CultureInfo.InvariantCulture);
	}

	public static bool IsCaptiveReason(string why)
	{
		if (string.IsNullOrEmpty(why))
		{
			return false;
		}
		if (!why.StartsWith("your captive", StringComparison.Ordinal))
		{
			return why.StartsWith("pinned by you", StringComparison.Ordinal);
		}
		return true;
	}

	private static string M(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace("\r", " ").Replace("\n", " ");
		}
		return "unknown";
	}

	private static string Why(string why)
	{
		return "unknown - " + M(why);
	}

	private static string Mt(float d)
	{
		if (!(d < 0f))
		{
			return ((int)Math.Floor(d + 0.5f)).ToString(CultureInfo.InvariantCulture) + " m";
		}
		return "?";
	}

	private static P4DrPerson FindBy(List<P4DrPerson> l, string key)
	{
		if (l == null)
		{
			return null;
		}
		for (int i = 0; i < l.Count; i++)
		{
			if (l[i].Key == key)
			{
				return l[i];
			}
		}
		return null;
	}

	public static void Hostages(StringBuilder sb, P4DrSnap before, P4DrSnap death, P4DrSnap after, P4DrDeath d)
	{
		sb.Append("## 1. Hostages").Append("\n");
		if (before == null || before.HostagesWhy != null)
		{
			sb.Append("- ").Append(Why((before == null) ? "no snapshot before the death" : ("before the death: " + before.HostagesWhy))).Append("\n");
		}
		else
		{
			List<P4DrPerson> list = new List<P4DrPerson>();
			for (int i = 0; i < before.Hostages.Count; i++)
			{
				list.Add(before.Hostages[i]);
			}
			if (death != null && death.HostagesWhy == null)
			{
				for (int j = 0; j < death.Hostages.Count; j++)
				{
					if (FindBy(list, death.Hostages[j].Key) == null)
					{
						list.Add(death.Hostages[j]);
					}
				}
			}
			if (list.Count == 0)
			{
				sb.Append("- You held no captives in the window (Hostage's own list: tied, cuffed, hogtied, hands-up captives, a pinned man; Outfit camp captives near you).\n");
			}
			int num = 0;
			for (int k = 0; k < list.Count; k++)
			{
				P4DrPerson p4DrPerson = list[k];
				string value;
				if (after == null)
				{
					value = Why(d.Respawn);
				}
				else if (after.HostagesWhy != null)
				{
					value = Why("after respawn: " + after.HostagesWhy);
				}
				else
				{
					P4DrPerson p4DrPerson2 = FindBy(after.Hostages, p4DrPerson.Key);
					if (p4DrPerson2 != null)
					{
						value = "still your captive (" + M(p4DrPerson2.Note) + ", " + Mt(p4DrPerson2.Dist) + " from you)";
					}
					else
					{
						num++;
						string text = AfterFate(after, p4DrPerson.Key);
						value = "LOST - " + text;
					}
				}
				sb.Append("- ").Append(M(p4DrPerson.Name)).Append(" (held: ")
					.Append(M(p4DrPerson.Note))
					.Append("): ")
					.Append(value)
					.Append("\n");
			}
			if (list.Count > 0)
			{
				sb.Append("- Captives lost: ").Append(num.ToString(CultureInfo.InvariantCulture)).Append(" of ")
					.Append(list.Count.ToString(CultureInfo.InvariantCulture))
					.Append(".\n");
			}
		}
		if (d.HostageEvents.Count > 0)
		{
			sb.Append("- Hostage events in the window (from Hostage):\n");
			for (int l = 0; l < d.HostageEvents.Count; l++)
			{
				sb.Append("  - ").Append(M(d.HostageEvents[l])).Append("\n");
			}
		}
		sb.Append("\n");
	}

	public static string AfterFate(P4DrSnap after, string key)
	{
		if (after != null && after.Gone.TryGetValue(key, out var value))
		{
			return value;
		}
		return "no longer on Hostage's captive list; his fate is unknown (freed, escaped, dead or despawned)";
	}

	public static void Crew(StringBuilder sb, P4DrSnap before, P4DrSnap death, P4DrSnap after, P4DrDeath d)
	{
		sb.Append("## 2. Crew").Append("\n");
		if (before == null || before.CrewWhy != null)
		{
			sb.Append("- ").Append(Why((before == null) ? "no snapshot before the death" : ("before the death: " + before.CrewWhy))).Append("\n\n");
			return;
		}
		if (after == null || after.CrewWhy != null)
		{
			sb.Append("- ").Append(Why((after == null) ? d.Respawn : ("after respawn: " + after.CrewWhy))).Append("\n\n");
			return;
		}
		int num = 0;
		for (int i = 0; i < before.Crew.Count; i++)
		{
			P4DrPerson p4DrPerson = before.Crew[i];
			if (p4DrPerson.State == "dead")
			{
				continue;
			}
			P4DrPerson p4DrPerson2 = FindBy(after.Crew, p4DrPerson.Key);
			string text = null;
			if (p4DrPerson2 == null)
			{
				text = "no longer on your YOUR GANG list (left, sent away or removed) - was " + M(p4DrPerson.State);
			}
			else if (p4DrPerson2.State == "dead")
			{
				text = "KILLED (was " + M(p4DrPerson.State) + ")";
			}
			else if (p4DrPerson2.State == "held" || p4DrPerson2.State == "kidnapped" || p4DrPerson2.State == "captured")
			{
				text = "CAPTURED - " + M((p4DrPerson2.Note.Length > 0) ? p4DrPerson2.Note : p4DrPerson2.State);
			}
			else if (p4DrPerson2.State != p4DrPerson.State && ((!(p4DrPerson2.State == "posse") && !(p4DrPerson2.State == "posted")) || (!(p4DrPerson.State == "posse") && !(p4DrPerson.State == "posted"))))
			{
				text = "state changed: " + M(p4DrPerson.State) + " -> " + M(p4DrPerson2.State);
			}
			if (text == null)
			{
				float num2 = -1f;
				if (death != null && death.CrewHandles.TryGetValue(p4DrPerson.Name, out var _))
				{
					num2 = FindBy(death.Crew, p4DrPerson.Key)?.Dist ?? (-1f);
				}
				if (num2 >= 0f && num2 <= 100f && after.CrewHandles.TryGetValue(p4DrPerson.Name, out var _) && p4DrPerson2 != null && p4DrPerson2.Dist > 150f)
				{
					text = "LEFT BEHIND - he was " + Mt(num2) + " from you when you died and is " + Mt(p4DrPerson2.Dist) + " from where you came back";
				}
			}
			if (text != null)
			{
				num++;
				sb.Append("- ").Append(M(p4DrPerson.Name)).Append(": ")
					.Append(text)
					.Append("\n");
			}
		}
		if (num == 0)
		{
			sb.Append("- No crew killed, captured or left behind (").Append(before.Crew.Count.ToString(CultureInfo.InvariantCulture)).Append(" men on YOUR GANG before, compared with after).\n");
		}
		if (before.CrewHandlesWhy != null)
		{
			sb.Append("- Left behind: ").Append(Why("Outfit.v1.CrewHandles: " + before.CrewHandlesWhy)).Append("\n");
		}
		sb.Append("\n");
	}

	public static void Gear(StringBuilder sb, P4DrSnap before, P4DrSnap death, P4DrSnap after, P4DrDeath d)
	{
		sb.Append("## 3. Gear and money").Append("\n");
		string value = ((before == null) ? "unknown - no snapshot" : ((before.Cash >= 0) ? Money(before.Cash) : Why(before.CashWhy)));
		string value2 = ((death == null) ? "unknown - no snapshot" : ((death.Cash >= 0) ? Money(death.Cash) : Why(death.CashWhy)));
		string value3 = ((after == null) ? Why(d.Respawn) : ((after.Cash >= 0) ? Money(after.Cash) : Why(after.CashWhy)));
		sb.Append("- Cash: ").Append(value).Append(" before -> ")
			.Append(value2)
			.Append(" when you died -> ")
			.Append(value3)
			.Append(" after respawn");
		if (before != null && after != null && before.Cash >= 0 && after.Cash >= 0)
		{
			int num = before.Cash - after.Cash;
			sb.Append((num > 0) ? (" = LOST " + Money(num)) : ((num < 0) ? (" = gained " + Money(-num)) : " = no change"));
		}
		sb.Append(".\n");
		if (before != null && after != null && before.Purse != null && after.Purse != null && before.Purse != after.Purse)
		{
			sb.Append("- Outfit purse: $").Append(before.Purse).Append(" -> $")
				.Append(after.Purse)
				.Append(".\n");
		}
		if (death != null)
		{
			sb.Append("- In your hands when you died: ").Append(M(death.Holding)).Append(".\n");
		}
		if (before == null || before.WeaponsWhy != null)
		{
			sb.Append("- Weapons: ").Append(Why((before == null) ? "no snapshot" : before.WeaponsWhy)).Append("\n");
		}
		else if (after == null || after.WeaponsWhy != null)
		{
			sb.Append("- Weapons: ").Append(Why((after == null) ? d.Respawn : after.WeaponsWhy)).Append("\n");
		}
		else
		{
			List<string> list = new List<string>();
			for (int i = 0; i < before.Weapons.Count; i++)
			{
				if (!after.Weapons.Contains(before.Weapons[i]))
				{
					list.Add(before.Weapons[i]);
				}
			}
			if (list.Count == 0)
			{
				sb.Append("- Weapons: none lost (").Append(before.Weapons.Count.ToString(CultureInfo.InvariantCulture)).Append(" the game said you had before, all still there).\n");
			}
			else
			{
				sb.Append("- Weapons LOST: ").Append(string.Join(", ", list.ToArray())).Append(".\n");
			}
		}
		sb.Append("- Other items (satchel, food, tonics, pelts): unknown - Nemesis has no read-only way to list the satchel.\n\n");
	}

	private static void DictDiff(StringBuilder sb, string label, Dictionary<string, string> b, Dictionary<string, string> a, Dictionary<string, string> names, ref int n)
	{
		foreach (KeyValuePair<string, string> item in b)
		{
			if (names == null || !names.TryGetValue(item.Key, out var value))
			{
				value = item.Key;
			}
			if (!a.TryGetValue(item.Key, out var value2))
			{
				n++;
				sb.Append("- ").Append(label).Append(" ")
					.Append(M(value))
					.Append(": ")
					.Append(M(item.Value))
					.Append(" -> ended / gone\n");
			}
			else if (value2 != item.Value)
			{
				n++;
				sb.Append("- ").Append(label).Append(" ")
					.Append(M(value))
					.Append(": ")
					.Append(M(item.Value))
					.Append(" -> ")
					.Append(M(value2))
					.Append("\n");
			}
		}
		foreach (KeyValuePair<string, string> item2 in a)
		{
			if (names == null || !names.TryGetValue(item2.Key, out var value3))
			{
				value3 = item2.Key;
			}
			if (!b.ContainsKey(item2.Key))
			{
				n++;
				sb.Append("- ").Append(label).Append(" ")
					.Append(M(value3))
					.Append(": new -> ")
					.Append(M(item2.Value))
					.Append("\n");
			}
		}
	}

	private static Dictionary<string, string> IntToStr(Dictionary<string, int> d)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, int> item in d)
		{
			dictionary[item.Key] = item.Value.ToString(CultureInfo.InvariantCulture);
		}
		return dictionary;
	}

	public static void Turf(StringBuilder sb, P4DrSnap before, P4DrSnap after, P4DrDeath d)
	{
		sb.Append("## 4. Map and turf").Append("\n");
		if (before == null || after == null)
		{
			sb.Append("- ").Append(Why((before == null) ? "no snapshot before the death" : d.Respawn)).Append("\n\n");
			return;
		}
		int n = 0;
		if (before.DistrictsWhy != null || after.DistrictsWhy != null)
		{
			sb.Append("- Outfit districts: ").Append(Why(before.DistrictsWhy ?? after.DistrictsWhy)).Append("\n");
		}
		else
		{
			DictDiff(sb, "District", before.Districts, after.Districts, null, ref n);
		}
		if (before.WarsWhy != null || after.WarsWhy != null)
		{
			sb.Append("- GangWar2 wars: ").Append(Why(before.WarsWhy ?? after.WarsWhy)).Append("\n");
		}
		else
		{
			DictDiff(sb, "War with", before.Wars, after.Wars, before.GangNames, ref n);
		}
		if (before.NemWhy != null || after.NemWhy != null)
		{
			sb.Append("- Nemesis notoriety / camps: ").Append(Why(before.NemWhy ?? after.NemWhy)).Append("\n");
		}
		else
		{
			DictDiff(sb, "Notoriety with", IntToStr(before.Notoriety), IntToStr(after.Notoriety), before.GangNames, ref n);
			DictDiff(sb, "Camp sites held by", IntToStr(before.Camps), IntToStr(after.Camps), before.GangNames, ref n);
		}
		if (n == 0)
		{
			sb.Append("- No change in districts, wars, gang notoriety or camp sites between before and after.\n");
		}
		sb.Append("\n");
	}

	public static void Rats(StringBuilder sb, P4DrSnap before, P4DrSnap after, P4DrDeath d)
	{
		sb.Append("## 5. Rats").Append("\n");
		if (before == null || before.RatsWhy != null || after == null || after.RatsWhy != null)
		{
			sb.Append("- ").Append(Why((before == null) ? "no snapshot before the death" : (before.RatsWhy ?? ((after == null) ? d.Respawn : after.RatsWhy)))).Append("\n\n");
			return;
		}
		int num = 0;
		for (int i = 0; i < before.Rats.Count; i++)
		{
			P4DrRat p4DrRat = before.Rats[i];
			P4DrRat p4DrRat2 = null;
			for (int j = 0; j < after.Rats.Count; j++)
			{
				if (after.Rats[j].Id == p4DrRat.Id)
				{
					p4DrRat2 = after.Rats[j];
					break;
				}
			}
			string value = M(p4DrRat.Name) + " (" + ((p4DrRat.Side == "crew") ? ("rat in YOUR crew, selling you to " + GN(before, p4DrRat.Handler)) : ("rat inside " + GN(before, p4DrRat.Gang) + ", selling to " + GN(before, p4DrRat.Handler))) + ")";
			if (p4DrRat2 == null)
			{
				num++;
				sb.Append("- ").Append(value).Append(": LOST - gone from Nemesis' rat list\n");
				continue;
			}
			if (!p4DrRat.Intel && p4DrRat2.Intel)
			{
				num++;
				sb.Append("- ").Append(value).Append(": EXPOSED - you now know about him\n");
			}
			if (p4DrRat2.State != p4DrRat.State)
			{
				num++;
				sb.Append("- ").Append(value).Append(": ")
					.Append(M(p4DrRat.State))
					.Append(" -> ")
					.Append(M(p4DrRat2.State))
					.Append((p4DrRat2.State == "gone") ? " (LOST)" : "")
					.Append("\n");
			}
		}
		for (int k = 0; k < after.Rats.Count; k++)
		{
			bool flag = false;
			for (int l = 0; l < before.Rats.Count; l++)
			{
				if (before.Rats[l].Id == after.Rats[k].Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag && after.Rats[k].Intel)
			{
				num++;
				sb.Append("- ").Append(M(after.Rats[k].Name)).Append(": newly known rat (")
					.Append(M(after.Rats[k].Side))
					.Append(")\n");
			}
		}
		if (num == 0)
		{
			sb.Append("- No rat exposed or lost (").Append(before.Rats.Count.ToString(CultureInfo.InvariantCulture)).Append(" on Nemesis' list, unchanged; rats you don't know about are not named here).\n");
		}
		sb.Append("\n");
	}

	private static string GN(P4DrSnap s, string id)
	{
		if (id == "mike")
		{
			return "you";
		}
		if (s != null && id != null && s.GangNames.TryGetValue(id, out var value))
		{
			return value;
		}
		return M(id);
	}

	public static void Witnesses(StringBuilder sb, P4DrDeath d)
	{
		sb.Append("## 6. Witnesses").Append("\n");
		if (d.WitnessWhy != null)
		{
			sb.Append("- Who saw you die: ").Append(Why(d.WitnessWhy)).Append("\n");
		}
		else if (d.Witnesses.Count == 0)
		{
			sb.Append("- Nobody saw you die (no grown-up within 60 m with a clear line of sight, nobody within 15 m).\n");
		}
		else
		{
			sb.Append("- Saw you die (60 m with clear line of sight, or within 15 m):\n");
			foreach (KeyValuePair<string, int> witness in d.Witnesses)
			{
				sb.Append("  - ").Append(M(witness.Key)).Append(": ")
					.Append(witness.Value.ToString(CultureInfo.InvariantCulture))
					.Append("\n");
			}
		}
		if (d.WitnessKids > 0)
		{
			sb.Append("- Children nearby are not counted as a side.\n");
		}
		if (d.NotorietyEvents.Count == 0)
		{
			sb.Append("- No gang notoriety events in the window.\n");
		}
		else
		{
			sb.Append("- What the gangs learned in the window (Nemesis notoriety, 2.44 witness gate):\n");
			for (int i = 0; i < d.NotorietyEvents.Count; i++)
			{
				sb.Append("  - ").Append(M(d.NotorietyEvents[i])).Append("\n");
			}
		}
		sb.Append("\n");
	}

	public static string Render(P4DrDeath d, P4DrSnap before, P4DrSnap death, P4DrSnap after)
	{
		StringBuilder stringBuilder = new StringBuilder();
		DateTime dateTime = Athens(d.Utc);
		stringBuilder.Append(d.Test ? "# Death report - TEST (you did not die)\n\n" : "# Death report\n\n");
		stringBuilder.Append("- Real time: ").Append(dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).Append(" (Athens)\n");
		stringBuilder.Append("- In-game time: ").Append(M(d.Clock)).Append("\n");
		stringBuilder.Append("- Place: ").Append(M(d.Place)).Append(d.HasPos ? (" (" + d.X.ToString("0", CultureInfo.InvariantCulture) + ", " + d.Y.ToString("0", CultureInfo.InvariantCulture) + ", " + d.Z.ToString("0", CultureInfo.InvariantCulture) + ")") : "")
			.Append("\n");
		stringBuilder.Append("- Cause of death: ").Append((d.WoundsCause != null) ? ("Wounds: " + M(d.WoundsCause) + "; game: " + M(d.Cause)) : M(d.Cause)).Append("\n");
		if (d.RecentWounds.Count > 0)
		{
			stringBuilder.Append("- Your last wounds (Wounds): ").Append(M(string.Join("; ", d.RecentWounds.ToArray()))).Append("\n");
		}
		stringBuilder.Append("- Killer: ").Append(M(d.Killer)).Append("\n");
		stringBuilder.Append("- Came back: ").Append(M(d.Respawn)).Append((d.DeadSeconds >= 0) ? (" after " + d.DeadSeconds.ToString(CultureInfo.InvariantCulture) + " s") : "")
			.Append("\n");
		stringBuilder.Append("- Compared: ").Append(M(d.BaselineNote)).Append("\n\n");
		Hostages(stringBuilder, before, death, after, d);
		Crew(stringBuilder, before, death, after, d);
		Gear(stringBuilder, before, death, after, d);
		Turf(stringBuilder, before, after, d);
		Rats(stringBuilder, before, after, d);
		Witnesses(stringBuilder, d);
		stringBuilder.Append("_Written by Nemesis 2.60 (read only; nothing in the game was changed). \"unknown\" = the value could not be read reliably, with the reason._\n");
		return stringBuilder.ToString();
	}

	public static bool SectionsOk(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int num = -1;
		int num2 = text.IndexOf("## 1. Hostages", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		num = num2;
		num2 = text.IndexOf("## 2. Crew", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		num = num2;
		num2 = text.IndexOf("## 3. Gear and money", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		num = num2;
		num2 = text.IndexOf("## 4. Map and turf", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		num = num2;
		num2 = text.IndexOf("## 5. Rats", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		num = num2;
		num2 = text.IndexOf("## 6. Witnesses", StringComparison.Ordinal);
		if (num2 <= num)
		{
			return false;
		}
		return true;
	}

	public static int PickBaseline(List<P4DrSnap> ring, int deathTick, int baselineMs)
	{
		if (ring == null || ring.Count == 0)
		{
			return -1;
		}
		for (int i = 0; i < ring.Count; i++)
		{
			if (deathTick - ring[i].Tick <= baselineMs)
			{
				return i;
			}
		}
		return ring.Count - 1;
	}

	public static void ParseGangPage(string text, P4DrSnap s)
	{
		s.Crew.Clear();
		if (string.IsNullOrEmpty(text))
		{
			s.CrewWhy = "Outfit's YOUR GANG feed (OutfitMod.v1.GangPage) is empty or not built yet";
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 11 && array2[0] == "H")
			{
				s.Purse = array2[10];
			}
			if (array2.Length >= 17 && !(array2[0] != "M"))
			{
				P4DrPerson p4DrPerson = new P4DrPerson();
				p4DrPerson.Key = array2[1];
				p4DrPerson.Name = array2[2];
				p4DrPerson.State = array2[3];
				p4DrPerson.Note = array2[15];
				s.Crew.Add(p4DrPerson);
			}
		}
		s.CrewWhy = null;
	}

	public static void ParseCrewHandles(string text, P4DrSnap s)
	{
		s.CrewHandles.Clear();
		if (text == null)
		{
			s.CrewHandlesWhy = "Outfit.v1.CrewHandles not published";
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 4 && array2[0] == "CH" && array2[1] == "1" && int.TryParse(array2[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				s.CrewHandles[array2[2]] = result;
			}
		}
		s.CrewHandlesWhy = null;
	}

	public static void ParseDistricts(string text, P4DrSnap s)
	{
		s.Districts.Clear();
		if (string.IsNullOrEmpty(text))
		{
			s.DistrictsWhy = "Outfit's district rows (OutfitMod.v1.DistrictRows) are empty or not built yet";
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 5 && array2[0] == "X")
			{
				s.Districts[array2[1]] = "protection " + array2[2] + ", respect " + array2[3] + " (" + array2[4] + ")";
			}
		}
		s.DistrictsWhy = null;
	}

	public static void ParseWars(string text, string source, P4DrSnap s)
	{
		s.Wars.Clear();
		switch (source)
		{
		case "none":
		case "old-bus":
		case "bus-error":
			s.WarsWhy = "GangWar2 war state not readable (" + source + ")";
			return;
		}
		string[] array = (text ?? "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 6 && array2[0] == "WS")
			{
				s.Wars[array2[3]] = array2[4] + ", intensity " + array2[5];
			}
		}
		s.WarsWhy = null;
	}

	public static string Sample(DateTime utc)
	{
		P4DrSnap p4DrSnap = new P4DrSnap();
		P4DrSnap p4DrSnap2 = new P4DrSnap();
		P4DrSnap p4DrSnap3 = new P4DrSnap();
		P4DrSnap[] array = new P4DrSnap[3] { p4DrSnap, p4DrSnap2, p4DrSnap3 };
		for (int i = 0; i < 3; i++)
		{
			P4DrSnap p4DrSnap4 = array[i];
			p4DrSnap4.CashWhy = null;
			p4DrSnap4.WeaponsWhy = null;
			p4DrSnap4.HostagesWhy = null;
			p4DrSnap4.NemWhy = null;
			p4DrSnap4.RatsWhy = null;
			p4DrSnap4.Weapons.Add("RevolverCattleman");
			if (i < 2)
			{
				p4DrSnap4.Weapons.Add("RepeaterCarbine");
			}
			p4DrSnap4.Holding = "RevolverCattleman";
			ParseGangPage("H|Outlaws|120|Gang|200|3|2|4|6|0|" + ((i < 2) ? "85" : "85") + "|good (12)|robbed a coach|100\nM|m1|Rube Strickland|" + ((i < 2) ? "posse" : "dead") + "|calm|60|steady (55)|70|2|3|10|50|Laramie|none known|camp||ok|kit|.\nM|m2|Rudolph Hill|" + ((i < 2) ? "posse" : "held") + "|calm|60|steady (55)|70|2|3|10|50|Valentine|none known|camp|" + ((i < 2) ? "" : "held by the Laramie Gang") + "|ok|kit|.\nM|m3|Barton Swain|posse|calm|60|steady (55)|70|2|3|10|50|Valentine|none known|camp||ok|kit|.\n", p4DrSnap4);
			ParseCrewHandles((i < 2) ? "CH|1|Barton Swain|1001\nCH|1|Rube Strickland|1002\nCH|1|Rudolph Hill|1003" : "CH|1|Barton Swain|1001", p4DrSnap4);
			for (int j = 0; j < p4DrSnap4.Crew.Count; j++)
			{
				if (p4DrSnap4.Crew[j].Key == "m3")
				{
					p4DrSnap4.Crew[j].Dist = ((i < 2) ? 12f : 640f);
				}
			}
			ParseDistricts("X|valentine|none|" + ((i < 2) ? "16" : "11") + "|wary|0", p4DrSnap4);
			ParseWars((i < 2) ? "WS|1|vdl|laramie|war|2|14|1.75|14" : "WS|1|vdl|laramie|war|3|14|1.75|14", "bus", p4DrSnap4);
			p4DrSnap4.GangNames["laramie"] = "Laramie Gang";
			p4DrSnap4.Notoriety["laramie"] = ((i < 2) ? 22 : 25);
			p4DrSnap4.Camps["laramie"] = 2;
			P4DrRat p4DrRat = new P4DrRat();
			p4DrRat.Id = "crew:m1";
			p4DrRat.Name = "Rube Strickland";
			p4DrRat.Side = "crew";
			p4DrRat.Gang = "you";
			p4DrRat.Handler = "laramie";
			p4DrRat.State = ((i < 2) ? "active" : "gone");
			p4DrRat.Intel = true;
			p4DrSnap4.Rats.Add(p4DrRat);
		}
		p4DrSnap.Cash = 12345;
		p4DrSnap2.Cash = 12345;
		p4DrSnap3.Cash = 11110;
		P4DrPerson p4DrPerson = new P4DrPerson();
		p4DrPerson.Key = "2001";
		p4DrPerson.Name = "Otis Carlisle";
		p4DrPerson.Note = "your captive (Tied)";
		p4DrPerson.Handle = 2001;
		p4DrSnap.Hostages.Add(p4DrPerson);
		p4DrSnap3.Gone["2001"] = "alive and loose, 310 m away - freed or escaped";
		return Render(new P4DrDeath
		{
			Test = true,
			Utc = utc,
			Clock = GameClock(1899, 7, 14, 4, 39),
			Place = "Valentine",
			HasPos = true,
			X = -280f,
			Y = 790f,
			Z = 118f,
			Killer = "Newton Hargis (Laramie Gang), 22 m away",
			Cause = "RepeaterCarbine",
			WoundsCause = "Heart",
			RecentWounds = { "GunshotThrough@Torso" },
			Witnesses = 
			{
				["Laramie Gang"] = 3,
				["no gang (townsfolk, lawmen or strangers)"] = 1
			},
			NotorietyEvents = { "01:12:40 Laramie Gang +3 'killed one of their men' - seen by 2" },
			HostageEvents = { "01:12:41 escaped: Otis Carlisle" },
			Respawn = "Valentine, 180 m from where you died",
			DeadSeconds = 14,
			BaselineNote = "snapshot 58 s before the death vs 8 s after you came back"
		}, p4DrSnap, p4DrSnap2, p4DrSnap3);
	}
}
