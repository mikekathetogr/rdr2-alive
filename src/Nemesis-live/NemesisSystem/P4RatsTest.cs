using System.Collections.Generic;
using System.Text;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4RatsTest
{
	internal static string Run(NemesisMod m, string c)
	{
		P4RatCfg cfg = P4Rats.get_Cfg();
		if (!cfg.Enabled && c != "ratjudge" && c != "ratclear")
		{
			return "Nemesis: rats are switched OFF ([Rats] Enabled=false).";
		}
		long num = m.GameMinutesNow();
		switch (c)
		{
		case "ratcrew":
		{
			List<string[]> list = P4Rats.CrewRows();
			for (int i = 0; i < list.Count; i++)
			{
				string[] array = list[i];
				string text = (array[2] + " " + array[12] + " " + array[13]).ToLowerInvariant();
				if (text.Contains(" kid") || text.Contains("child"))
				{
					continue;
				}
				string id = "crew:" + array[1];
				P4Rat p4Rat = P4Rats.Find(id);
				if (p4Rat == null)
				{
					p4Rat = new P4Rat();
					p4Rat.Id = id;
					P4Rats.Rats.Add(p4Rat);
				}
				int.TryParse(array[7], out var result);
				p4Rat.Name = array[2];
				p4Rat.Side = "crew";
				p4Rat.Gang = "outfit";
				p4Rat.State = "active";
				p4Rat.Loyalty = result;
				p4Rat.Smarts = P4Rats.CrewSmarts(m, array[2], array[13]);
				p4Rat.Since = num;
				p4Rat.KnowsCamp = true;
				p4Rat.KnowsRoute = true;
				Gang gang = null;
				int num3 = -1;
				Gang[] all = Gangs.All;
				int num4 = 0;
				while (all != null && num4 < all.Length)
				{
					if (all[num4] != null && !m.IsDestroyed(all[num4]))
					{
						int num5 = m.NotorietyOf(all[num4]);
						if (num5 > num3)
						{
							num3 = num5;
							gang = all[num4];
						}
					}
					num4++;
				}
				p4Rat.Handler = ((gang == null) ? "odriscoll" : gang.Id);
				P4Log.Line("[RATS] TESTBENCH crew rat " + p4Rat.Name + " -> " + p4Rat.Handler);
				return "Nemesis: " + p4Rat.Name + " (loyalty " + result + ") now sells you to the " + ((Gangs.ById(p4Rat.Handler) != null) ? Gangs.ById(p4Rat.Handler).Name : p4Rat.Handler) + ". Their attacks come faster and bigger (log [RATS] / [CREWTHREAT]). Use ratroll to roll discovery.";
			}
			return "Nemesis: no adult crew man in the Outfit YOUR GANG feed - recruit one first.";
		}
		case "ratenemy":
		case "ratletter":
		{
			Ped character = Game.Player.Character;
			NemesisRecord nemesisRecord = null;
			float num6 = 1E+09f;
			for (int j = 0; j < m.Roster.Count; j++)
			{
				NemesisRecord nemesisRecord2 = m.Roster[j];
				if (nemesisRecord2.Gang == null || !nemesisRecord2.IsAlive || nemesisRecord2.PresumedDead || P4Rats.ChildRec(nemesisRecord2))
				{
					continue;
				}
				if (c == "ratletter" && !nemesisRecord2.Informant)
				{
					P4Rat p4Rat2 = P4Rats.Find(nemesisRecord2.Id ?? nemesisRecord2.Name);
					if (p4Rat2 == null || p4Rat2.Side != "enemy")
					{
						continue;
					}
				}
				float num7 = 100000000f;
				try
				{
					if (character != null)
					{
						Vector3 position = character.Position;
						float num8 = nemesisRecord2.OriginX - position.X;
						float num9 = nemesisRecord2.OriginY - position.Y;
						num7 = num8 * num8 + num9 * num9;
					}
				}
				catch
				{
				}
				if (nemesisRecord == null || num7 < num6)
				{
					nemesisRecord = nemesisRecord2;
					num6 = num7;
				}
			}
			if (nemesisRecord == null)
			{
				if (!(c == "ratletter"))
				{
					return "Nemesis: no adult gang man on the roster.";
				}
				return "Nemesis: nobody feeds you yet - run ratenemy or turn a man first.";
			}
			if (c == "ratenemy")
			{
				string id2 = nemesisRecord.Id ?? nemesisRecord.Name;
				P4Rat p4Rat3 = P4Rats.Find(id2);
				if (p4Rat3 == null)
				{
					p4Rat3 = new P4Rat();
					p4Rat3.Id = id2;
					P4Rats.Rats.Add(p4Rat3);
				}
				p4Rat3.Name = nemesisRecord.Name;
				p4Rat3.Side = "enemy";
				p4Rat3.Gang = nemesisRecord.Gang;
				p4Rat3.State = "active";
				p4Rat3.Loyalty = Mind.F(nemesisRecord, "Loyalty");
				p4Rat3.Smarts = P4Rats.SmartsOf(nemesisRecord);
				p4Rat3.Since = num;
				p4Rat3.Handler = ((nemesisRecord.Gang == "odriscoll") ? "lemoyne" : "odriscoll");
				if (Gangs.ById(p4Rat3.Handler) == null)
				{
					Gang[] all2 = Gangs.All;
					int num10 = 0;
					while (all2 != null && num10 < all2.Length)
					{
						if (all2[num10] != null && all2[num10].Id != nemesisRecord.Gang)
						{
							p4Rat3.Handler = all2[num10].Id;
							break;
						}
						num10++;
					}
				}
				P4Log.Line("[RATS] TESTBENCH enemy rat " + p4Rat3.Name + " (" + p4Rat3.Gang + ") feeds " + p4Rat3.Handler);
				return "Nemesis: " + nemesisRecord.Name + " (" + nemesisRecord.Gang + ") now feeds the " + p4Rat3.Handler + " and carries their letter. Hold him and interrogate: [Go through his coat for papers]; pay / threaten may flip him.";
			}
			P4Rats.ForceLetter(m, nemesisRecord);
			return "Nemesis: a letter from " + nemesisRecord.Name + " was asked for (it shows now, or when somebody is near you). Log: [RATS] letter.";
		}
		case "spotintel":
		{
			string text2 = "odriscoll";
			try
			{
				if (m.ActiveRecord != null && m.ActiveRecord.Gang != null)
				{
					text2 = m.ActiveRecord.Gang;
				}
			}
			catch
			{
			}
			P4Rats.ComingIntel[text2] = num;
			P4Log.Line("[SPOT] TESTBENCH intel on the " + text2);
			return "Nemesis: you now hold a 'who's coming for you' letter about the " + text2 + " - their squad is spotted from " + P4SpotRules.Radius(P4Spot.get_Cfg(), 120f, intel: true).ToString("0") + " m instead of 120 m (blips only with guards near you). Then run callout / crewforce.";
		}
		case "ratintel":
		{
			int num11 = 0;
			for (int k = 0; k < P4Rats.Rats.Count; k++)
			{
				P4Rat p4Rat4 = P4Rats.Rats[k];
				if (p4Rat4.Side == "enemy" && p4Rat4.State == "active")
				{
					p4Rat4.Intel = true;
					p4Rat4.IntelAt = num;
					num11++;
				}
			}
			return "Nemesis: " + num11 + " enemy rat(s) marked as known to you. Walk toward one (ratenemy picks the nearest gang man) - with guards he gets a blip within " + P4SpotRules.Radius(P4Spot.get_Cfg(), P4Spot.get_Cfg().RatM, intel: true).ToString("0") + " m, alone only the log says you'd spot him.";
		}
		case "spotjudge":
		{
			P4SpotCfg c2 = new P4SpotCfg();
			bool flag = !P4SpotRules.BlipsAllowed(c2, 0) && P4SpotRules.BlipsAllowed(c2, 1) && P4SpotRules.Radius(c2, 120f, intel: true) == 240f && P4SpotRules.Radius(c2, 120f, intel: false) == 120f;
			P4SpotCfg p4SpotCfg = new P4SpotCfg();
			p4SpotCfg.GuardGate = false;
			p4SpotCfg.IntelRange = false;
			flag &= P4SpotRules.BlipsAllowed(p4SpotCfg, 0) && P4SpotRules.Radius(p4SpotCfg, 120f, intel: true) == 120f;
			bool allowed;
			float num2 = P4Spot.SquadRadius(m, 120f, out allowed);
			return (flag ? "PASS" : "FAIL") + ": rules (no guards = no blips, intel doubles the range, switches off = 2.54); right now guards within " + P4Spot.get_Cfg().GuardM.ToString("0") + " m: " + P4Spot.Guards + ", intel " + (P4Spot.Intel ? "yes" : "no") + ", squad radius " + num2.ToString("0") + " m, blips " + (allowed ? "allowed" : "OFF (alone)") + ", rat blips on " + P4Spot.get_RatBlipCount() + "; last: " + P4Spot.Last;
		}
		case "ratroll":
			P4Rats.Background(m, cfg, num);
			return "Nemesis: one background turn / discovery check ran - every roll is in nemesis_phase4.log ([RATS]).";
		case "ratclear":
			P4Rats.Clear();
			return "Nemesis: rat list cleared.";
		case "ratjudge":
			return Judge(m);
		default:
			return "Nemesis: unknown rat command " + c;
		}
	}

	private static string Judge(NemesisMod m)
	{
		P4RatCfg c = new P4RatCfg();
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		float num = P4RatRules.TurnPct(c, 10, 1, 1f);
		float num2 = P4RatRules.TurnPct(c, 90, 1, 1f);
		flag = flag && num > num2 && num2 < 1f;
		stringBuilder.Append("turn loyalty 10 = " + num.ToString("0.0") + "%, 90 = " + num2.ToString("0.0") + "%; ");
		float num3 = P4RatRules.FindPct(c, 30, 0, 1f);
		float num4 = P4RatRules.FindPct(c, 30, 2, 1f);
		flag = flag && num3 > num4;
		stringBuilder.Append("found dim " + num3.ToString("0.0") + "% sharp " + num4.ToString("0.0") + "%; ");
		flag &= P4RatRules.TurnBias(c, "a") == P4RatRules.TurnBias(c, "a");
		flag &= P4RatRules.ChildModel("cs_kid_male") && !P4RatRules.ChildModel("g_m_m_uniduster_01");
		P4ThreatCfg c2 = new P4ThreatCfg();
		flag &= P4ThreatRules.Compute(c2, 0, town: false, 0f, 1, 1f, -1, 2, 0.5f, -1, 0f).Followers == 2;
		flag &= P4ThreatRules.Compute(c2, 0, town: false, 0f, 1, 1f, -1, 2, 0.5f, -1, 3f).Followers > 2;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < P4Rats.Rats.Count; i++)
		{
			if (P4Rats.Rats[i].State == "active")
			{
				if (P4Rats.Rats[i].Side == "crew")
				{
					num5++;
				}
				else
				{
					num6++;
				}
			}
		}
		return (flag ? "PASS" : "FAIL") + ": " + stringBuilder?.ToString() + "active now: " + num5 + " in your crew, " + num6 + " enemy rats feeding others; pressure " + P4Rats.PressureFor(null).ToString("0.00") + "; session rolls " + P4Rats.Rolls + ", turned " + P4Rats.Turned + ", found " + P4Rats.Found + ", letters " + P4Rats.Letters + ", held " + P4Rats.Held + "; switch " + (P4Rats.get_Cfg().Enabled ? "on" : "OFF");
	}
}
