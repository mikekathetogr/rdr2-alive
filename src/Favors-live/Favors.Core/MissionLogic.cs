using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Favors.Core;

internal static class MissionLogic
{
	public static string Arrive(MissionPlan p)
	{
		if (p == null || p.Stage != MissionStage.Travel)
		{
			return null;
		}
		p.Stage = MissionStage.Search;
		return "arrived at " + p.SiteName + ": find " + p.Mark;
	}

	public static string Inspect(MissionPlan p, bool isMark)
	{
		if (p == null || (p.Stage != MissionStage.Search && p.Stage != MissionStage.Travel))
		{
			return null;
		}
		if (!isMark)
		{
			return "not him";
		}
		if (p.Identified)
		{
			return null;
		}
		p.Identified = true;
		return "identified " + p.Mark;
	}

	public static string Alert(MissionPlan p, string why)
	{
		if (p == null || p.Alerted || (p.Stage != MissionStage.Search && p.Stage != MissionStage.Travel))
		{
			return null;
		}
		p.Alerted = true;
		p.AlertWhy = why ?? "";
		if (p.Stage == MissionStage.Travel)
		{
			p.Stage = MissionStage.Search;
		}
		return "alerted: " + p.AlertWhy;
	}

	public static string DecoyKilled(MissionPlan p, bool byYou)
	{
		if (p == null || (p.Stage != MissionStage.Search && p.Stage != MissionStage.Travel) || !byYou)
		{
			return null;
		}
		p.WrongKills++;
		string text = Alert(p, "you killed the wrong man");
		return "wrong man (" + p.WrongKills + ")" + ((text != null) ? (", " + text) : "");
	}

	public static string MarkKilled(MissionPlan p, bool byYou, bool seen, bool loudShot)
	{
		if (p == null || (p.Stage != MissionStage.Search && p.Stage != MissionStage.Travel))
		{
			return null;
		}
		p.MarkDead = true;
		p.ByYou = byYou;
		p.Quiet = byYou && !p.Alerted && !seen && !loudShot;
		p.Stage = MissionStage.Done;
		p.Outcome = (p.Quiet ? "quiet" : (byYou ? "loud" : "someone else"));
		return "mark dead (" + p.Outcome + ")";
	}

	public static string MarkTaken(MissionPlan p)
	{
		if (p == null || (p.Stage != MissionStage.Search && p.Stage != MissionStage.Travel) || MissionGen.AliveBranch(p.DefId) == null)
		{
			return null;
		}
		p.TakenAlive = true;
		p.ByYou = true;
		p.MarkDead = false;
		p.Quiet = !p.Alerted;
		p.Stage = MissionStage.Done;
		p.Outcome = "taken alive" + (p.Quiet ? " (quiet)" : "");
		return "mark taken alive (" + (p.Quiet ? "quiet" : "loud") + ")";
	}

	public static string Fail(MissionPlan p, string why)
	{
		if (p == null || p.Stage == MissionStage.Done || p.Stage == MissionStage.Failed || p.Stage == MissionStage.None)
		{
			return null;
		}
		p.Stage = MissionStage.Failed;
		p.Outcome = why ?? "failed";
		return "failed: " + p.Outcome;
	}

	public static string Distances(MissionPlan p, float youToSite, float markToYou, float markToSite, bool markSpawned, MissionsConfig c)
	{
		if (p == null || c == null)
		{
			return null;
		}
		if (p.Stage == MissionStage.Search && youToSite > c.AbandonM && !p.Alerted)
		{
			return Fail(p, "you rode off and " + p.Mark + " moved on");
		}
		if (p.Stage == MissionStage.Search && p.Alerted && markSpawned && markToYou > c.EscapeM && markToSite > c.EscapeM)
		{
			return Fail(p, p.Mark + " got away");
		}
		if (p.Stage == MissionStage.Search && p.Alerted && youToSite > c.AbandonM)
		{
			return Fail(p, "you left and " + p.Mark + " got away");
		}
		return null;
	}

