using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

public static class Triage
{
	public static string BleedClass(Wound w, float rate)
	{
		if (rate <= 0.0001f)
		{
			return "none";
		}
		if ((w.Type == WoundType.FemoralArtery || w.Type == WoundType.BrachialArtery || w.Type == WoundType.NeckArtery || w.Type == WoundType.Aorta) && !w.Bandaged)
		{
			return "arterial";
		}
		if (rate >= 1.5f)
		{
			return "arterial";
		}
		if (rate >= 0.5f)
		{
			return "heavy";
		}
		return "light";
	}

	private static string Location(Wound w)
	{
		switch (w.Type)
		{
		case WoundType.Heart:
		case WoundType.Aorta:
		case WoundType.Lung:
			return "chest";
		case WoundType.Liver:
		case WoundType.Stomach:
		case WoundType.Gut:
		case WoundType.Spleen:
		case WoundType.VenaCava:
		case WoundType.Bladder:
			return "belly";
		case WoundType.Kidney:
		case WoundType.Spine:
			return "back";
		case WoundType.NeckArtery:
			return "neck";
		case WoundType.Head:
			return "head";
		default:
			return Names.Part(w.Part);
		}
	}

	private static bool IsTime(float s)
	{
		if (!float.IsNaN(s) && !float.IsInfinity(s))
		{
			return s < 10000000f;
		}
		return false;
	}

	private static string Secs(float s)
	{
		int num = Math.Max(1, (int)Math.Ceiling(s));
		if (num < 120)
		{
			return num + "s";
		}
		return num / 60 + "m " + (num % 60).ToString("00") + "s";
	}

	public static string DeadOutlook(Patient p, Rules r, out TriageColor color)
	{
		if (p.Revivable(r))
		{
			color = TriageColor.Red;
			string text = p.CprBlocker(r);
			return p.DeadHeadline(r) + ((text == null) ? " - revive now" : (" - " + text.TrimEnd('.') + ", then revive"));
		}
		color = TriageColor.Black;
		p.Unsurvivable(r);
		return "DEAD - cause: " + p.PostMortemCause(r);
	}

	private static bool TimerRunning(Wound w, Rules r)
	{
		if (r.R(w.Type).DeathSeconds <= 0f)
		{
			return false;
		}
		if (w.Type != WoundType.Lung || !w.Sealed)
		{
			if (w.Type == WoundType.Heart && r.HeartTreatable)
			{
				return !w.Stabilized;
			}
			return true;
		}
		return false;
	}

	private static string Severity(Wound w, Rules r, float rate)
	{
		WoundRule woundRule = r.R(w.Type);
		if (w.Type == WoundType.Head || (w.Type == WoundType.Heart && !r.HeartTreatable))
		{
			return "fatal";
		}
		if (TimerRunning(w, r))
		{
			return "critical";
		}
		string text = BleedClass(w, rate);
		if (text == "arterial" || text == "heavy")
		{
			return "critical";
		}
		if (woundRule.DeathGameHours > 0f && (!r.GutStabilizeCures || !w.Stabilized))
		{
			return "serious (slow killer)";
		}
		if (w.Infected && !w.Disinfected)
		{
			return "serious (infected)";
		}
		if (w.Type == WoundType.Fracture || w.Type == WoundType.Spine || Patient.IsInternal(w.Type))
		{
			return "serious";
		}
		return "minor";
	}

	private static string CaliberWord(string c)
	{
		return c switch
		{
			"SmallPistol" => "small-calibre hole", 
			"HeavyRevolver" => "heavy pistol round", 
			"Repeater" => "repeater round", 
			"Rifle" => "rifle round, through and through", 
			"Sniper" => "high-power rifle round", 
			"Shotgun" => "buckshot", 
			"Arrow" => "arrow wound", 
			"Knife" => "stab wound", 
			_ => c, 
		};
	}

	private static string Status(Wound w)
	{
		List<string> list = new List<string>();
		if (w.Caliber.Length > 0 && w.Caliber != "Unknown")
		{
			list.Add(CaliberWord(w.Caliber));
		}
		if (w.Type == WoundType.Lung && !w.Sealed)
		{
			list.Add("needs a chest seal");
		}
		if (w.Lodged)
		{
			list.Add("arrow still in (dress it to pull it out)");
		}
		if (w.Tourniquet)
		{
			list.Add(w.LimbLost ? "tourniquet, limb dead" : "tourniquet");
		}
		if (w.Bandaged)
		{
			list.Add("bandaged");
		}
		if (w.Sealed)
		{
			list.Add("sealed");
		}
		if (w.Splinted)
		{
			list.Add("splinted");
		}
		if (w.Stabilized)
		{
			list.Add("stable");
		}
		if (w.Disinfected)
		{
			list.Add("clean");
		}
		return string.Join(", ", list);
	}

