using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Favors.Core;

internal sealed class FavorsConfig
{
	public bool Enabled = true;

	public bool Notify = true;

	public bool TestKeys = true;

	public bool LogVerbose;

	public bool LiveFavors = true;

	public int NotifySeconds = 8;

	public int OverlayRefreshMs = 500;

	public int CooldownDays = 1;

	public int ChronicleKept = 80;

	public string OverlayKey = "Ctrl+F7";

	public string ForceOfferKey = "Ctrl+Alt+F7";

	public string Town = "Valentine";

	public readonly MissionsConfig Missions = new MissionsConfig();

	public bool CrewEnabled = true;

	public bool UseNemesisRoster = true;

	public bool UseTwoModes = true;

	public bool BindMarkName = true;

	public bool DropIfRosterDead = true;

	public bool SpawnBoundPed;

	public bool PublishSceneKind = true;

	// 0.1.14 (Mike 12 Dec 21:04: "why is the quest marker just popping up when i havent asked for it"): an offered favor puts no
	// marker on the map; the giver still waits in town and you hear him out to take it. The marker appears once you accept.
	// 0.1.18 (Mike 14 Dec 02:37 "id like if i could see whos asking ... for favours on the map... i cant find them otherwise"): the giver is marked while the offer is open. Ini MarkOnlyWhenAccepted=true restores the old way.
	public bool MarkOnlyWhenAccepted = false;

	public bool ShowReward = true;

	// 0.1.15 (Mike 21:04: "why do the ctrl f7 favours get a menu of their own"): the favor panel is served to Outfit's F2 > Leads;
	// Ctrl+F7 just points there while Outfit shows it.
	public bool PanelInF2 = true;

	// 0.1.16 (Mike 22:21 "worst ui"): F2 gets a short favour card (Target / Where / Pay / Spot him).
	public bool PanelCard = true;

	public bool RotateFavors = true;

	public float MaxTargetM = 1500f;

	public bool AlertOnSideDamage = true;

	public bool DeleteLeftovers = true;

	public bool SpawnRetryCap = true;

	public float LeftoverFarM = 120f;

	public bool NewFavorsEnabled = true;

	public bool TakeAlive = true;

	public int NoRepeatWithin = 3;

	public readonly Dictionary<string, bool> NewFavorSwitch = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	public readonly List<string> Problems = new List<string>();

	public bool NewFavorOn(string id)
	{
		bool value = default(bool);
		return string.IsNullOrEmpty(id) || !NewFavorSwitch.TryGetValue(id, out value) || value;
	}

	public static FavorsConfig Defaults()
	{
		return new FavorsConfig();
	}