	public static string Clock(MissionPlan p, long gameMin)
	{
		if (p == null || gameMin <= 0 || p.ExpiresMin <= 0)
		{
			return null;
		}
		if ((p.Stage == MissionStage.Travel || p.Stage == MissionStage.Search) && gameMin > p.ExpiresMin)
		{
			return Fail(p, "you took too long and " + p.Mark + " moved on");
		}
		return null;
	}

	public static MissionReward Reward(MissionPlan p, MissionsConfig c)
	{
		MissionReward missionReward = new MissionReward();
		if (p == null)
		{
			return missionReward;
		}
		c = c ?? new MissionsConfig();
		if (p.Stage != MissionStage.Done)
		{
			missionReward.Share = c.ShareFail;
			missionReward.Line = "no pay";
			return missionReward;
		}
		int num = p.PayCents;
		if (!p.ByYou)
		{
			num /= 2;
		}
		if (p.Quiet)
		{
			num += p.QuietBonusCents;
		}
		num -= 100 * Math.Max(0, c.WrongKillCost) * p.WrongKills;
		missionReward.Cents = Math.Max(0, num);
		missionReward.Quiet = p.Quiet;
		missionReward.Share = (p.Quiet ? c.ShareQuiet : (p.ByYou ? c.ShareLoud : 0));
		if (p.WrongKills > 0 && missionReward.Share > 0)
		{
			missionReward.Share = Math.Max(0, missionReward.Share - 1);
		}
		missionReward.Line = "$" + (missionReward.Cents / 100).ToString(CultureInfo.InvariantCulture) + (missionReward.Quiet ? " (quiet)" : (p.ByYou ? " (loud)" : " (someone beat you to it)")) + ((p.WrongKills > 0) ? (", " + p.WrongKills + " wrong man" + ((p.WrongKills == 1) ? "" : "s")) : "") + ((missionReward.Share > 0) ? (", standing +" + missionReward.Share + " in " + p.Town) : "");
		return missionReward;
	}

	public static string Story(MissionPlan p)
	{
		if (p == null)
		{
			return "";
		}
		if (p.Stage == MissionStage.Failed)
		{
			return "In person: " + p.Outcome + ".";
		}
		if (p.TakenAlive)
		{
			return "In person: you took " + p.Mark + " alive at " + p.SiteName + (p.Quiet ? " before his men knew." : ". His men saw it.");
		}
		if (p.Quiet)
		{
			return "In person: " + p.Mark + " died at " + p.SiteName + " and nobody saw who did it.";
		}
		if (p.ByYou)
		{
			return "In person: you killed " + p.Mark + " at " + p.SiteName + ". His men know who did it.";
		}
		return "In person: " + p.Mark + " is dead at " + p.SiteName + ", but not by your hand.";
	}

	public static void Write(StringBuilder sb, MissionPlan p)
	{
		if (p == null)
		{
			sb.Append("null");
			return;
		}
		sb.Append("{");
		S("favorId", p.FavorId, first: true);
		S("defId", p.DefId);
		S("town", p.Town);
		S("district", p.District);
		S("faction", p.Faction);
		S("factionName", p.FactionName);
		S("giver", p.Giver);
		S("giverRole", p.GiverRole);
		S("mark", p.Mark);
		S("siteId", p.SiteId);
		S("siteName", p.SiteName);
		S("tell", p.TellId);
		S("markId", p.MarkId);
		S("markRole", p.MarkRole);
		S("markCampId", p.MarkCampId);
		S("markSource", p.MarkSource);
		S("rosterWhy", p.RosterWhy);
		S("lifeKind", p.LifeKind);
		N("gx", F(p.GX));
		N("gy", F(p.GY));
		N("gz", F(p.GZ));
		N("sx", F(p.SX));
		N("sy", F(p.SY));
		N("sz", F(p.SZ));
		N("decoys", p.Decoys.ToString(CultureInfo.InvariantCulture));
		N("guards", p.Guards.ToString(CultureInfo.InvariantCulture));
		N("pay", p.PayCents.ToString(CultureInfo.InvariantCulture));
		N("quietBonus", p.QuietBonusCents.ToString(CultureInfo.InvariantCulture));
		S("stage", p.Stage.ToString());
		N("identified", p.Identified ? "true" : "false");
		N("alerted", p.Alerted ? "true" : "false");
		N("wrongKills", p.WrongKills.ToString(CultureInfo.InvariantCulture));
		N("acceptedMin", p.AcceptedMin.ToString(CultureInfo.InvariantCulture));
		N("expiresMin", p.ExpiresMin.ToString(CultureInfo.InvariantCulture));
		S("outcome", p.Outcome);
		N("takenAlive", p.TakenAlive ? "true" : "false");
		sb.Append("}");
		static string F(float f)
		{
			return f.ToString("0.###", CultureInfo.InvariantCulture);
		}
		void N(string k, string v)
		{
			sb.Append(", ");
			MiniJson.Q(sb, k);
			sb.Append(": ").Append(v);
		}
		void S(string k, string v, bool first = false)
		{
			if (!first)
			{
				sb.Append(", ");
			}
			MiniJson.Q(sb, k);
			sb.Append(": ");
			MiniJson.Q(sb, v ?? "");
		}
	}

