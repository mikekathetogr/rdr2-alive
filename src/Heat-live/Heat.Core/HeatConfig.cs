using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Heat.Core;

internal sealed class HeatConfig
{
	public bool Enabled = true;

	public bool Notify = true;

	public bool TestKeys = true;

	public bool LogVerbose;

	public int NotifySeconds = 8;

	public int OverlayRefreshMs = 500;

	public string OverlayKey = "Shift+F9";

	public string TurningPointKey = "Ctrl+Shift+F9";

	public string SleeperKey = "Shift+Alt+F9";

	public string CaptureKey = "Ctrl+Alt+Shift+F9";

	public string NextDayKey = "Alt+F9";

	public string SquadKey = "Shift+Alt+PageUp";

	public string LookoutKey = "Shift+Alt+PageDown";

	public string SleepKey = "Shift+Alt+End";

	public string Town = "Valentine";

	public readonly List<string> Gangs = new List<string> { "laramie", "odriscoll" };

	public int GrudgeDecayPerDay = 2;

	public int TensionDecayPerDay = 5;

	public int HighTension = 70;

	public int AlertDays = 7;

	public int SquadGrudgeThreshold = 60;

	public int SquadMin = 3;

	public int SquadMax = 8;

	public int WarnLeadDaysMin = 1;

	public int WarnLeadDaysMax = 2;

	public bool SquadWakeGrace = true;

	public int SquadGraceGameHours = 2;

	public int SquadGraceRealMs = 300000;

	public int SquadGraceSkipMin = 20;

	public int SleepersMin = 2;

	public int SleepersMax = 4;

	public int StrikeBase = 10;

	public int StrikeMin = 3;

	public int StrikeMax = 90;

	public int SquadPenalty1 = 10;

	public int SquadPenalty2 = 25;

	public int SquadPenalty3 = 40;

	public int InterceptPerMan = 20;

	public int InterceptMax = 70;

	public int RevengeBoss = 100;

	public int RevengeLieutenant = 70;

	public int RevengeMember = 25;

	public int RevengeDaysMin = 7;

	public int RevengeDaysMax = 21;

	public int NewsChancePerDay = 35;

	public int NewsDeadlineMin = 2;

	public int NewsDeadlineMax = 4;

	public bool NewsPlaces = true;

	public bool LeadsMaxDistEnabled = true;

	public int LeadsMaxDistM = 1500;

	public int RollsKept = 40;

	public int TraceKept = 150;

	public int NewsKept = 60;

	public readonly List<string> Problems = new List<string>();

	public static HeatConfig Defaults()
	{
		return new HeatConfig();
	}

