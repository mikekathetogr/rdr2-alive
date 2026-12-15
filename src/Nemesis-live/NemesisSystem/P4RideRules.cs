using System;
using System.Globalization;
using System.Text;

namespace NemesisSystem;

internal static class P4RideRules
{
	public const int Need = 45;

	public const int RollRange = 15;

	public const float LikeWeight = 0.25f;

	public const float FearWeight = 0.25f;

	public const float GrudgeWeight = 0.33f;

	public const int PerRenownTier = 5;

	public const int RespectDiv = 10;

	public const int StandingDiv = 5;

	public const int RivalGangMalus = 8;

	public const int CaptiveMalus = 10;

	public const int StrangerMalus = 10;

	public const int BraveMod = 5;

	public const int HeldUpMalus = 10;

	public const int HeldUpMalusMax = 20;

	public const int HeldUpLikeHit = 15;

	public static int TemperBase(string t)
	{
		return (t ?? "").Trim().ToLowerInvariant() switch
		{
			"coward" => 65, 
			"drifter" => 58, 
			"greedy" => 50, 
			"loyal" => 48, 
			"cold" => 35, 
			"proud" => 25, 
			"hothead" => 20, 
			_ => 40, 
		};
	}

	public static P4RideVerdict Compute(P4RideInput i)
	{
		P4RideVerdict p4RideVerdict = new P4RideVerdict();
		p4RideVerdict.Need = 45;
		int num = 0;
		if (i.RenownKnown && i.RenownTier > 0)
		{
			int num2 = i.RenownTier * 5;
			num += num2;
			p4RideVerdict.BaseParts.Add("your name (tier " + i.RenownTier + ") " + P4RideVerdict.Signed(num2));
		}
		else if (!i.RenownKnown)
		{
			p4RideVerdict.BaseParts.Add("your name: Outfit not read 0");
		}
		if (i.RespectKnown)
		{
			int num3 = (int)Math.Round((double)i.Respect / 10.0, MidpointRounding.AwayFromZero);
			num += num3;
			p4RideVerdict.BaseParts.Add((i.Town ?? "this town") + ((i.Respect < 0) ? " looks down on you (" : " respect (") + i.Respect + ") " + P4RideVerdict.Signed(num3));
		}
		else
		{
			p4RideVerdict.BaseParts.Add("town respect: not read yet 0");
		}
		if (i.HasGang)
		{
			if (i.RivalGang)
			{
				num -= 8;
				p4RideVerdict.BaseParts.Add("rides with the " + (i.GangName ?? i.GangId ?? "?") + " -" + 8);
			}
			if (i.StandingKnown)
			{
				int num4 = (int)Math.Round(i.Standing / 5.0, MidpointRounding.AwayFromZero);
				num += num4;
				p4RideVerdict.BaseParts.Add("your standing with them (" + Math.Round(i.Standing).ToString(CultureInfo.InvariantCulture) + ") " + P4RideVerdict.Signed(num4));
			}
			else
			{
				p4RideVerdict.BaseParts.Add("gang standing: Outfit doesn't share it yet 0");
			}
		}
		if (i.Captive)
		{
			num -= 10;
			p4RideVerdict.BaseParts.Add("you hold him captive -" + 10);
		}
		int num5 = TemperBase(i.Temper);
		p4RideVerdict.ViewParts.Add("his nerve (" + (string.IsNullOrEmpty(i.Temper) ? "unknown" : i.Temper.ToLowerInvariant()) + ") " + num5);
		int num6 = (int)Math.Round((float)i.Like * 0.25f, MidpointRounding.AwayFromZero);
		if (num6 != 0)
		{
			num5 += num6;
			p4RideVerdict.ViewParts.Add("likes you (" + i.Like + ") " + P4RideVerdict.Signed(num6));
		}
		else
		{
			p4RideVerdict.ViewParts.Add("likes you (" + i.Like + ") 0");
		}
		int num7 = (int)Math.Round((float)Math.Max(0, i.Fear) * 0.25f, MidpointRounding.AwayFromZero);
		if (num7 != 0)
		{
			num5 += num7;
			p4RideVerdict.ViewParts.Add("fears you (" + i.Fear + ") +" + num7);
		}
		if (i.Grudge > 0)
		{
			int num8 = (int)Math.Round((float)i.Grudge * 0.33f, MidpointRounding.AwayFromZero);
			num5 -= num8;
			p4RideVerdict.ViewParts.Add("grudge (" + i.Grudge + ") -" + num8);
		}
		if (i.HeldUps > 0)
		{
			int num9 = Math.Min(20, i.HeldUps * 10);
			num5 -= num9;
			p4RideVerdict.ViewParts.Add("you held him up" + ((i.HeldUps > 1) ? (" x" + i.HeldUps) : "") + " -" + num9);
		}
		if (i.Brave)
		{
			num5 += 5;
			p4RideVerdict.ViewParts.Add("brave +" + 5);
		}
		if (!i.Known)
		{
			num5 -= 10;
			p4RideVerdict.ViewParts.Add("a stranger to you -" + 10);
		}
		p4RideVerdict.Base = num;
		p4RideVerdict.View = num5;
		p4RideVerdict.Roll = Math.Max(-15, Math.Min(15, i.Roll));
		p4RideVerdict.Score = num + num5 + p4RideVerdict.Roll;
		p4RideVerdict.Joins = p4RideVerdict.Score >= p4RideVerdict.Need;
		int num10 = 0;
		for (int j = -15; j <= 15; j++)
		{
			if (num + num5 + j >= 45)
			{
				num10++;
			}
		}
		p4RideVerdict.Chance = (int)Math.Round(100.0 * (double)num10 / 31.0);
		return p4RideVerdict;
	}