	public static TriageCard Examine(Patient p, Rules r, bool downed, bool knockedOut, int nowMs)
	{
		TriageCard triageCard = new TriageCard
		{
			Blood = p.Blood,
			AtMs = nowMs
		};
		List<string> list = new List<string>();
		foreach (Wound wound2 in p.Wounds)
		{
			if (!string.IsNullOrEmpty(wound2.TrackText))
			{
				list.Add(wound2.TrackText);
			}
		}
		triageCard.Track = WoundLabel.CardTrack(p.LastTrack, list);
		bool flag = p.State == PatientState.Dead;
		float num = 0f;
		IEnumerable<Wound> enumerable = p.Wounds.OrderByDescending((Wound x) => x.Bleed(r));
		Wound wound = null;
		string text = null;
		if (flag && CardOrder0961.Enabled)
		{
			try
			{
				wound = p.TopBleeder();
			}
			catch
			{
			}
			try
			{
				text = p.Cause + " | " + p.PostMortemCause(r);
			}
			catch
			{
				text = p.Cause ?? "";
			}
			string fc = text;
			Wound ft = wound;
			enumerable = (from x in p.Wounds
				orderby CardOrder0961.DeadKey(CardOrder0961.IsCause(fc, x.Type, x.Part, x == ft), Severity(x, r, x.Bleed(r) * p.BleedMult)), x.Bleed(r) descending
				select x).ToList();
		}
		foreach (Wound item in enumerable)
		{
			float num2 = (flag ? 0f : (item.Bleed(r) * p.BleedMult));
			num += num2;
			triageCard.Wounds.Add(new TriageWound
			{
				W = item,
				Location = Location(item),
				Severity = ((text != null && CardOrder0961.IsCause(text, item.Type, item.Part, item == wound)) ? "fatal" : Severity(item, r, item.Bleed(r) * p.BleedMult)),
				Bleeding = ((flag && item.Bleed(r) > 0.0001f) ? "(stopped)" : BleedClass(item, num2)),
				Status = Status(item)
			});
		}
		if (p.IsPlayer && r.PlayerMaxBleedPerSec > 0f && num > r.PlayerMaxBleedPerSec)
		{
			num = r.PlayerMaxBleedPerSec;
		}
		if (!p.IsPlayer && r.NpcMaxBleedPerSec > 0f && num > r.NpcMaxBleedPerSec)
		{
			num = r.NpcMaxBleedPerSec;
		}
		triageCard.BloodText = (int)Math.Round(p.Blood) + "%" + ((p.Blood < r.ShockBlood) ? " (shock)" : ((p.Blood < 60f) ? " (low)" : ""));
		triageCard.RecordLost = p.RecordLost;
		if (p.RecordLost)
		{
			triageCard.BloodText = "unknown";
		}
		triageCard.BleedTotal = (flag ? "none" : ((num <= 0.0001f) ? "none" : (num.ToString("0.00") + "/s")));
		if (flag)
		{
			triageCard.Pulse = "none";
			triageCard.Breathing = "none";
			triageCard.Outlook = DeadOutlook(p, r, out var color);
			triageCard.Color = color;
			triageCard.Consciousness = ((color == TriageColor.Black) ? "dead (post-mortem: wounds below)" : "no pulse - critical");
			return triageCard;
		}
		bool flag2 = p.Blood < r.ShockBlood;
		triageCard.Pulse = ((flag2 || num >= 1.5f || p.Blood < 50f) ? "weak" : "strong");
		triageCard.Breathing = ((p.Breathless == 2) ? "labored (unsealed chest)" : ((p.Breathless == 1) ? "labored" : (flag2 ? "fast, shallow" : "normal")));
		triageCard.Consciousness = (knockedOut ? "unconscious" : (flag2 ? "confused (shock)" : (downed ? "down, responsive" : "awake")));
		float num3 = float.MaxValue;
		string cause = null;
		foreach (Wound wound3 in p.Wounds)
		{
			if (TimerRunning(wound3, r))
			{
				float num4 = r.R(wound3.Type).DeathSeconds - wound3.TimerSec;
				if (num4 < num3)
				{
					num3 = num4;
					cause = Names.Wound(wound3.Type);
				}
			}
		}
		if (num > 0.0001f)
		{
			float num5 = p.Blood / num;
			if (num5 < num3)
			{
				num3 = num5;
				cause = "blood loss";
			}
		}
		bool num6 = p.Wounds.Any((Wound w) => w.Type == WoundType.Head || (w.Type == WoundType.Heart && !r.HeartTreatable));
		bool flag3 = p.Wounds.Any((Wound w) => r.R(w.Type).DeathGameHours > 0f && (!r.GutStabilizeCures || !w.Stabilized));
		bool flag4 = num > 0.0001f;
		bool flag5 = p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && !w.Splinted);
		bool flag6 = triageCard.Wounds.Any((TriageWound x) => x.Bleeding == "heavy" || x.Bleeding == "arterial");
		bool flag7 = p.Wounds.Any((Wound w) => Patient.IsInternal(w.Type) && !w.Stabilized);
		if (num6)
		{
			triageCard.Color = TriageColor.Black;
			triageCard.Outlook = "Beyond help.";
		}
		else if (flag6 || flag2 || p.Breathless == 2 || num3 < 300f)
		{
			triageCard.Color = TriageColor.Red;
			triageCard.Outlook = BleedOutClock.Outlook(fatal: false, red: true, num3, cause, flag3);
		}
		else if (flag4 || flag5 || flag3 || p.Infected || flag7)
		{
			triageCard.Color = TriageColor.Yellow;
			triageCard.Outlook = BleedOutClock.Outlook(fatal: false, red: false, num3, cause, flag3);
		}
		else
		{
			triageCard.Color = TriageColor.Green;
			triageCard.Outlook = (p.Wounds.Any((Wound w) => w.Type == WoundType.Bruise && Names.IsLeg(w.Part)) ? "stable, leg injury" : (p.Stabilized ? "stable" : "will live"));
		}
		return triageCard;
	}
}
