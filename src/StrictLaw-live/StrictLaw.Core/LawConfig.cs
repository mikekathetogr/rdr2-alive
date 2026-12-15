using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace StrictLaw.Core;

internal sealed class LawConfig
{
	public bool Enabled = true;

	public bool Notify = true;

	public bool TestKeys = true;

	public bool LogVerbose;

	public int NotifySeconds = 8;

	public int OverlayRefreshMs = 500;

	public string OverlayKey = "Ctrl+F12";

	public string CrimeKey = "Alt+F12";

	public string BribeKey = "Shift+F12";

	public string LawmenKey = "Shift+Alt+F12";

	public string CaptureKey = "Ctrl+Alt+F12";

	public string DeathKey = "Ctrl+Alt+Shift+F12";

	public string NextDayKey = "Shift+Alt+Home";

	public string SquadKey = "Ctrl+Shift+Home";

	public string SuccessionKey = "Ctrl+Alt+Home";

	public string Town = "Valentine";

	public string CharacterName = "Mike";

	public readonly List<string> Towns = new List<string> { "Valentine", "Rhodes", "Strawberry", "Blackwater", "Saint Denis", "Annesburg", "Armadillo", "Tumbleweed" };

	public readonly List<string> LargeTowns = new List<string> { "Saint Denis", "Blackwater" };

	public int DeputiesMin = 2;

	public int DeputiesMax = 4;

	public int LargeTownExtra = 2;

	public int BraveryMin = 30;

	public int BraveryMax = 55;

	public int SquadFear = 12;

	public int NotorietyPerCharge = 2;

	public int NotorietyMax = 30;

	public int BountyCourageDiv = 10;

	public int BountyCourageMax = 20;

	public int CourageMin = 5;

	public int CourageMax = 95;

	public int PosseBounty = 150;

	public int PosseHeat = 70;

	public int PosseExtraMin = 4;

	public int PosseExtraMax = 8;

	public int PosseResolve = 30;

	public int MurderCharge = 3;

	public int MurderBounty = 50;

	public int MurderHeat = 15;

	public int RobberyCharge = 1;

	public int RobberyBounty = 15;

	public int RobberyHeat = 8;

	public int KidnapCharge = 2;

	public int KidnapBounty = 35;

	public int KidnapHeat = 12;

	public int ArsonCharge = 2;

	public int ArsonBounty = 40;

	public int ArsonHeat = 12;

	public int LawKillCharge = 5;

	public int LawKillBounty = 100;

	public int LawKillHeat = 25;

	public int UnwitnessedHeat = 3;

	public int WatchedHeat = 30;

	public int WarrantCharges = 4;

	public int ManhuntCharges = 8;

	public int CapitalCharges = 12;

	public int CapitalLawKills = 2;

	public int HeatDecayPerDay = 2;

	public int HeatFloorPerCharge = 5;

	public int BribedHeatDecayPerDay = 10;

	public int JailDaysPerCharge = 1;

	public int JailDaysMin = 2;

	public int JailDaysMax = 30;

	public int BribeBase = 50;

	public int BribePerDay = 5;

	public int BribeBountyPct = 50;

	public int BribeDefaultDays = 7;

	public int BribeMaxDays = 30;

	public bool LawKillVoidsBribe = true;

	public string PermadeathMode = "hanging";

	public bool LoseGunsOnDeath = true;

	public int DeathCashLossPct = 80;

	public int DeathRespectTown = 20;

	public int DeathRespectElsewhere = 8;

	public int DeathCrewLoyaltyHit = 10;

	public int WeakCrewBelow = 40;

	public int WeakCrewLeaveChance = 35;

	public int RivalWindowDays = 3;

	public int KillerBraveryGain = 15;

	public int RollsKept = 40;

	public int TraceKept = 150;

	public int DeathCostsKept = 10;

	public readonly List<string> Problems = new List<string>();

	public static LawConfig Defaults()
	{
		return new LawConfig();
	}

