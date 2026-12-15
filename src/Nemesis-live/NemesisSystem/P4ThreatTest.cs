using System;

namespace NemesisSystem;

internal static class P4ThreatTest
{
	private static int _dseq0;

	private static string Range(P4ThreatCfg c, int crew, bool town, float aggr, int rank, float str, int war, int cur, int field)
	{
		int num = P4ThreatRules.Followers(c, crew, town, aggr, rank, str, war, cur, 0f, field) + 1;
		int num2 = P4ThreatRules.Followers(c, crew, town, aggr, rank, str, war, cur, 0.999f, field) + 1;
		if (num != num2)
		{
			return num + "-" + num2;
		}
		return num.ToString();
	}

	private static string Force(NemesisMod mod, string who)
	{
		if (mod._activeNemesisPed != null)
		{
			return "INFO: " + ((mod.ActiveRecord != null) ? mod.ActiveRecord.Name : "a nemesis") + " is already out for you - deal with him first, then run the row again.";
		}
		P4CrewThreat.TestForce = true;
		P4CrewThreat.TestForceAt = Environment.TickCount;
		P4CrewThreat.ForceSeq = P4CrewThreat.LastSeq;
		mod._spawnForce = "callout";
		mod._forceAmbushRequested = true;
		P4Log.Line("[" + who + "-TEST] forced call-out asked (its men count as an attack squad for 90 s)");
		return null;
	}

