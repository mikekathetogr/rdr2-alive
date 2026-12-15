using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4Leads
{
	private static P4LeadCfg _cfg = new P4LeadCfg();

	private static bool _said;

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly Dictionary<string, float[]> _recv = new Dictionary<string, float[]>();

	private static bool _recvLoaded;

	private static string[] _supLabels;

	private static int _supAt = -1000000;

	internal static int Hidden;

	internal static int Refused;

	internal static int Scrubbed;

	internal static int LettersHeld;

	internal static string LastLine = "none yet";

	internal static float LastPickX;

	internal static float LastPickY;

	internal static string LastPickWhat;

	internal static bool LastPickSet;

	private static string Dir()
	{
		return Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE");
	}

	[SpecialName]
	internal static P4LeadCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt >= 20000)
		{
			_cfgAt = tickCount;
			try
			{
				if (_path == null)
				{
					_path = Path.Combine(Dir(), "nemesis_phase4.ini");
				}
				if (File.Exists(_path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_cfg = P4LeadRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[LEADCAP] settings read: " + (_cfg.Enabled ? "on" : "OFF") + ", cap " + _cfg.MaxM.ToString("0", CultureInfo.InvariantCulture) + " m");
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4LeadCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("leadcap ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[LEADCAP] leads within " + _cfg.MaxM.ToString("0", CultureInfo.InvariantCulture) + " m of you " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	[SpecialName]
	internal static bool get_On()
	{
		return get_Cfg().Enabled;
	}

	internal static bool Me(out float x, out float y)
	{
		x = 0f;
		y = 0f;
		try
		{
			Ped character = Game.Player.Character;
			if (character == null || !character.Exists())
			{
				return false;
			}
			Vector3 position = character.Position;
			if (Math.Abs(position.X) < 1f && Math.Abs(position.Y) < 1f)
			{
				return false;
			}
			x = position.X;
			y = position.Y;
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static bool Allowed(float x, float y)
	{
		P4LeadCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return true;
		}
		if (!Me(out var x2, out var y2))
		{
			return false;
		}
		return !P4LeadRules.TooFar(enabled: true, cfg.MaxM, x2, y2, x, y);
	}

	internal static void Picked(string what, float x, float y)
	{
		LastPickWhat = what;
		LastPickX = x;
		LastPickY = y;
		LastPickSet = true;
	}

	private static void LoadRecv()
	{
		if (_recvLoaded)
		{
			return;
		}
		_recvLoaded = true;
		try
		{
			string path = Path.Combine(Dir(), "nemesis_leads.txt");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2.Length >= 3 && array2[0].Length > 0 && float.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array2[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					_recv[array2[0]] = new float[2] { result, result2 };
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap load", ex);
		}
	}

	private static void SaveRecv()
	{
		try
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, float[]> item in _recv)
			{
				list.Add(item.Key + "|" + item.Value[0].ToString("0.0", CultureInfo.InvariantCulture) + "|" + item.Value[1].ToString("0.0", CultureInfo.InvariantCulture));
			}
			Directory.CreateDirectory(Dir());
			File.WriteAllLines(Path.Combine(Dir(), "nemesis_leads.txt"), list.ToArray());
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap save", ex);
		}
	}

	internal static float[] RecvOf(string id)
	{
		LoadRecv();
		if (id == null || !_recv.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	internal static List<Plan> HideFar(NemesisMod m)
	{
		P4LeadCfg cfg = get_Cfg();
		List<Plan> list = null;
		if (!cfg.Enabled || m == null)
		{
			return null;
		}
		List<Plan> plans = m.Plans;
		if (plans == null)
		{
			return null;
		}
		LoadRecv();
		float x;
		float y;
		bool flag = Me(out x, out y);
		bool flag2 = false;
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		for (int i = 0; i < plans.Count; i++)
		{
			Plan plan = plans[i];
			if (plan == null || plan.Id == null)
			{
				continue;
			}
			dictionary[plan.Id] = true;
			if (!plan.Known || plan.Done || plan.Visited)
			{
				continue;
			}
			if (!_recv.TryGetValue(plan.Id, out var value))
			{
				if (!flag)
				{
					if (list == null)
					{
						list = new List<Plan>();
					}
					list.Add(plan);
					plan.Known = false;
					continue;
				}
				value = new float[2] { x, y };
				_recv[plan.Id] = value;
				flag2 = true;
				float num = P4LeadRules.Dist(x, y, plan.X, plan.Y);
				LastLine = "plan '" + plan.Title + "' learned " + num.ToString("0", CultureInfo.InvariantCulture) + " m away - " + ((num > cfg.MaxM) ? "NO marker" : "marker");
				P4Log.Line("[LEADCAP] " + LastLine);
			}
			if (P4LeadRules.TooFar(enabled: true, cfg.MaxM, value[0], value[1], plan.X, plan.Y))
			{
				if (list == null)
				{
					list = new List<Plan>();
				}
				list.Add(plan);
				plan.Known = false;
				Hidden++;
			}
		}
		List<string> list2 = null;
		foreach (KeyValuePair<string, float[]> item in _recv)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				if (list2 == null)
				{
					list2 = new List<string>();
				}
				list2.Add(item.Key);
			}
		}
		if (list2 != null)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				_recv.Remove(list2[j]);
			}
			flag2 = true;
		}
		if (flag2)
		{
			SaveRecv();
		}
		return list;
	}

	internal static void PutBack(List<Plan> hid)
	{
		if (hid != null)
		{
			for (int i = 0; i < hid.Count; i++)
			{
				hid[i].Known = true;
			}
		}
	}

	internal static bool SkipReveal(NemesisMod m, NemesisRecord boss, bool found)
	{
		P4LeadCfg cfg = get_Cfg();
		if (!cfg.Enabled || found || boss == null || boss.CampKnown || boss.CampId == null)
		{
			return false;
		}
		CampSite campSite = Camps.ById(boss.CampId);
		if (campSite == null)
		{
			return false;
		}
		float x;
		float y;
		bool flag = Me(out x, out y);
		float num = (flag ? P4LeadRules.Dist(x, y, campSite.X, campSite.Y) : float.MaxValue);
		if (num <= cfg.MaxM)
		{
			return false;
		}
		string text = null;
		try
		{
			text = m.GetZoneName(NemesisMod.SitePos(campSite));
		}
		catch
		{
		}
		_supLabels = new string[3] { campSite.Label, campSite.Name, text };
		_supAt = Environment.TickCount;
		Refused++;
		LastLine = "told camp of " + boss.Name + " (" + campSite.Label + ") " + (flag ? (num.ToString("0", CultureInfo.InvariantCulture) + " m") : "?") + " away - not revealed, words say far off";
		P4Log.Line("[LEADCAP] " + LastLine);
		return true;
	}

	internal static string Scrub(string text)
	{
		if (_supLabels == null || string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (Environment.TickCount - _supAt > 8000)
		{
			_supLabels = null;
			return text;
		}
		string text2 = P4LeadRules.Scrub(text, _supLabels);
		if (text2 != text)
		{
			Scrubbed++;
			P4Log.Line("[LEADCAP] words changed: '" + text + "' -> '" + text2 + "'");
		}
		return text2;
	}

	internal static string Status()
	{
		P4LeadCfg cfg = get_Cfg();
		return "[Leads] MaxDistEnabled=" + (cfg.Enabled ? "true" : "false") + " MaxLeadDistM=" + cfg.MaxM.ToString("0", CultureInfo.InvariantCulture) + " | plan markers withheld " + Hidden + ", told camps not revealed " + Refused + ", lines changed " + Scrubbed + ", letters held (nothing in range) " + LettersHeld + " | last: " + LastLine;
	}

	internal static string Test(NemesisMod m, string c, string arg)
	{
		float x;
		float y;
		bool flag = Me(out x, out y);
		if (c == "leadcap letter" || arg == "letter")
		{
			NemesisRecord nemesisRecord = null;
			for (int i = 0; i < m.Roster.Count; i++)
			{
				NemesisRecord nemesisRecord2 = m.Roster[i];
				if (nemesisRecord2 != null && nemesisRecord2.Gang != null && nemesisRecord2.IsAlive && !nemesisRecord2.PresumedDead)
				{
					nemesisRecord = nemesisRecord2;
					break;
				}
			}
			if (nemesisRecord == null)
			{
				return "INFO leadcap letter: no living gang man in the roster";
			}
			LastPickSet = false;
			Plan markPlan;
			string text = P4Rats.BuildLetter(m, P4Rats.get_Cfg(), nemesisRecord, nemesisRecord.Name, nemesisRecord.Gang, null, "camp", 2, out markPlan);
			if (text == null)
			{
				P4Log.Line("[LEADCAP-TEST] letter for " + nemesisRecord.Name + ": none (nothing he knows lies within the cap)");
				return "PASS leadcap letter: no letter - nothing " + nemesisRecord.Name + "'s gang has lies within " + get_Cfg().MaxM.ToString("0") + " m of you (" + Status() + ")";
			}
			string text2 = "names no place";
			if (markPlan != null && flag)
			{
				text2 = "plan '" + markPlan.Title + "' " + P4LeadRules.Dist(x, y, markPlan.X, markPlan.Y).ToString("0") + " m from you";
			}
			else if (LastPickSet && flag)
			{
				text2 = LastPickWhat + " " + P4LeadRules.Dist(x, y, LastPickX, LastPickY).ToString("0") + " m from you";
			}
			bool flag2 = !get_Cfg().Enabled || ((markPlan == null || P4LeadRules.Dist(x, y, markPlan.X, markPlan.Y) <= get_Cfg().MaxM) && (!LastPickSet || P4LeadRules.Dist(x, y, LastPickX, LastPickY) <= get_Cfg().MaxM));
			P4Log.Line("[LEADCAP-TEST] letter for " + nemesisRecord.Name + ": " + text + " | " + text2);
			return (flag2 ? "PASS" : "FAIL") + " leadcap letter (not sent): " + text + " | " + text2;
		}
		List<Plan> plans = m.Plans;
		int num = 0;
		string text3 = "";
		int num2 = 0;
		while (plans != null && num2 < plans.Count)
		{
			Plan plan = plans[num2];
			if (plan != null && plan.Known && !plan.Done && !plan.Visited)
			{
				float[] array = RecvOf(plan.Id);
				num++;
				string text4 = ((array == null) ? "not seen yet" : (P4LeadRules.Dist(array[0], array[1], plan.X, plan.Y).ToString("0") + " m from where you learned it"));
				bool flag3 = array != null && P4LeadRules.TooFar(get_Cfg().Enabled, get_Cfg().MaxM, array[0], array[1], plan.X, plan.Y);
				text3 = text3 + " | " + plan.Title + ": " + text4 + (flag ? (", " + P4LeadRules.Dist(x, y, plan.X, plan.Y).ToString("0") + " m from you now") : "") + (flag3 ? " - NO marker" : " - marker");
			}
			num2++;
		}
		string text5 = "PASS leadcap: " + Status() + " | " + num + " known plan(s)" + text3;
		P4Log.Line("[LEADCAP-TEST] " + text5);
		return text5;
	}
}
