using System.Collections.Generic;
using System.Text;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4InformantsTest
{
	internal static string Run(NemesisMod m, string c, string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		string text2 = c;
		if (text.Length > 0 && (c == "turnhim" || c == "betray"))
		{
			text2 = c + " " + text;
		}
		P4InfCfg cfg = P4Informants.get_Cfg();
		P4Informants.Load();
		string text3 = "Nemesis 2.63 " + text2 + ": ";
		switch (text2)
		{
		case "turnhim status":
		case "betray status":
			return text3 + P4Informants.Status();
		case "turnhim judge":
		case "betray judge":
			return text3 + Judge(m, text2 == "betray judge");
		default:
			if (!cfg.Enabled)
			{
				return text3 + "INFO [Informants] Enabled=false - nothing runs.";
			}
			switch (text2)
			{
			case "turnhim yes":
			case "turnhim no":
			case "turnhim bad":
				P4Informants.ForceNext = text2.Substring(8);
				return text3 + "the next Turn him roll is forced to '" + P4Informants.ForceNext + "'.";
			case "turnhim off":
				P4Informants.ForceNext = null;
				return text3 + "forced roll cleared.";
			case "turnhim":
			case "turnhim setup":
			{
				if (m._activeNemesisPed != null)
				{
					return text3 + "INFO " + ((m.ActiveRecord != null) ? m.ActiveRecord.Name : "a nemesis") + " is already out for you - deal with him first.";
				}
				Ped character2 = Game.Player.Character;
				NemesisRecord nemesisRecord = null;
				for (int j = 0; j < m.Roster.Count; j++)
				{
					NemesisRecord nemesisRecord2 = m.Roster[j];
					if (nemesisRecord2.Gang != null && nemesisRecord2.IsAlive && !nemesisRecord2.PresumedDead && !nemesisRecord2.Informant && nemesisRecord2.CanHunt && !P4Rats.ChildRec(nemesisRecord2) && nemesisRecord2.HateTier != HateTier.Murderous && nemesisRecord2 != m.ActiveRecord && !m._worldNemeses.ContainsValue(nemesisRecord2))
					{
						nemesisRecord = nemesisRecord2;
						break;
					}
				}
				if (nemesisRecord == null)
				{
					return text3 + "INFO no free faction man in the roster who could be turned.";
				}
				m.SpawnEncounter(nemesisRecord, EncounterKind.Idle, character2);
				bool flag = m._activeNemesisPed != null;
				P4Log.Line("[TURNHIM-TEST] setup " + nemesisRecord.Name + " spawned " + flag);
				return text3 + (flag ? (nemesisRecord.Name + " of the " + ((Gangs.ById(nemesisRecord.Gang) != null) ? Gangs.ById(nemesisRecord.Gang).Name : nemesisRecord.Gang) + " is out there (idle, out of sight). Walk up and talk, or hold him up and interrogate: pick Turn him.") : "INFO no spot out of view for him - move somewhere open and try again.");
			}
			case "turnhim expose":
			{
				for (int k = 0; k < P4Informants.Infs.Count; k++)
				{
					P4Inf p4Inf = P4Informants.Infs[k];
					if (p4Inf.State != "reporting" && p4Inf.State != "quiet")
					{
						continue;
					}
					NemesisRecord nemesisRecord3 = null;
					for (int l = 0; l < m.Roster.Count; l++)
					{
						if ((m.Roster[l].Id ?? m.Roster[l].Name) == p4Inf.Id)
						{
							nemesisRecord3 = m.Roster[l];
						}
					}
					if (nemesisRecord3 != null)
					{
						P4Rats.ForceExpose(m, nemesisRecord3);
						P4Informants.States(m, cfg);
						bool flag2 = P4InfRules.Final(p4Inf.State) && !nemesisRecord3.Informant;
						P4Log.Line("[TURNHIM-TEST] expose " + p4Inf.Name + " -> " + p4Inf.State);
						return text3 + p4Inf.Name + " -> " + P4InfRules.StateWord(p4Inf.State) + (flag2 ? ". PASS: exposed, words-only state + one news line." : ". FAIL: state did not change.");
					}
				}
				return text3 + "INFO no reporting informant - turn a man first.";
			}
			case "betray clear":
				P4Informants.Clear();
				return text3 + "betrayal stood down, cooldown reset.";
			case "betray":
			{
				if (!cfg.CrewBetrayal)
				{
					return text3 + "INFO [Informants] CrewBetrayal=false.";
				}
				if (!P4Rats.get_On())
				{
					return text3 + "INFO [Rats] Enabled=false.";
				}
				string text4 = P4CrewRatBlips.Text();
				if (text4 == null)
				{
					return text3 + "INFO Outfit's crew handles bus is missing (needs Outfit 0.7.404+).";
				}
				Ped character = Game.Player.Character;
				List<string[]> list = P4Rats.CrewRows();
				for (int i = 0; i < list.Count; i++)
				{
					string[] array = list[i];
					string text5 = (array[2] + " " + array[12] + " " + array[13]).ToLowerInvariant();
					if (text5.Contains(" kid") || text5.Contains("child"))
					{
						continue;
					}
					int num = P4CrewRatRules.Handle(text4, array[2]);
					if (num == 0)
					{
						continue;
					}
					try
					{
						if (!ENTITY.DOES_ENTITY_EXIST(num) || PED.IS_PED_DEAD_OR_DYING(num, p1: true) || (new Ped(num).Position - character.Position).Length() > cfg.BetrayNearM)
						{
							continue;
						}
						goto IL_057b;
					}
					catch
					{
					}
					continue;
					IL_057b:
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
					p4Rat.Since = m.GameMinutesNow();
					p4Rat.KnowsCamp = true;
					p4Rat.KnowsRoute = true;
					Gang gang = null;
					int num2 = -1;
					Gang[] all = Gangs.All;
					int num3 = 0;
					while (all != null && num3 < all.Length)
					{
						if (all[num3] != null && !m.IsDestroyed(all[num3]))
						{
							int num4 = m.NotorietyOf(all[num3]);
							if (num4 > num2)
							{
								num2 = num4;
								gang = all[num3];
							}
						}
						num3++;
					}
					p4Rat.Handler = ((gang == null) ? "odriscoll" : gang.Id);
					P4Rats.SaveNow();
					P4Informants.Arm(m, cfg, p4Rat, m.GameMinutesNow(), test: true);
					P4Log.Line("[BETRAY-TEST] armed " + p4Rat.Name + " -> " + p4Rat.Handler);
					return text3 + p4Rat.Name + " will sell you to the " + ((gang != null) ? gang.Name : p4Rat.Handler) + ". Warnings: " + ((P4Informants.BWarns == 0) ? "none (sharp)" : P4Informants.BWarns.ToString()) + ". Riders come in a few seconds out of town; he turns on you. Run 'betray judge' after the fight.";
				}
				return text3 + "INFO no adult crew man riding with you within " + cfg.BetrayNearM.ToString("0") + " m.";
			}
			default:
				return text3 + "unknown (turnhim setup|yes|no|bad|off|judge|expose|status, betray|judge|status|clear)";
			}
		}
	}

	private static string Judge(NemesisMod m, bool betray)
	{
		P4InfCfg c = new P4InfCfg();
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		float num2 = P4InfRules.TurnPct(c, 10, 0, 1f, 0f);
		float num3 = P4InfRules.TurnPct(c, 90, 2, 1f, 0f);
		if (!(num2 > num3))
		{
			num++;
			stringBuilder.Append("FAIL low-loyalty dim not easier than loyal sharp; ");
		}
		if (P4InfRules.HasDigit(P4InfRules.Word(num2)) || P4InfRules.HasDigit(P4InfRules.Row("A", "B", "reporting")))
		{
			num++;
			stringBuilder.Append("FAIL a number on screen; ");
		}
		if (P4InfRules.SeenNotoriety(c, "no", witness: false) != 0)
		{
			num++;
			stringBuilder.Append("FAIL anger without a witness; ");
		}
		if (P4InfRules.BetrayPct(c, 80) != 0f || !(P4InfRules.BetrayPct(c, 5) > P4InfRules.BetrayPct(c, 30)))
		{
			num++;
			stringBuilder.Append("FAIL betray dice; ");
		}
		if (betray)
		{
			string bEnd = P4Informants.BEnd;
			stringBuilder.Append("phase '" + P4Informants.BPhase + "', end '" + bEnd + "', warnings " + P4Informants.BWarnDone + "/" + P4Informants.BWarns + ". ");
			if (num != 0)
			{
				goto IL_0184;
			}
			switch (bEnd)
			{
			case "dead":
			case "taken":
			case "ran":
				break;
			default:
				goto IL_0184;
			}
			stringBuilder.Append("PASS: the betrayal ran and ended (" + bEnd + ") with one Reports line.");
			goto IL_0193;
		}
		P4Inf p4Inf = null;
		for (int i = 0; i < P4Informants.Infs.Count; i++)
		{
			if (p4Inf == null || P4Informants.Infs[i].At >= p4Inf.At)
			{
				p4Inf = P4Informants.Infs[i];
			}
		}
		if (p4Inf == null)
		{
			stringBuilder.Append((num == 0) ? "INFO rules PASS, nobody turned yet." : "");
			return stringBuilder.ToString();
		}
		NemesisRecord nemesisRecord = null;
		for (int j = 0; j < m.Roster.Count; j++)
		{
			if ((m.Roster[j].Id ?? m.Roster[j].Name) == p4Inf.Id)
			{
				nemesisRecord = m.Roster[j];
			}
		}
		bool flag = nemesisRecord?.Informant ?? false;
		stringBuilder.Append(p4Inf.Name + ": " + P4InfRules.StateWord(p4Inf.State) + ", informer flag " + flag + ". ");
		if (num == 0 && p4Inf.State == "reporting" && flag)
		{
			stringBuilder.Append("PASS: he works for you and is listed 'Reporting'.");
		}
		else if (num == 0 && P4InfRules.Final(p4Inf.State))
		{
			stringBuilder.Append("PASS: listed '" + P4InfRules.StateWord(p4Inf.State) + "' after exposure.");
		}
		else
		{
			stringBuilder.Append("FAIL: turned man not listed right.");
		}
		return stringBuilder.ToString();
		IL_0184:
		if (num == 0)
		{
			stringBuilder.Append("INFO rules PASS, no betrayal finished yet.");
		}
		goto IL_0193;
		IL_0193:
		return stringBuilder.ToString();
	}
}
