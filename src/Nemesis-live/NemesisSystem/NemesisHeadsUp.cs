using System;
using RDR2;

namespace NemesisSystem;

public static class NemesisHeadsUp
{
	public const string Version = "nemesis-headsup 1.0 (Outfit 0.7.51, Nemesis 2.13)";

	public static string LastCard;

	private static Func<string[], bool> _bus;

	private static int _nextBus;

	internal static Func<string[], bool> Bus()
	{
		if (_bus != null)
		{
			return _bus;
		}
		int tickCount = Environment.TickCount;
		if (_nextBus != 0 && tickCount - _nextBus < 0)
		{
			return null;
		}
		_nextBus = tickCount + 5000;
		if (_nextBus == 0)
		{
			_nextBus = 1;
		}
		try
		{
			_bus = AppDomain.CurrentDomain.GetData("OutfitMod.v1.HeadsUp") as Func<string[], bool>;
		}
		catch
		{
			_bus = null;
		}
		return _bus;
	}

	public static void Spawned(NemesisMod m, NemesisRecord rec, int kind, bool attack)
	{
		P4Hooks.NemesisHeadsUp_Spawned(m, rec, kind, attack);
	}

	internal static string How(NemesisMod m, int kind, string card)
	{
		if (card != null && card == "plan-trap")
		{
			return "a trap laid on your road";
		}
		if (card != null && card == "plan-ride")
		{
			return "riding on you";
		}
		switch (kind)
		{
		case 0:
			return "setting an ambush";
		case 1:
			return "riding up behind you";
		case 2:
			return "waiting on the road ahead";
		case 3:
			return "a rifleman on the high ground";
		case 4:
		{
			string text = null;
			try
			{
				text = m._currentTown;
			}
			catch
			{
			}
			return "about to call you out" + (string.IsNullOrEmpty(text) ? "" : (" in " + text));
		}
		case 5:
			return "a hold-up";
		default:
			return "close by";
		}
	}

	public static string Why(NemesisMod m, NemesisRecord rec)
	{
		if (rec == null)
		{
			return null;
		}
		string text = Own(rec);
		if (rec.BossId != null && m != null)
		{
			NemesisRecord nemesisRecord = null;
			try
			{
				nemesisRecord = m.FindRecord(rec.BossId);
			}
			catch
			{
			}
			if (nemesisRecord != null && nemesisRecord != rec)
			{
				string text2 = Own(nemesisRecord);
				return "sent by " + nemesisRecord.FullName + ((text2 != null) ? (" - " + text2) : ((text != null) ? (" - " + text) : ""));
			}
		}
		return text;
	}

	private static string Own(NemesisRecord r)
	{
		bool flag = false;
		try
		{
			flag = NemesisMod.Fem(r);
		}
		catch
		{
		}
		string text = (flag ? "her" : "his");
		string text2 = (flag ? "her" : "him");
		string text3 = (flag ? "she" : "he");
		string text4 = ((!string.IsNullOrEmpty(r.KillLocation) && r.Origin != GrudgeOrigin.GangMember) ? (" in " + r.KillLocation) : "");
		if (!string.IsNullOrEmpty(r.AvengesKin))
		{
			return "you killed " + text + " " + r.AvengesKin;
		}
		if (r.TimesKilledPlayer > 0)
		{
			return text3 + " killed you before and wants it again";
		}
		return r.Origin switch
		{
			GrudgeOrigin.Killed => "you killed " + text2 + " once" + text4 + " - " + text3 + " lived", 
			GrudgeOrigin.FriendKilled => "you killed " + text + " friend" + text4, 
			GrudgeOrigin.Gunfight => "you shot it out with " + text2 + text4, 
			GrudgeOrigin.Wounded => "you shot " + text2 + text4, 
			GrudgeOrigin.Slashed => "you cut " + text2 + text4, 
			GrudgeOrigin.Beaten => "you beat " + text2 + text4, 
			GrudgeOrigin.KnockedOut => "you knocked " + text2 + " out" + text4, 
			GrudgeOrigin.Robbed => "you robbed " + text2 + text4, 
			GrudgeOrigin.Kidnapped => "you hogtied " + text2 + text4, 
			GrudgeOrigin.WagonStolen => "you stole " + text + " wagon" + text4, 
			GrudgeOrigin.HorseStolen => "you stole " + text + " horse" + text4, 
			GrudgeOrigin.HorseKilled => "you killed " + text + " horse" + text4, 
			GrudgeOrigin.Threatened => "you threatened " + text2 + text4, 
			GrudgeOrigin.Insulted => "you insulted " + text2 + text4, 
			GrudgeOrigin.Greeted => "bad blood since you met" + text4, 
			_ => null, 
		};
	}

	public static void Spawned__orig(NemesisMod m, NemesisRecord rec, int kind, bool attack)
	{
		string lastCard = LastCard;
		LastCard = null;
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
			int num = 0;
			for (int i = 0; i < m._followers.Count; i++)
			{
				Ped ped = m._followers[i];
				if (ped != null && ped.Exists() && !ped.IsDead)
				{
					num++;
				}
			}
			Gang gang = null;
			try
			{
				gang = ((rec.Gang != null) ? Gangs.ById(rec.Gang) : null);
			}
			catch
			{
			}
			string text = ((gang != null && !string.IsNullOrEmpty(gang.Name)) ? gang.Name : null);
			string text2 = ((text != null) ? (text + " coming for you") : (rec.FullName + " is coming for you"));
			string text3 = rec.FullName + ((num > 0) ? (" + " + num + ((num == 1) ? " man" : " men")) : "") + ", " + How(m, kind, lastCard);
			string text4 = Why(m, rec);
			string text5 = ((rec.Gang != null) ? rec.Gang : ("nem|" + (rec.Id ?? rec.FullName)));
			Func<string[], bool> func = Bus();
			bool flag = false;
			if (func != null)
			{
				flag = func(new string[5]
				{
					text5,
					rec.Gang ?? "",
					text2,
					text3,
					text4 ?? ""
				});
			}
			m.GrudgeLog("HEADS-UP " + ((func == null) ? "no Outfit bus - not shown" : (flag ? "sent" : "held (cooldown / off)")) + ": " + text2 + " | " + text3 + " | " + (text4 ?? "(gang reason from Outfit)") + " [kind " + kind + ((lastCard != null) ? (", " + lastCard) : "") + "]");
		}
		catch (Exception ex)
		{
			try
			{
				m.GrudgeLog("HEADS-UP failed: " + ex.Message);
			}
			catch
			{
			}
		}
	}
}