	public static LawConfig Load(string path)
	{
		LawConfig lawConfig = new LawConfig();
		if (path == null || !File.Exists(path))
		{
			lawConfig.Problems.Add("ini not found, defaults used: " + path);
			return lawConfig;
		}
		string text = "";
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			int num = text2.IndexOf(';');
			if (num >= 0)
			{
				text2 = text2.Substring(0, num).Trim();
			}
			if (text2.Length == 0)
			{
				continue;
			}
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				text = text2.Substring(1, text2.Length - 2).Trim().ToLowerInvariant();
				continue;
			}
			int num2 = text2.IndexOf('=');
			if (num2 > 0)
			{
				string text3 = text2.Substring(0, num2).Trim();
				string v = text2.Substring(num2 + 1).Trim();
				try
				{
					lawConfig.Apply(text, text3.ToLowerInvariant(), text3, v);
				}
				catch (Exception ex)
				{
					lawConfig.Problems.Add(text + "." + text3 + ": " + ex.Message);
				}
			}
		}
		lawConfig.Fix();
		return lawConfig;
	}

	public void Fix()
	{
		if (DeputiesMax < DeputiesMin)
		{
			DeputiesMax = DeputiesMin;
		}
		if (BraveryMax < BraveryMin)
		{
			BraveryMax = BraveryMin;
		}
		if (PosseExtraMax < PosseExtraMin)
		{
			PosseExtraMax = PosseExtraMin;
		}
		if (ManhuntCharges < WarrantCharges)
		{
			ManhuntCharges = WarrantCharges;
		}
		if (CapitalCharges < ManhuntCharges)
		{
			CapitalCharges = ManhuntCharges;
		}
		if (JailDaysMax < JailDaysMin)
		{
			JailDaysMax = JailDaysMin;
		}
		if (CourageMax < CourageMin)
		{
			CourageMax = CourageMin;
		}
		if (BribeDefaultDays > BribeMaxDays)
		{
			BribeDefaultDays = BribeMaxDays;
		}
		if (!Towns.Exists((string t) => string.Equals(t, Town, StringComparison.OrdinalIgnoreCase)))
		{
			Towns.Insert(0, Town);
		}
	}

	private static List<string> List(string v)
	{
		List<string> list = new List<string>();
		string[] array = v.Split(',');
		foreach (string text in array)
		{
			string t = text.Trim();
			if (t.Length > 0 && !list.Exists((string x) => string.Equals(x, t, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(t);
			}
		}
		return list;
	}

	private void Apply(string sec, string key, string k, string v)
	{
		switch (sec)
		{
		case "general":
			switch (key)
			{
			case "enabled":
				Enabled = B(v);
				break;
			case "notify":
				Notify = B(v);
				break;
			case "notifyseconds":
				NotifySeconds = I(v, 1, 30);
				break;
			case "town":
				Town = (string.IsNullOrWhiteSpace(v) ? "Valentine" : v.Trim());
				break;
			case "charactername":
				CharacterName = (string.IsNullOrWhiteSpace(v) ? "Mike" : v.Trim());
				break;
			case "towns":
			{
				List<string> list = List(v);
				if (list.Count > 0)
				{
					Towns.Clear();
					Towns.AddRange(list);
				}
				break;
			}
			case "largetowns":
				LargeTowns.Clear();
				LargeTowns.AddRange(List(v));
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "keys":
			switch (key)
			{
			case "overlaykey":
				OverlayKey = v;
				break;
			case "crimekey":
				CrimeKey = v;
				break;
			case "bribekey":
				BribeKey = v;
				break;
			case "lawmenkey":
				LawmenKey = v;
				break;
			case "capturekey":
				CaptureKey = v;
				break;
			case "deathkey":
				DeathKey = v;
				break;
			case "nextdaykey":
				NextDayKey = v;
				break;
			case "squadkey":
				SquadKey = v;
				break;
			case "successionkey":
				SuccessionKey = v;
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "lawmen":
			switch (key)
			{
			case "deputiesmin":
				DeputiesMin = I(v, 0, 12);
				break;
			case "deputiesmax":
				DeputiesMax = I(v, 0, 12);
				break;
			case "largetownextra":
				LargeTownExtra = I(v, 0, 8);
				break;
			case "braverymin":
				BraveryMin = I(v, 0, 100);
				break;
			case "braverymax":
				BraveryMax = I(v, 0, 100);
				break;
			case "squadfear":
				SquadFear = I(v, 0, 50);
				break;
			case "notorietypercharge":
				NotorietyPerCharge = I(v, 0, 20);
				break;
			case "notorietymax":
				NotorietyMax = I(v, 0, 100);
				break;
			case "bountycouragediv":
				BountyCourageDiv = I(v, 1, 1000);
				break;
			case "bountycouragemax":
				BountyCourageMax = I(v, 0, 100);
				break;
			case "couragemin":
				CourageMin = I(v, 0, 100);
				break;
			case "couragemax":
				CourageMax = I(v, 0, 100);
				break;
			case "possebounty":
				PosseBounty = I(v, 1, 100000);
				break;
			case "posseheat":
				PosseHeat = I(v, 1, 100);
				break;
			case "posseextramin":
				PosseExtraMin = I(v, 0, 20);
				break;
			case "posseextramax":
				PosseExtraMax = I(v, 0, 20);
				break;
			case "posseresolve":
				PosseResolve = I(v, 0, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "crimes":
			switch (key)
			{
			case "murdercharge":
				MurderCharge = I(v, 0, 50);
				break;
			case "murderbounty":
				MurderBounty = I(v, 0, 10000);
				break;
			case "murderheat":
				MurderHeat = I(v, 0, 100);
				break;
			case "robberycharge":
				RobberyCharge = I(v, 0, 50);
				break;
			case "robberybounty":
				RobberyBounty = I(v, 0, 10000);
				break;
			case "robberyheat":
				RobberyHeat = I(v, 0, 100);
				break;
			case "kidnapcharge":
				KidnapCharge = I(v, 0, 50);
				break;
			case "kidnapbounty":
				KidnapBounty = I(v, 0, 10000);
				break;
			case "kidnapheat":
				KidnapHeat = I(v, 0, 100);
				break;
			case "arsoncharge":
				ArsonCharge = I(v, 0, 50);
				break;
			case "arsonbounty":
				ArsonBounty = I(v, 0, 10000);
				break;
			case "arsonheat":
				ArsonHeat = I(v, 0, 100);
				break;
			case "lawkillcharge":
				LawKillCharge = I(v, 0, 50);
				break;
			case "lawkillbounty":
				LawKillBounty = I(v, 0, 10000);
				break;
			case "lawkillheat":
				LawKillHeat = I(v, 0, 100);
				break;
			case "unwitnessedheat":
				UnwitnessedHeat = I(v, 0, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "ladder":
			switch (key)
			{
			case "watchedheat":
				WatchedHeat = I(v, 1, 100);
				break;
			case "warrantcharges":
				WarrantCharges = I(v, 1, 500);
				break;
			case "manhuntcharges":
				ManhuntCharges = I(v, 1, 500);
				break;
			case "capitalcharges":
				CapitalCharges = I(v, 1, 500);
				break;
			case "capitallawkills":
				CapitalLawKills = I(v, 1, 50);
				break;
			case "heatdecayperday":
				HeatDecayPerDay = I(v, 0, 50);
				break;
			case "heatfloorpercharge":
				HeatFloorPerCharge = I(v, 0, 50);
				break;
			case "bribedheatdecayperday":
				BribedHeatDecayPerDay = I(v, 0, 100);
				break;
			case "jaildayspercharge":
				JailDaysPerCharge = I(v, 0, 30);
				break;
			case "jaildaysmin":
				JailDaysMin = I(v, 1, 120);
				break;
			case "jaildaysmax":
				JailDaysMax = I(v, 1, 120);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "bribes":
			switch (key)
			{
			case "bribebase":
				BribeBase = I(v, 0, 100000);
				break;
			case "bribeperday":
				BribePerDay = I(v, 0, 10000);
				break;
			case "bribebountypct":
				BribeBountyPct = I(v, 0, 500);
				break;
			case "bribedefaultdays":
				BribeDefaultDays = I(v, 1, 60);
				break;
			case "bribemaxdays":
				BribeMaxDays = I(v, 1, 60);
				break;
			case "lawkillvoidsbribe":
				LawKillVoidsBribe = B(v);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "death":
			switch (key)
			{
			case "permadeathmode":
			{
				string text = (v ?? "").Trim().ToLowerInvariant();
				switch (text)
				{
				case "hanging":
				case "always":
				case "off":
					PermadeathMode = text;
					break;
				default:
					PermadeathMode = "hanging";
					Problems.Add("[death] PermadeathMode '" + v + "' unknown, using hanging");
					break;
				}
				break;
			}
			case "losegunsondeath":
				LoseGunsOnDeath = B(v);
				break;
			case "deathcashlosspct":
				DeathCashLossPct = I(v, 0, 100);
				break;
			case "deathrespecttown":
				DeathRespectTown = I(v, 0, 100);
				break;
			case "deathrespectelsewhere":
				DeathRespectElsewhere = I(v, 0, 100);
				break;
			case "deathcrewloyaltyhit":
				DeathCrewLoyaltyHit = I(v, 0, 100);
				break;
			case "weakcrewbelow":
				WeakCrewBelow = I(v, 0, 100);
				break;
			case "weakcrewleavechance":
				WeakCrewLeaveChance = I(v, 0, 100);
				break;
			case "rivalwindowdays":
				RivalWindowDays = I(v, 0, 30);
				break;
			case "killerbraverygain":
				KillerBraveryGain = I(v, 0, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "debug":
			switch (key)
			{
			case "testkeys":
				TestKeys = B(v);
				break;
			case "logverbose":
				LogVerbose = B(v);
				break;
			case "overlayrefreshms":
				OverlayRefreshMs = I(v, 100, 5000);
				break;
			case "rollskept":
				RollsKept = I(v, 5, 200);
				break;
			case "tracekept":
				TraceKept = I(v, 20, 1000);
				break;
			case "deathcostskept":
				DeathCostsKept = I(v, 1, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		default:
			Unknown(sec, k);
			break;
		}
	}

	private void Unknown(string sec, string k)
	{
		Problems.Add("unknown key [" + sec + "] " + k);
	}

	internal static bool B(string v)
	{
		v = (v ?? "").Trim().ToLowerInvariant();
		switch (v)
		{
		default:
			return v == "on";
		case "true":
		case "1":
		case "yes":
			return true;
		}
	}

	internal static int I(string v, int lo, int hi)
	{
		if (!int.TryParse((v ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			result = lo;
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
}