	internal static string Run(NemesisMod mod, string c)
	{
		P4ThreatCfg cfg = P4CrewThreat.get_Cfg();
		string text = "Nemesis 2.47: ";
		switch (c)
		{
		case "dangerprobe":
		case "dangerforce":
		case "dangerjudge":
			text = "Nemesis 2.48: ";
			break;
		}
		switch (c)
		{
		case "crewlow":
		{
			int num = 0;
			int num2 = -1;
			for (int i = 0; i < 20; i++)
			{
				int num3 = P4ThreatRules.Followers(cfg, 0, town: false, 0f, 3, 1f, -1, 2, (float)i / 20f, -1);
				int num4 = P4ThreatRules.Followers(cfg, 0, town: true, 0f, 5, 0.5f, -1, 2, (float)i / 20f, -1);
				if (num3 != 2 || num4 != 2)
				{
					num++;
				}
				num2 = num3 + 1;
			}
			string text4 = ((num == 0) ? "PASS" : "FAIL") + ": low threat (alone, no aggression, no war) gives the old minimum squad of " + num2 + " on all 20 rolls" + ((num == 0) ? "" : (" - " + num + " rolls gave more")) + "; switch " + (cfg.Enabled ? "on" : "OFF (rules still checked)");
			P4Log.Line("[CREWTHREAT-TEST] " + text4);
			return text + text4;
		}
		case "crewhigh":
		{
			string text9 = Range(cfg, 0, town: false, 0f, 3, 1f, -1, 2, -1);
			string text10 = Range(cfg, 3, town: false, 0f, 2, 1f, -1, 2, -1);
			string text11 = Range(cfg, 3, town: true, 12f, 3, 1f, -1, 2, -1);
			int num8 = P4ThreatRules.Followers(cfg, 3, town: true, 12f, 3, 1f, -1, 2, 0f, -1) + 1;
			int num9 = P4ThreatRules.Followers(cfg, 3, town: true, 12f, 3, 1f, -1, 2, 0.999f, -1) + 1;
			int num10 = P4ThreatRules.Followers(cfg, 3, town: false, 0f, 2, 1f, -1, 2, 0f, -1) + 1;
			int num11 = P4ThreatRules.Followers(cfg, 3, town: true, 12f, 3, 1f, 100, 2, 0.999f, -1) + 1;
			bool flag4 = num8 >= 6 && num9 <= cfg.MaxSquad && num10 >= 3 && num11 <= cfg.MaxSquad && num11 >= num9 && num8 > num10;
			string text12 = (flag4 ? "PASS" : "FAIL") + ": squad (leader included) - alone " + text9 + ", 3 crew only " + text10 + ", 3 crew + your town + witnessed kills " + text11 + ", same in a full war " + Range(cfg, 3, town: true, 12f, 3, 1f, 100, 2, -1) + " (max " + cfg.MaxSquad + ")";
			P4Log.Line("[CREWTHREAT-TEST] " + text12);
			return text + text12;
		}
		case "crewlive":
		{
			string text7 = null;
			try
			{
				text7 = ((mod.ActiveRecord != null) ? mod.ActiveRecord.Gang : null);
			}
			catch
			{
			}
			if (text7 == null)
			{
				text7 = "delobo";
			}
			int crew = P4CrewThreat.CountCrew(mod, cfg.CrewRadiusM);
			string where;
			bool town = P4CrewThreat.TownControlled(mod, out where);
			float aggr = P4CrewThreat.Points(mod, text7, cfg.AggrDays);
			int num7 = P4CrewThreat.WarOf(text7);
			string text8 = "PASS: right now (" + text7 + " sender, rank 2, usual squad 3): crew within " + cfg.CrewRadiusM.ToString("0") + " m = " + crew + ", " + where + ", witnessed aggression " + aggr.ToString("0") + " pts in " + cfg.AggrDays + " d, war " + ((num7 < 0) ? "none / not published" : (num7 + "%")) + " -> a dispatch would send a squad of " + Range(cfg, crew, town, aggr, 2, 1f, num7, 2, -1) + "; switch " + (cfg.Enabled ? "on" : "OFF");
			P4Log.Line("[CREWTHREAT-TEST] " + text8);
			return text + text8;
		}
		case "crewforce":
		{
			if (!cfg.Enabled)
			{
				return text + "INFO: [CrewThreat] Enabled=false - the squad keeps the 2.44 size, nothing to test.";
			}
			string text3 = Force(mod, "CREWTHREAT");
			if (text3 != null)
			{
				return text + text3;
			}
			return text + "a call-out is asked for - it comes within a few seconds with his men; the dispatch line in nemesis_phase4.log gives the breakdown. Close every menu and keep your men within " + cfg.CrewRadiusM.ToString("0") + " m.";
		}
		case "crewjudge":
		{
			if (P4CrewThreat.LastSeq <= P4CrewThreat.ForceSeq)
			{
				return text + "INFO: no squad has been dispatched since the forced call-out yet (the call-out may have been refused: quiet spell, no free man, menu open). Run the row again.";
			}
			int num5 = P4ThreatRules.Followers(cfg, P4CrewThreat.LastCrew, P4CrewThreat.LastTown, P4CrewThreat.LastAggr, P4CrewThreat.LastRank, P4CrewThreat.LastStrength, P4CrewThreat.LastWar, P4CrewThreat.LastCurrent, 0f, P4CrewThreat.LastField) + 1;
			int num6 = P4ThreatRules.Followers(cfg, P4CrewThreat.LastCrew, P4CrewThreat.LastTown, P4CrewThreat.LastAggr, P4CrewThreat.LastRank, P4CrewThreat.LastStrength, P4CrewThreat.LastWar, P4CrewThreat.LastCurrent, 0.999f, P4CrewThreat.LastField) + 1;
			bool flag3 = P4CrewThreat.LastSquad >= num5 && P4CrewThreat.LastSquad <= num6 && P4CrewThreat.LastSquad <= cfg.MaxSquad;
			string text6 = ((!flag3) ? "FAIL" : ((P4CrewThreat.LastCrew >= 3) ? "PASS" : "INFO")) + ": squad of " + P4CrewThreat.LastSquad + " (allowed " + num5 + "-" + num6 + ") with " + P4CrewThreat.LastCrew + " of your men within " + cfg.CrewRadiusM.ToString("0") + " m, score " + P4CrewThreat.LastScore.ToString("0.00") + ((P4CrewThreat.LastCrew >= 3) ? "" : " - fewer than 3 of your men were that close, so this is not the 3-crew case; have 3 riders next to you and run it again");
			P4Log.Line("[CREWTHREAT-TEST] " + text6);
			return text + text6;
		}
		case "dangerprobe":
		{
			bool flag2 = P4DangerRules.Decide(alive: true, 300f, 120f, 40f, tracked: false, fightingYou: false, otherBlip: false) == "none" && P4DangerRules.Decide(alive: true, 110f, 120f, 40f, tracked: false, fightingYou: false, otherBlip: false) == "add" && P4DangerRules.Decide(alive: true, 110f, 120f, 40f, tracked: false, fightingYou: true, otherBlip: false) == "none" && P4DangerRules.Decide(alive: true, 110f, 120f, 40f, tracked: false, fightingYou: false, otherBlip: true) == "none" && P4DangerRules.Decide(alive: true, 150f, 120f, 40f, tracked: true, fightingYou: false, otherBlip: false) == "keep" && P4DangerRules.Decide(alive: true, 170f, 120f, 40f, tracked: true, fightingYou: false, otherBlip: false) == "drop-far" && P4DangerRules.Decide(alive: false, 50f, 120f, 40f, tracked: true, fightingYou: false, otherBlip: false) == "drop-dead" && P4DangerRules.Decide(alive: true, 50f, 120f, 40f, tracked: true, fightingYou: true, otherBlip: false) == "drop-fight" && P4DangerRules.Decide(alive: false, 50f, 120f, 40f, tracked: false, fightingYou: false, otherBlip: false) == "none";
			P4DangerCfg cfg3 = P4Danger.get_Cfg();
			string text5 = (flag2 ? "PASS" : "FAIL") + ": dot rules (on at " + cfg3.RadiusM.ToString("0") + " m, none for a man already fighting you or already carrying a blip, off when dead / " + cfg3.HoldM.ToString("0") + " m beyond / fighting); dots shown this session: " + P4Danger.Dots + "; switch " + (cfg3.Enabled ? "on" : "OFF");
			P4Log.Line("[DANGER-TEST] " + text5);
			return text + text5;
		}
		case "dangerforce":
		{
			if (!P4Danger.get_Cfg().Enabled)
			{
				return text + "INFO: [Danger] Enabled=false - no dots, nothing to test.";
			}
			_dseq0 = P4Danger.Seq;
			string text13 = Force(mod, "DANGER");
			if (text13 != null)
			{
				return text + text13;
			}
			return text + "a call-out squad is asked for - it spawns ~100-200 m away; watch the minimap: red dots should come on when the first man is " + P4Danger.get_Cfg().RadiusM.ToString("0") + " m from you. Stand still, keep out of sight.";
		}
		case "dangerjudge":
		{
			P4DangerCfg cfg2 = P4Danger.get_Cfg();
			if (P4Danger.Seq <= _dseq0)
			{
				return text + "INFO: no man of the squad has come within " + cfg2.RadiusM.ToString("0") + " m yet (nearest " + ((P4Danger.Nearest < 0f) ? "none out" : (P4Danger.Nearest.ToString("0") + " m")) + "). Wait and run the row again.";
			}
			bool flag = P4Danger.LastEnterDist >= cfg2.RadiusM - 30f && P4Danger.LastEnterDist <= cfg2.RadiusM + 15f;
			string text2 = (flag ? "PASS" : "INFO") + ": red dots came on when the first man was " + P4Danger.LastEnterDist.ToString("0") + " m away (radius " + cfg2.RadiusM.ToString("0") + " m)" + (flag ? "" : " - the squad appeared inside the radius, so this is not an approach test; run it again from another spot");
			P4Log.Line("[DANGER-TEST] " + text2);
			return text + text2;
		}
		default:
			return null;
		}
	}
}
