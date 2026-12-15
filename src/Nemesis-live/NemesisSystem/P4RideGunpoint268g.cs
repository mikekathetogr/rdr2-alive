using System;
using System.Collections.Generic;

namespace NemesisSystem;

// 2.68g (Mike 21:40 "can i ask him to ride with me while i hold him up"): the gunpoint / questioning menu now has
// "Ride with me." too, just above "Let him go.". Same odds as the talk menu (P4RideRules), with two gunpoint facts added:
// how scared he is right now counts as fear (fear helps), and you are holding him (captive -10). Says no -> he won't be
// asked again today. Says yes -> questioning ends and Outfit takes him into the posse (Outfit releases the hold-up).
// Kill switch: none needed beyond Nemesis [P4] ride rules; the row only shows when Outfit's JoinCrew is up.
internal static partial class P4Ride
{
	private static string PersonIdIt(NemesisMod.Interrogation it)
	{
		if (it.Rec != null && it.Rec.Id != null)
		{
			return "nem:" + it.Rec.Id;
		}
		return "ped:" + ((it.Ped != null) ? it.Ped.Handle : 0);
	}

	internal static void AddInterroOption268g(NemesisMod m, NemesisMod.Convo c)
	{
		NemesisMod.Interrogation it = c?.It;
		if (it == null || it.Ped == null || !it.Ped.Exists() || it.Ped.IsDead)
		{
			return;
		}
		int at = -1;
		for (int i = 0; i < c.Options.Count; i++)
		{
			if (c.Options[i].Key == "iride")
			{
				return;
			}
			if (c.Options[i].Key == "irelease")
			{
				at = i;
			}
		}
		if (at < 0)
		{
			at = c.Options.Count;
		}
		NemesisMod.ConvoOption o = new NemesisMod.ConvoOption();
		o.Key = "iride";
		o.Text = "\"Ride with me.\"";
		o.Tag = "Recruit";
		string blocked = BlockedIt(it);
		if (blocked != null)
		{
			o.Enabled = false;
			o.Note = blocked;
		}
		else
		{
			P4RideVerdict v = JudgeIt(m, it);
			o.Hint = P4RideWords.Plain() ? P4RideWords.Hint(v.Chance) : ("score " + (v.Base + v.View) + " vs " + v.Need + " - " + v.Chance + "% chance");
		}
		c.Options.Insert(at, o);
	}

	private static string BlockedIt(NemesisMod.Interrogation it)
	{
		try
		{
			if (Models.Female((uint)it.Ped.Model.Hash))
			{
				return "the outfit takes men only";
			}
		}
		catch
		{
		}
		if (OutfitGang.IsMember(it.Ped.Handle))
		{
			return "he already rides with you";
		}
		if (_saidNo.TryGetValue(PersonIdIt(it), out var day) && day == P4Clock.Day())
		{
			return "he said no today - ask again tomorrow";
		}
		if (P4Bus.Join() == null)
		{
			return "needs the Outfit update (JoinCrew)";
		}
		return null;
	}

	private static P4RideVerdict JudgeIt(NemesisMod m, NemesisMod.Interrogation it)
	{
		NemesisRecord rec = it.Rec;
		int h = it.Ped.Handle;
		ApplyPending(m, h, null, rec);
		P4RideInput i = new P4RideInput();
		i.Name = rec?.Name ?? "He";
		i.Temper = (rec != null && rec.Personality.HasValue) ? rec.Personality.Value.ToString() : (it.Temper.HasValue ? it.Temper.Value.ToString() : null);
		i.Like = 0;
		i.Fear = Math.Max(rec?.Fear ?? 0, (int)Math.Min(100f, it.Terror));
		i.Grudge = rec?.Hate ?? 0;
		i.Known = rec != null;
		i.HeldUps = HeldUps(null, rec);
		List<string> q = rec?.Quirks;
		i.Brave = q != null && (q.Contains("brave") || q.Contains("fearless"));
		i.RenownKnown = P4Bus.RenownTier(out var tier);
		i.RenownTier = tier;
		District d = m.CurrentDistrict;
		i.Town = d?.Name;
		int respect = 0;
		i.RespectKnown = d != null && P4RideRules.RespectFromRows(P4Bus.Rows(), d.Key, out respect);
		i.Respect = respect;
		string g = rec?.Gang;
		if (!string.IsNullOrEmpty(g))
		{
			i.HasGang = true;
			i.RivalGang = true;
			i.GangId = g;
			Gang gang = Gangs.ById(g);
			i.GangName = (gang != null) ? gang.Name : g;
			i.StandingKnown = P4Bus.Standing(g, out var st);
			i.Standing = st;
		}
		i.Captive = true;
		i.Roll = P4RideRules.RollFor(PersonIdIt(it), P4Clock.Day());
		return P4RideRules.Compute(i);
	}

	internal static bool ChooseInterro268g(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		if (o == null || o.Key != "iride")
		{
			return false;
		}
		NemesisMod.Interrogation it = c?.It;
		if (it == null || it.Ped == null || !it.Ped.Exists())
		{
			return true;
		}
		if (!o.Enabled)
		{
			if (o.Note != null)
			{
				m.ShowNotification("Ride with me: " + o.Note + ".");
			}
			return true;
		}
		NemesisRecord rec = it.Rec;
		string name = rec?.Name ?? "He";
		P4RideVerdict v = JudgeIt(m, it);
		m.GrudgeLog("P4 RIDE (gunpoint) " + name + ": " + v.Full() + (v.Joins ? " -> JOINS" : " -> refuses"));
		P4Log.Line("RIDE gunpoint " + name + ": " + v.Full() + (v.Joins ? " -> JOINS" : " -> refuses"));
		if (!v.Joins)
		{
			_saidNo[PersonIdIt(it)] = P4Clock.Day();
			c.Line = (v.Need - v.Score >= 20) ? "With a gun in my face? Go to hell." : "...Not like this. Not today.";
			m.ShowNotification("RIDE WITH ME - " + name + " says no.");
			m.Feed("RIDE " + name + " says no (at gunpoint)", Theme.Dim);
			m.BuildOptions(c);
			return true;
		}
		string temper = (rec != null && rec.Personality.HasValue) ? rec.Personality.Value.ToString() : (it.Temper.HasValue ? it.Temper.Value.ToString() : null);
		_joinPed = it.Ped.Handle;
		_joinName = name;
		_joinWait = Environment.TickCount + 15000;
		_joinCtx = P4RideRules.JoinContext(rec?.Id, null, (rec != null) ? rec.FullName : name, temper, rec?.Gang, m.CurrentDistrict?.Name, v);
		c.Line = (v.Score - v.Need >= 20) ? "Hell... I'd rather ride with you than against you." : "...Alright. Put that thing away. I'll ride.";
		m.ShowNotification("RIDE WITH ME - " + name + " joins you.");
		m.Feed("RIDE " + name + " joins (at gunpoint)", Theme.Good);
		if (rec != null)
		{
			m.History(rec, "Agreed to ride with you (at gunpoint)");
		}
		m.Close(c);
		return true;
	}
}