	public static HeatConfig Load(string path)
	{
		HeatConfig heatConfig = new HeatConfig();
		if (path == null || !File.Exists(path))
		{
			heatConfig.Problems.Add("ini not found, defaults used: " + path);
			return heatConfig;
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
					heatConfig.Apply(text, text3.ToLowerInvariant(), text3, v);
				}
				catch (Exception ex)
				{
					heatConfig.Problems.Add(text + "." + text3 + ": " + ex.Message);
				}
			}
		}
		if (heatConfig.SquadMax < heatConfig.SquadMin)
		{
			heatConfig.SquadMax = heatConfig.SquadMin;
		}
		if (heatConfig.SleepersMax < heatConfig.SleepersMin)
		{
			heatConfig.SleepersMax = heatConfig.SleepersMin;
		}
		if (heatConfig.WarnLeadDaysMax < heatConfig.WarnLeadDaysMin)
		{
			heatConfig.WarnLeadDaysMax = heatConfig.WarnLeadDaysMin;
		}
		if (heatConfig.RevengeDaysMax < heatConfig.RevengeDaysMin)
		{
			heatConfig.RevengeDaysMax = heatConfig.RevengeDaysMin;
		}
		if (heatConfig.NewsDeadlineMax < heatConfig.NewsDeadlineMin)
		{
			heatConfig.NewsDeadlineMax = heatConfig.NewsDeadlineMin;
		}
		if (heatConfig.StrikeMax < heatConfig.StrikeMin)
		{
			heatConfig.StrikeMax = heatConfig.StrikeMin;
		}
		if (heatConfig.SquadGraceGameHours < 0)
		{
			heatConfig.SquadGraceGameHours = 0;
		}
		if (heatConfig.SquadGraceRealMs < 0)
		{
			heatConfig.SquadGraceRealMs = 0;
		}
		if (heatConfig.SquadGraceSkipMin < 1)
		{
			heatConfig.SquadGraceSkipMin = 1;
		}
		return heatConfig;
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
			switch (key)
			{
			case "overlaykey":
				OverlayKey = v;
				break;
			case "turningpointkey":
				TurningPointKey = v;
				break;
			case "sleeperkey":
				SleeperKey = v;
				break;
			case "capturekey":
				CaptureKey = v;
				break;
			case "squadkey":
				SquadKey = v;
				break;
			case "nextdaykey":
				NextDayKey = v;
				break;
			case "sleepkey":
				SleepKey = v;
				break;
			case "lookoutkey":
				LookoutKey = v;
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "heat":
			switch (key)
			{
			case "town":
				Town = (string.IsNullOrWhiteSpace(v) ? "Valentine" : v.Trim());
				break;
			case "gangs":
			{
				List<string> list = new List<string>();
				string[] array = v.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim().ToLowerInvariant();
					if (text.Length > 0 && !list.Contains(text))
					{
						list.Add(text);
					}
				}
				if (list.Count > 0)
				{
					Gangs.Clear();
					Gangs.AddRange(list);
				}
				break;
			}
			case "grudgedecayperday":
				GrudgeDecayPerDay = I(v, 0, 50);
				break;
			case "tensiondecayperday":
				TensionDecayPerDay = I(v, 0, 50);
				break;
			case "hightension":
				HighTension = I(v, 1, 100);
				break;
			case "alertdays":
				AlertDays = I(v, 1, 60);
				break;
			case "squadgrudgethreshold":
				SquadGrudgeThreshold = I(v, 1, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "hitsquads":
			switch (key)
			{
			case "squadmin":
				SquadMin = I(v, 1, 12);
				break;
			case "squadmax":
				SquadMax = I(v, 1, 12);
				break;
			case "warnleaddaysmin":
				WarnLeadDaysMin = I(v, 1, 10);
				break;
			case "warnleaddaysmax":
				WarnLeadDaysMax = I(v, 1, 10);
				break;
			case "squadwakegrace":
				SquadWakeGrace = B(v);
				break;
			case "squadgracegamehours":
				SquadGraceGameHours = I(v, 0, 24);
				break;
			case "squadgracerealms":
				SquadGraceRealMs = I(v, 0, 3600000);
				break;
			case "squadgraceskipmin":
				SquadGraceSkipMin = I(v, 1, 1440);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "sleepers":
			switch (key)
			{
			case "sleepersmin":
				SleepersMin = I(v, 0, 8);
				break;
			case "sleepersmax":
				SleepersMax = I(v, 0, 8);
				break;
			case "strikebase":
				StrikeBase = I(v, 0, 100);
				break;
			case "strikemin":
				StrikeMin = I(v, 0, 100);
				break;
			case "strikemax":
				StrikeMax = I(v, 0, 100);
				break;
			case "squadpenalty1":
				SquadPenalty1 = I(v, 0, 100);
				break;
			case "squadpenalty2":
				SquadPenalty2 = I(v, 0, 100);
				break;
			case "squadpenalty3":
				SquadPenalty3 = I(v, 0, 100);
				break;
			case "interceptperman":
				InterceptPerMan = I(v, 0, 100);
				break;
			case "interceptmax":
				InterceptMax = I(v, 0, 100);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "revenge":
			switch (key)
			{
			case "revengeboss":
				RevengeBoss = I(v, 0, 100);
				break;
			case "revengelieutenant":
				RevengeLieutenant = I(v, 0, 100);
				break;
			case "revengemember":
				RevengeMember = I(v, 0, 100);
				break;
			case "revengedaysmin":
				RevengeDaysMin = I(v, 1, 60);
				break;
			case "revengedaysmax":
				RevengeDaysMax = I(v, 1, 60);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "news":
			switch (key)
			{
			case "newschanceperday":
				NewsChancePerDay = I(v, 0, 100);
				break;
			case "newsdeadlinemin":
				NewsDeadlineMin = I(v, 1, 14);
				break;
			case "newsdeadlinemax":
				NewsDeadlineMax = I(v, 1, 14);
				break;
			case "newsplaces":
				NewsPlaces = B(v);
				break;
			default:
				Unknown(sec, k);
				break;
			}
			break;
		case "leads":
			if (key == "maxdistenabled")
			{
				LeadsMaxDistEnabled = B(v);
			}
			else if (key == "maxleaddistm")
			{
				LeadsMaxDistM = I(v, 100, 1500);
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
			case "rollskept":
				RollsKept = I(v, 5, 200);
				break;
			case "tracekept":
				TraceKept = I(v, 20, 1000);
				break;
			case "newskept":
				NewsKept = I(v, 10, 500);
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