	public static FavorsConfig Load(string path)
	{
		FavorsConfig favorsConfig = new FavorsConfig();
		if (path == null || !File.Exists(path))
		{
			favorsConfig.Problems.Add("ini not found, defaults used: " + path);
			return favorsConfig;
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
				string key = text3.ToLowerInvariant();
				try
				{
					favorsConfig.Apply(text, key, text3, v);
				}
				catch (Exception ex)
				{
					favorsConfig.Problems.Add(text + "." + text3 + ": " + ex.Message);
				}
			}
		}
		return favorsConfig;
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
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "keys":
			if (key == "overlaykey")
			{
				OverlayKey = v;
			}
			else if (key == "forceofferkey")
			{
				ForceOfferKey = v;
			}
			else
			{
				Unknown(sec, k);
			}
			break;
		case "favors":
			switch (key)
			{
			case "town":
				Town = (string.IsNullOrWhiteSpace(v) ? "Valentine" : v.Trim());
				break;
			case "cooldowndays":
				CooldownDays = I(v, 0, 30);
				break;
			case "chroniclekept":
				ChronicleKept = I(v, 10, 400);
				break;
			case "livefavors":
				LiveFavors = B(v);
				break;
			case "favorsusenemesisroster":
				UseNemesisRoster = B(v);
				break;
			case "favorstwomodes":
				UseTwoModes = B(v);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "missions":
		{
			MissionsConfig missions = Missions;
			switch (key)
			{
			case "enabled":
				missions.Enabled = B(v);
				break;
			case "decoys":
				missions.Decoys = I(v, 1, 5);
				break;
			case "guards":
				missions.Guards = I(v, 0, 4);
				break;
			case "hours":
				missions.Hours = I(v, 1, 72);
				break;
			case "paydebt":
				missions.PayDebt = I(v, 0, 500);
				break;
			case "paywitness":
				missions.PayWitness = I(v, 0, 500);
				break;
			case "paydeserter":
				missions.PayDeserter = I(v, 0, 500);
				break;
			case "quietbonus":
				missions.QuietBonus = I(v, 0, 500);
				break;
			case "wrongkillcost":
				missions.WrongKillCost = I(v, 0, 500);
				break;
			case "sharequiet":
				missions.ShareQuiet = I(v, 0, 10);
				break;
			case "shareloud":
				missions.ShareLoud = I(v, 0, 10);
				break;
			case "sharefail":
				missions.ShareFail = I(v, -10, 0);
				break;
			case "standingscalepct":
				missions.StandingScale = (double)I(v, 0, 100) / 100.0;
				break;
			case "spawnm":
				missions.SpawnM = I(v, 80, 400);
				break;
			case "abandonm":
				missions.AbandonM = I(v, 150, 1500);
				break;
			case "escapem":
				missions.EscapeM = I(v, 80, 600);
				break;
			case "stepawayeverysec":
				missions.StepAwayEverySec = I(v, 30, 600);
				break;
			case "stepawaysec":
				missions.StepAwaySec = I(v, 10, 180);
				break;
			case "targetsdailylife":
				missions.TargetsDailyLife = B(v);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		}
		case "markname":
			switch (key)
			{
			case "bindmarkname":
				BindMarkName = B(v);
				break;
			case "dropifrosterdead":
				DropIfRosterDead = B(v);
				break;
			case "spawnboundped":
				SpawnBoundPed = B(v);
				break;
			case "publishscenekind":
				PublishSceneKind = B(v);
				break;
			case "markonlywhenaccepted":
				MarkOnlyWhenAccepted = B(v);
				break;
			case "showreward":
				ShowReward = B(v);
				break;
			case "panelinf2":
				PanelInF2 = B(v);
				break;
			case "panelcard":
				PanelCard = B(v);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "rotation":
			switch (key)
			{
			case "enabled":
				RotateFavors = B(v);
				break;
			case "norepeatwithin":
				NoRepeatWithin = I(v, 1, 10);
				break;
			case "maxtargetm":
			{
				if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					MaxTargetM = Math.Max(200f, Math.Min(1500f, result2));
				}
				break;
			}
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "newfavors":
		{
			if (key == "enabled")
			{
				NewFavorsEnabled = B(v);
				break;
			}
			if (key == "takealive")
			{
				TakeAlive = B(v);
				break;
			}
			string text = null;
			foreach (FavorDef item in Catalog.All)
			{
				if (item.IsNew && (string.Equals(Catalog.IniKey(item.Id), k, StringComparison.OrdinalIgnoreCase) || string.Equals(item.Id, k, StringComparison.OrdinalIgnoreCase)))
				{
					text = item.Id;
					break;
				}
			}
			if (text != null)
			{
				NewFavorSwitch[text] = B(v);
			}
			else
			{
				Unknown(sec, k);
			}
			break;
		}
		case "alert":
			if (key == "sidedamage")
			{
				AlertOnSideDamage = B(v);
			}
			else
			{
				Unknown(sec, k);
			}
			break;
		case "cleanup":
			if (key == "deleteleftovers")
			{
				DeleteLeftovers = B(v);
			}
			else if (key == "spawnretrycap")
			{
				SpawnRetryCap = B(v);
			}
			else if (key == "leftoverfarm")
			{
				if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					LeftoverFarM = Math.Max(40f, Math.Min(400f, result));
				}
			}
			else
			{
				Unknown(sec, k);
			}
			break;
		case "perf":
			switch (key)
			{
			case "rosteronchange":
				PerfRules.RosterOnChange = B(v);
				break;
			case "stalllog":
				PerfRules.StallLog = B(v);
				break;
			case "stallms":
				PerfRules.StallMs = PerfRules.Clamp(I(v, 10, 5000), 10, 5000);
				break;
			case "stallgapms":
				PerfRules.StallGapMs = PerfRules.Clamp(I(v, 50, 60000), 50, 60000);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "crew":
			if (key == "enabled")
			{
				CrewEnabled = B(v);
			}
			else
			{
				Unknown(sec, k);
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
			default:
				Unknown(sec, k);
				break;
			}
			break;
		default:
			Unknown(sec, k);
			break;
		case "testbenchhook":
			break;
		}
	}

	private void Unknown(string sec, string k)
	{
		Problems.Add("unknown key [" + sec + "] " + k);
	}

	private static bool B(string v)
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

	private static int I(string v, int lo, int hi)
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