	public static int RollFor(string personId, int dayKey)
	{
		return (int)(P4Text.Fnv((personId ?? "?") + "|" + dayKey.ToString(CultureInfo.InvariantCulture) + "|ride") % 31 - 15);
	}

	public static bool RespectFromRows(string rows, string key, out int respect)
	{
		respect = 0;
		if (string.IsNullOrEmpty(rows) || string.IsNullOrEmpty(key))
		{
			return false;
		}
		string[] array = rows.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 4 && array2[0] == "X" && string.Equals(array2[1], key, StringComparison.OrdinalIgnoreCase))
			{
				return int.TryParse(array2[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out respect);
			}
		}
		return false;
	}

	public static string JoinContext(string nemId, string acqId, string name, string temper, string faction, string town, P4RideVerdict v)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Kv(stringBuilder, "nem", nemId);
		Kv(stringBuilder, "acq", acqId);
		Kv(stringBuilder, "name", name);
		Kv(stringBuilder, "temper", temper);
		Kv(stringBuilder, "faction", faction);
		Kv(stringBuilder, "town", town);
		Kv(stringBuilder, "score", v.Score.ToString(CultureInfo.InvariantCulture));
		Kv(stringBuilder, "need", v.Need.ToString(CultureInfo.InvariantCulture));
		Kv(stringBuilder, "why", v.Full());
		Kv(stringBuilder, "path", "nemesis-talk");
		return stringBuilder.ToString();
	}

	private static void Kv(StringBuilder sb, string k, string val)
	{
		if (!string.IsNullOrEmpty(val))
		{
			if (sb.Length > 0)
			{
				sb.Append(';');
			}
			sb.Append(k).Append('=').Append(val.Replace(';', ',').Replace('=', ':').Replace('\n', ' ')
				.Replace('\r', ' '));
		}
	}

	public static string JoinKind(string reply)
	{
		if (string.IsNullOrEmpty(reply))
		{
			return "none";
		}
		int num = reply.IndexOf('|');
		string text = ((num < 0) ? reply : reply.Substring(0, num)).Trim().ToLowerInvariant();
		switch (text)
		{
		case "ok":
		case "camp":
		case "no":
			return text;
		default:
			return "no";
		}
	}

	public static string JoinMessage(string reply)
	{
		if (string.IsNullOrEmpty(reply))
		{
			return "";
		}
		int num = reply.IndexOf('|');
		if (num >= 0)
		{
			return reply.Substring(num + 1);
		}
		return reply;
	}
}
