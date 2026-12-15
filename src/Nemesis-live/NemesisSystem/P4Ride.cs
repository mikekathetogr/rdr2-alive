using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal static partial class P4Ride
{
	internal const string Key = "ride";

	private static readonly Dictionary<string, int> _saidNo = new Dictionary<string, int>();

	private static readonly Dictionary<int, int> _pendingHeldUps = new Dictionary<int, int>();

	private static readonly List<int> _evPed = new List<int>();

	private static readonly List<string> _evKind = new List<string>();

	private static readonly object _lock = new object();

	private static object _subSeen;

	private static int _subAt;

	private static int _joinPed;

	private static string _joinCtx;

	private static string _joinName;

	private static int _joinWait;

	internal const string HeldUpText = "Held up at gunpoint by you";

	private static int HeldUpsLast;

	internal static void AddOption(NemesisMod m, NemesisMod.Convo c)
	{
		NemesisMod.TalkState talk = c.Talk;
		if (talk == null || talk.Picking || talk.Intro || talk.Asking != null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < c.Options.Count; i++)
		{
			if (c.Options[i].Key == "ride")
			{
				return;
			}
			if (c.Options[i].Key == "tbye")
			{
				num = i;
			}
		}
		if (num < 0)
		{
			return;
		}
		NemesisMod.ConvoOption convoOption = new NemesisMod.ConvoOption();
		convoOption.Key = "ride";
		convoOption.Text = "\"Ride with me.\"";
		convoOption.Tag = "Recruit";
		string text = Blocked(m, c);
		if (text != null)
		{
			convoOption.Enabled = false;
			convoOption.Note = text;
		}
		else
		{
			P4RideVerdict p4RideVerdict = Judge(m, c);
			if (P4RideWords.Plain())
			{
				convoOption.Hint = P4RideWords.Hint(p4RideVerdict.Chance);
			}
			else
			{
				convoOption.Hint = "score " + (p4RideVerdict.Base + p4RideVerdict.View) + " +/-" + 15 + " vs " + p4RideVerdict.Need + " - " + p4RideVerdict.Chance + "% chance";
			}
		}
		c.Options.Insert(num, convoOption);
	}

	private static string Blocked(NemesisMod m, NemesisMod.Convo c)
	{
		NemesisMod.TalkState talk = c.Talk;
		if (talk.Female)
		{
			return "the outfit takes men only";
		}
		int num = ((c.Ped != null) ? c.Ped.Handle : 0);
		if (num != 0 && OutfitGang.IsMember(num))
		{
			return "he already rides with you";
		}
		if (_saidNo.TryGetValue(PersonId(talk), out var value) && value == P4Clock.Day())
		{
			return "he said no today - ask again tomorrow";
		}
		if (P4Bus.Join() == null)
		{
			return "needs the Outfit update (JoinCrew)";
		}
		return null;
	}

	private static string PersonId(NemesisMod.TalkState s)
	{
		if (s.Rec != null && s.Rec.Id != null)
		{
			return "nem:" + s.Rec.Id;
		}
		if (s.Acq != null && s.Acq.Id != null)
		{
			return s.Acq.Id;
		}
		return "name:" + (s.Name ?? "?");
	}

	internal static P4RideVerdict Judge(NemesisMod m, NemesisMod.Convo c)
	{
		NemesisMod.TalkState talk = c.Talk;
		Acquaintance acq = talk.Acq;
		NemesisRecord rec = talk.Rec;
		int num = ((c.Ped != null) ? c.Ped.Handle : 0);
		ApplyPending(m, num, acq, rec);
		P4RideInput p4RideInput = new P4RideInput();
		p4RideInput.Name = talk.Name;
		p4RideInput.Temper = ((rec != null && rec.Personality.HasValue) ? rec.Personality.Value.ToString() : acq?.Temper);
		p4RideInput.Like = acq?.Like ?? 0;
		p4RideInput.Fear = rec?.Fear ?? acq?.Fear ?? 0;
		p4RideInput.Grudge = rec?.Hate ?? ((acq != null && !acq.GrudgeSettled) ? acq.Grudge : 0);
		p4RideInput.Known = rec != null || (acq?.Met ?? false);
		p4RideInput.HeldUps = HeldUps(acq, rec);
		List<string> list = rec?.Quirks;
		p4RideInput.Brave = list != null && (list.Contains("brave") || list.Contains("fearless"));
		p4RideInput.RenownKnown = P4Bus.RenownTier(out var tier);
		p4RideInput.RenownTier = tier;
		District currentDistrict = m.CurrentDistrict;
		p4RideInput.Town = talk.Town ?? currentDistrict?.Name;
		int respect = 0;
		p4RideInput.RespectKnown = currentDistrict != null && P4RideRules.RespectFromRows(P4Bus.Rows(), currentDistrict.Key, out respect);
		p4RideInput.Respect = respect;
		string text = rec?.Gang;
		if (!string.IsNullOrEmpty(text))
		{
			p4RideInput.HasGang = true;
			p4RideInput.RivalGang = true;
			p4RideInput.GangId = text;
			Gang gang = Gangs.ById(text);
			p4RideInput.GangName = ((gang != null) ? gang.Name : text);
			p4RideInput.StandingKnown = P4Bus.Standing(text, out var v);
			p4RideInput.Standing = v;
		}
		p4RideInput.Captive = num != 0 && (NemesisHeld.HeldReason(num) != null || P4Bus.OutfitCaptive(num));
		p4RideInput.Roll = P4RideRules.RollFor(PersonId(talk), P4Clock.Day());
		return P4RideRules.Compute(p4RideInput);
	}

	internal static bool Choose(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		if (o == null || o.Key != "ride")
		{
			return false;
		}
		if (!o.Enabled)
		{
			if (o.Note != null)
			{
				m.ShowNotification("Ride with me: " + o.Note + ".");
			}
			return true;
		}
		NemesisMod.TalkState talk = c.Talk;
		P4RideVerdict p4RideVerdict = Judge(m, c);
		string text = talk.Name ?? "He";
		m.GrudgeLog("P4 RIDE " + text + ": " + p4RideVerdict.Full() + (p4RideVerdict.Joins ? " -> JOINS" : " -> refuses"));
		P4Log.Line("RIDE " + text + ": " + p4RideVerdict.Full() + (p4RideVerdict.Joins ? " -> JOINS" : " -> refuses"));
		talk.Asked.Add("ride");
		if (!p4RideVerdict.Joins)
		{
			_saidNo[PersonId(talk)] = P4Clock.Day();
			c.Line = Refusal(talk, p4RideVerdict);
			if (P4RideWords.Plain())
			{
				m.ShowNotification("RIDE WITH ME - " + text + " says no.");
				m.Feed("RIDE " + text + " says no", Theme.Dim);
			}
			else
			{
				m.ShowNotification("RIDE WITH ME - " + text + " says no. " + p4RideVerdict.Result());
				m.Feed("RIDE " + text + " says no: " + p4RideVerdict.Full(), Theme.Dim);
			}
			m.BuildOptions(c);
			c.Sel = 0;
			return true;
		}
		int joinPed = ((c.Ped != null) ? c.Ped.Handle : 0);
		string nemId = ((talk.Rec != null) ? talk.Rec.Id : null);
		string acqId = ((talk.Rec == null && talk.Acq != null) ? talk.Acq.Id : null);
		string faction = ((talk.Rec != null) ? talk.Rec.Gang : null);
		string temper = ((talk.Rec != null && talk.Rec.Personality.HasValue) ? talk.Rec.Personality.Value.ToString() : ((talk.Acq != null) ? talk.Acq.Temper : null));
		_joinPed = joinPed;
		_joinName = text;
		_joinWait = Environment.TickCount + 15000;
		_joinCtx = P4RideRules.JoinContext(nemId, acqId, (talk.Rec != null) ? talk.Rec.FullName : ((talk.Acq != null) ? talk.Acq.FullName : text), temper, faction, talk.Town, p4RideVerdict);
		c.Line = Agree(talk, p4RideVerdict);
		if (P4RideWords.Plain())
		{
			m.ShowNotification("RIDE WITH ME - " + text + " joins you.");
			m.Feed("RIDE " + text + " joins", Theme.Good);
		}
		else
		{
			m.ShowNotification("RIDE WITH ME - " + text + " joins you. " + p4RideVerdict.Result());
			m.Feed("RIDE " + text + " joins: " + p4RideVerdict.Full(), Theme.Good);
		}
		if (talk.Acq != null && talk.Rec == null)
		{
			m.PersonLog(talk.Acq, "Agreed to ride with you");
		}
		if (talk.Rec != null)
		{
			m.History(talk.Rec, "Agreed to ride with you");
		}
		m.Close(c);
		return true;
	}

	private static string Agree(NemesisMod.TalkState s, P4RideVerdict v)
	{
		int num = (int)(P4Text.Fnv(s.Name ?? "") % 3);
		if (v.Score - v.Need >= 20)
		{
			return num switch
			{
				1 => "You don't have to ask twice.", 
				0 => "Hell, I was hoping you'd ask.", 
				_ => "About time somebody did.", 
			};
		}
		return num switch
		{
			1 => "Fine. Don't make me regret it.", 
			0 => "...Alright. I'll ride with you.", 
			_ => "Guess I've got nothing keeping me here.", 
		};
	}

	private static string Refusal(NemesisMod.TalkState s, P4RideVerdict v)
	{
		if (HeldUpsLast > 0)
		{
			return "You stuck a gun in my face. Now you want me riding with you?";
		}
		if (v.Need - v.Score >= 20)
		{
			return "Ride with you? Not a chance.";
		}
		return "Not today. Ask me again some other time.";
	}

	private static int HeldUps(Acquaintance a, NemesisRecord r)
	{
		int num = 0;
		List<HistoryEntry> list = ((r != null) ? r.History : a?.Log);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null && list[i].Text != null && list[i].Text.IndexOf("Held up at gunpoint by you", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num++;
				}
			}
		}
		HeldUpsLast = num;
		return num;
	}

	private static void ApplyPending(NemesisMod m, int h, Acquaintance a, NemesisRecord r)
	{
		if (h == 0 || !_pendingHeldUps.TryGetValue(h, out var value))
		{
			return;
		}
		_pendingHeldUps.Remove(h);
		for (int i = 0; i < value; i++)
		{
			if (r != null)
			{
				m.History(r, "Held up at gunpoint by you (x" + (i + 1) + ")");
			}
			else if (a != null)
			{
				m.PersonLog(a, "Held up at gunpoint by you" + ((i > 0) ? " again" : ""));
			}
		}
	}

	internal static void Tick(NemesisMod m)
	{
		try
		{
			int tickCount = Environment.TickCount;
			if (tickCount - _subAt >= 0)
			{
				_subAt = tickCount + 5000;
				Subscribe();
			}
			if (m._pChat != 0 || (m._convo != null && m._convo.Kind == ConvoKind.Talk))
			{
				P4Bus.PokeRows();
			}
			DrainHostage(m);
			if (_joinPed != 0 && m._convo == null)
			{
				FireJoin(m);
			}
			else if (_joinPed != 0 && tickCount - _joinWait >= 0)
			{
				FireJoin(m);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("ride tick", ex);
		}
	}

	private static void FireJoin(NemesisMod m)
	{
		int joinPed = _joinPed;
		string joinCtx = _joinCtx;
		string joinName = _joinName;
		_joinPed = 0;
		_joinCtx = null;
		Func<int, string, string> func = P4Bus.Join();
		string text = null;
		if (func != null)
		{
			try
			{
				text = func(joinPed, joinCtx);
			}
			catch (Exception ex)
			{
				P4Bus.JoinFailed();
				text = "no|Outfit error: " + ex.Message;
			}
		}
		string text2 = P4RideRules.JoinKind(text);
		string text3 = P4RideRules.JoinMessage(text);
		P4Log.Line("JOINCREW " + joinName + " ped=" + joinPed + " -> " + (text ?? "(no Outfit JoinCrew)"));
		m.GrudgeLog("P4 RIDE JoinCrew " + joinName + " -> " + (text ?? "(missing)"));
		if (text2 == "ok")
		{
			m.ShowNotification(string.IsNullOrEmpty(text3) ? (joinName + " rides with you now.") : text3);
		}
		else if (text2 == "camp")
		{
			m.ShowNotification(string.IsNullOrEmpty(text3) ? (joinName + " heads to camp - your posse is full.") : text3);
		}
		else
		{
			m.ShowNotification("Outfit didn't take " + joinName + (string.IsNullOrEmpty(text3) ? " (Outfit's JoinCrew is missing - needs the Outfit update)." : (": " + text3)));
		}
	}

	private static void Subscribe()
	{
		object obj = null;
		try
		{
			obj = AppDomain.CurrentDomain.GetData("HostageMod.v1.Subscribe");
		}
		catch
		{
		}
		if (obj == null || obj == _subSeen || !(obj is Action<Action<string, int, string>> action))
		{
			return;
		}
		_subSeen = obj;
		try
		{
			action(OnHostage);
			P4Log.Line("hooked HostageMod.v1.Subscribe (hold-ups lower Ride with me)");
		}
		catch (Exception ex)
		{
			P4Log.Err("hostage subscribe", ex);
		}
	}

	internal static void OnHostage(string kind, int ped, string detail)
	{
		if (kind != "captured" || ped == 0 || (detail != "holdup" && detail != "rear_grapple"))
		{
			return;
		}
		lock (_lock)
		{
			if (_evPed.Count < 64)
			{
				_evPed.Add(ped);
				_evKind.Add(detail);
			}
		}
	}

	private static void DrainHostage(NemesisMod m)
	{
		while (true)
		{
			int ped;
			string how;
			lock (_lock)
			{
				if (_evPed.Count == 0)
				{
					break;
				}
				ped = _evPed[0];
				how = _evKind[0];
				_evPed.RemoveAt(0);
				_evKind.RemoveAt(0);
			}
			HeldUp(m, ped, how);
		}
	}

	internal static void HeldUp(NemesisMod m, int ped, string how)
	{
		string text = ((how == "rear_grapple") ? "Held up at gunpoint by you (grabbed from behind)" : "Held up at gunpoint by you");
		if (m._acqOf.TryGetValue(ped, out var value) && value != null)
		{
			try
			{
				m.PersonLog(value, text);
			}
			catch (Exception ex)
			{
				P4Log.Err("held-up log", ex);
				if (value.Log == null)
				{
					value.Log = new List<HistoryEntry>();
				}
				HistoryEntry historyEntry = new HistoryEntry();
				historyEntry.At = DateTime.Now;
				historyEntry.Text = text;
				value.Log.Add(historyEntry);
			}
			try
			{
				m.LikeBy(ped, -15, "you held him up at gunpoint");
			}
			catch (Exception ex2)
			{
				P4Log.Err("held-up like", ex2);
			}
			P4Log.Line("HELDUP " + value.Name + " (" + how + "): like -" + 15 + ", Ride with me -" + 10);
			return;
		}
		NemesisRecord nemesisRecord = m.RecordAt(ped);
		if (nemesisRecord != null)
		{
			m.History(nemesisRecord, text);
			P4Log.Line("HELDUP nemesis " + nemesisRecord.Name + " (" + how + ")");
			return;
		}
		_pendingHeldUps.TryGetValue(ped, out var value2);
		if (_pendingHeldUps.Count > 200)
		{
			_pendingHeldUps.Clear();
		}
		_pendingHeldUps[ped] = value2 + 1;
		P4Log.Line("HELDUP stranger ped " + ped + " (" + how + "): remembered for when you talk to him");
	}
}