	public static MissionPlan Read(Dictionary<string, object> o)
	{
		if (o == null)
		{
			return null;
		}
		MissionPlan missionPlan = new MissionPlan
		{
			FavorId = T("favorId"),
			DefId = T("defId"),
			Town = T("town"),
			District = T("district"),
			Faction = T("faction"),
			FactionName = T("factionName"),
			Giver = T("giver"),
			GiverRole = T("giverRole"),
			Mark = T("mark"),
			SiteId = T("siteId"),
			SiteName = T("siteName"),
			TellId = T("tell"),
			MarkId = T("markId"),
			MarkRole = T("markRole"),
			MarkCampId = T("markCampId"),
			MarkSource = T("markSource"),
			RosterWhy = T("rosterWhy"),
			LifeKind = T("lifeKind"),
			GX = Fl("gx"),
			GY = Fl("gy"),
			GZ = Fl("gz"),
			SX = Fl("sx"),
			SY = Fl("sy"),
			SZ = Fl("sz"),
			Decoys = I("decoys"),
			Guards = I("guards"),
			PayCents = I("pay"),
			QuietBonusCents = I("quietBonus"),
			Identified = B("identified"),
			Alerted = B("alerted"),
			WrongKills = I("wrongKills"),
			AcceptedMin = L("acceptedMin"),
			ExpiresMin = L("expiresMin"),
			Outcome = T("outcome"),
			TakenAlive = B("takenAlive")
		};
		if (Enum.TryParse<MissionStage>(T("stage"), ignoreCase: true, out var result))
		{
			missionPlan.Stage = result;
		}
		return missionPlan;
		bool B(string k)
		{
			object obj = V(k);
			if (obj is bool)
			{
				return (bool)obj;
			}
			return string.Equals(T(k), "true", StringComparison.OrdinalIgnoreCase);
		}
		double D(string k)
		{
			object obj2 = V(k);
			if (obj2 is double)
			{
				return (double)obj2;
			}
			double.TryParse(T(k), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2);
			return result2;
		}
		float Fl(string k)
		{
			return (float)D(k);
		}
		int I(string k)
		{
			return (int)Math.Round(D(k));
		}
		long L(string k)
		{
			return (long)Math.Round(D(k));
		}
		string T(string k)
		{
			if (V(k) != null)
			{
				return Convert.ToString(V(k), CultureInfo.InvariantCulture);
			}
			return "";
		}
		object V(string k)
		{
			if (!o.TryGetValue(k, out var value))
			{
				return null;
			}
			return value;
		}
	}

	public static void AfterLoad(MissionPlan p)
	{
		if (p != null && p.Stage == MissionStage.Search)
		{
			p.Stage = MissionStage.Travel;
			p.Alerted = false;
			p.AlertWhy = "";
		}
	}
}
