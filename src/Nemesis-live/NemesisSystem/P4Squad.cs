using System;
using RDR2;

namespace NemesisSystem;

internal static class P4Squad
{
	private static bool _registered;

	internal static NemesisMod Mod;

	internal static void Register()
	{
		if (_registered)
		{
			return;
		}
		_registered = true;
		try
		{
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.SquadName", new Func<string, string, string>(BusName));
		}
		catch
		{
		}
	}

	internal static string BusName(string gang, string seed)
	{
		try
		{
			return P4SquadRules.Name(gang, seed, seed);
		}
		catch
		{
			return null;
		}
	}

	internal static string Of(NemesisRecord rec)
	{
		if (rec == null || string.IsNullOrEmpty(rec.Gang))
		{
			return null;
		}
		return P4SquadRules.Name(rec.Gang, rec.Id ?? rec.FullName, rec.Name);
	}

	internal static int Men(NemesisMod m)
	{
		int num = 0;
		for (int i = 0; i < m._followers.Count; i++)
		{
			Ped ped = m._followers[i];
			if (ped != null && ped.Exists() && !ped.IsDead)
			{
				num++;
			}
		}
		return num;
	}

	internal static void Spawned(NemesisMod m, NemesisRecord rec, int kind, bool attack)
	{
		string lastCard = NemesisHeadsUp.LastCard;
		NemesisHeadsUp.LastCard = null;
		if (!attack || m == null || rec == null)
		{
			return;
		}
		try
		{
			if (m.ActiveRecord != rec)
			{
				return;
			}
			Ped activeNemesisPed = m._activeNemesisPed;
			if (activeNemesisPed == null || !activeNemesisPed.Exists())
			{
				return;
			}
			int num = Men(m);
			Gang gang = null;
			try
			{
				gang = ((rec.Gang != null) ? Gangs.ById(rec.Gang) : null);
			}
			catch
			{
			}
			string text = ((gang != null && !string.IsNullOrEmpty(gang.Name)) ? gang.Name : null);
			string text2 = ((num > 0) ? Of(rec) : null);
			string text3 = NemesisHeadsUp.How(m, kind, lastCard);
			string text4;
			string text5;
			if (text2 != null)
			{
				text4 = P4SquadRules.HeadsUpTitle(text2, text);
				text5 = P4SquadRules.HeadsUpBody(rec.FullName, num, text3);
			}
			else
			{
				text4 = ((text != null) ? (text + " coming for you") : (rec.FullName + " is coming for you"));
				text5 = rec.FullName + ((num > 0) ? (" + " + num + ((num == 1) ? " man" : " men")) : "") + ", " + text3;
			}
			string text6 = NemesisHeadsUp.Why(m, rec);
			string text7 = ((rec.Gang != null) ? rec.Gang : ("nem|" + (rec.Id ?? rec.FullName)));
			Func<string[], bool> func = NemesisHeadsUp.Bus();
			bool flag = false;
			string text8 = ((text2 != null) ? P4SquadRules.Notice(text2, rec.FullName, num, text3) : null);
			bool flag2 = false;
			try
			{
				flag2 = P4Isolation.HoldSquad(m, rec, text4, text5, text6, text7, rec.Gang ?? "", text8);
			}
			catch (Exception ex)
			{
				P4Log.Err("isolation squad", ex);
			}
			if (func != null && !flag2)
			{
				flag = func(new string[5]
				{
					text7,
					rec.Gang ?? "",
					text4,
					text5,
					text6 ?? ""
				});
			}
			if (text2 != null)
			{
				if (!flag2)
				{
					m.GrudgeNotice(text8);
				}
				m.Feed("SQUAD " + P4Text.Cap(text2) + ((text != null) ? (" (" + text + ")") : "") + ": " + rec.FullName + " + " + num + ", " + text3, Theme.Warn, rec);
				P4Log.Line("SQUAD " + text2 + " | leader " + rec.FullName + " (" + rec.Id + ") + " + num + " | " + text3 + " | heads-up " + (flag2 ? "held (isolation: nobody could have told you)" : ((func == null) ? "no Outfit bus" : (flag ? "sent" : "held"))));
			}
			m.GrudgeLog("HEADS-UP " + (flag2 ? "held (isolation: nobody could have told you)" : ((func == null) ? "no Outfit bus - not shown" : (flag ? "sent" : "held (cooldown / off)"))) + ": " + text4 + " | " + text5 + " | " + (text6 ?? "(gang reason from Outfit)") + " [kind " + kind + ((lastCard != null) ? (", " + lastCard) : "") + "]");
		}
		catch (Exception ex2)
		{
			try
			{
				m.GrudgeLog("HEADS-UP failed: " + ex2.Message);
			}
			catch
			{
			}
		}
	}

	internal static string Who(string who)
	{
		try
		{
			NemesisMod mod = Mod;
			if (mod == null || string.IsNullOrEmpty(who))
			{
				return who;
			}
			NemesisRecord activeRecord = mod.ActiveRecord;
			if (activeRecord == null || activeRecord.Name != who || mod._followers.Count == 0)
			{
				return who;
			}
			if (Men(mod) == 0)
			{
				return who;
			}
			return P4SquadRules.Who(who, Of(activeRecord));
		}
		catch
		{
			return who;
		}
	}
}
