using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal static class P4SentAway
{
	private static Func<string> _bus;

	private static int _busAt;

	private static int _nextRead;

	private static readonly HashSet<string> _done = new HashSet<string>();

	private static int _scanAt;

	private static void Scan(NemesisMod m)
	{
		int tickCount = Environment.TickCount;
		if (_scanAt != 0 && tickCount - _scanAt < 0)
		{
			return;
		}
		_scanAt = tickCount + 60000;
		if (_scanAt == 0)
		{
			_scanAt = 1;
		}
		List<NemesisRecord> roster = m.Roster;
		if (roster == null)
		{
			return;
		}
		for (int i = 0; i < roster.Count; i++)
		{
			NemesisRecord nemesisRecord = roster[i];
			if (nemesisRecord == null || nemesisRecord.History == null)
			{
				continue;
			}
			for (int num = nemesisRecord.History.Count - 1; num >= 0; num--)
			{
				HistoryEntry historyEntry = nemesisRecord.History[num];
				if (historyEntry != null && historyEntry.Text != null && historyEntry.Text.IndexOf("[ex:", StringComparison.Ordinal) >= 0)
				{
					P4SentAwayRules.SetSummary(nemesisRecord.Id, P4SentAwayRules.AngryLine(historyEntry.Text));
					break;
				}
			}
		}
	}

	internal static void Tick(NemesisMod m)
	{
		try
		{
			Scan(m);
		}
		catch (Exception ex)
		{
			P4Log.Err("sentaway scan", ex);
		}
		int tickCount = Environment.TickCount;
		if (_nextRead != 0 && tickCount - _nextRead < 0)
		{
			return;
		}
		_nextRead = tickCount + 10000;
		if (_nextRead == 0)
		{
			_nextRead = 1;
		}
		if (_bus == null)
		{
			if (_busAt != 0 && tickCount - _busAt < 0)
			{
				return;
			}
			_busAt = tickCount + 30000;
			try
			{
				_bus = AppDomain.CurrentDomain.GetData("OutfitMod.v1.SentAway") as Func<string>;
			}
			catch
			{
			}
			if (_bus == null)
			{
				return;
			}
			P4Log.Line("SENTAWAY bus found (OutfitMod.v1.SentAway)");
		}
		string text;
		try
		{
			text = _bus();
		}
		catch (Exception ex2)
		{
			_bus = null;
			P4Log.Err("sentaway bus", ex2);
			return;
		}
		List<P4ExMember> list = P4SentAwayRules.Parse(text);
		for (int i = 0; i < list.Count; i++)
		{
			P4ExMember p4ExMember = list[i];
			if (!_done.Contains(p4ExMember.Id))
			{
				_done.Add(p4ExMember.Id);
				try
				{
					Apply(m, p4ExMember);
				}
				catch (Exception ex3)
				{
					P4Log.Err("sentaway " + p4ExMember.Name, ex3);
				}
			}
		}
	}

	internal static void Apply(NemesisMod m, P4ExMember x)
	{
		string text = P4SentAwayRules.Marker(x.Id);
		NemesisRecord nemesisRecord = null;
		if (!string.IsNullOrEmpty(x.NemId))
		{
			nemesisRecord = m.FindRecord(x.NemId);
		}
		if (nemesisRecord != null && (!nemesisRecord.IsAlive || nemesisRecord.PresumedDead))
		{
			nemesisRecord = null;
		}
		if (nemesisRecord == null && !string.IsNullOrEmpty(x.AcqId))
		{
			List<NemesisRecord> roster = m.Roster;
			int num = 0;
			while (roster != null && num < roster.Count)
			{
				if (roster[num] != null && roster[num].FormerAcqId == x.AcqId && roster[num].IsAlive && !roster[num].PresumedDead)
				{
					nemesisRecord = roster[num];
					break;
				}
				num++;
			}
		}
		if (nemesisRecord != null && P4SentAwayRules.HasMarker(nemesisRecord.History, text))
		{
			return;
		}
		Acquaintance acquaintance = null;
		if (nemesisRecord == null && !string.IsNullOrEmpty(x.AcqId))
		{
			List<Acquaintance> people = m.People;
			int num2 = 0;
			while (people != null && num2 < people.Count)
			{
				if (people[num2] != null && people[num2].Id == x.AcqId)
				{
					acquaintance = people[num2];
					break;
				}
				num2++;
			}
			if (acquaintance != null && P4SentAwayRules.HasMarker(acquaintance.Log, text))
			{
				return;
			}
			if (acquaintance != null && acquaintance.Dead)
			{
				acquaintance = null;
			}
		}
		int num3 = P4SentAwayRules.HateFor(x);
		string text2 = P4SentAwayRules.HistoryLine(x) + " " + text;
		if (nemesisRecord != null)
		{
			if (x.Salty)
			{
				int feltHate = nemesisRecord.FeltHate;
				nemesisRecord.Hate = Math.Max(feltHate, num3);
				P4SentAwayRules.SetSummary(nemesisRecord.Id, angry: true);
				Grudge(m, nemesisRecord);
				m.History(nemesisRecord, text2, Theme.Blood);
				m.SaveRoster();
				Say(m, x, "nemesis " + nemesisRecord.Name + " (" + nemesisRecord.Id + ") hate " + feltHate + " -> " + nemesisRecord.FeltHate + ", goal Avenge");
			}
			else
			{
				P4SentAwayRules.SetSummary(nemesisRecord.Id, angry: false);
				m.History(nemesisRecord, text2);
				m.SaveRoster();
				Say(m, x, "nemesis " + nemesisRecord.Name + " (" + nemesisRecord.Id + ") left on good terms - no grudge");
			}
		}
		else if (acquaintance != null)
		{
			if (!x.Salty)
			{
				acquaintance.Note = "Left your outfit on good terms";
				m.PersonLog(acquaintance, text2);
				m._peopleDirty = true;
				Say(m, x, "acquaintance " + acquaintance.Name + " left on good terms - no grudge");
				return;
			}
			NemesisRecord nemesisRecord2 = Promote(m, acquaintance, x, num3, text2);
			Say(m, x, "acquaintance " + acquaintance.Name + " -> nemesis " + nemesisRecord2.Name + " (" + nemesisRecord2.Id + ") hate " + nemesisRecord2.FeltHate + ", goal Avenge");
		}
		else
		{
			Say(m, x, "Nemesis has no record of him (nem=" + (x.NemId ?? "-") + " acq=" + (x.AcqId ?? "-") + ") - nothing to do");
		}
	}

	private static void Grudge(NemesisMod m, NemesisRecord r)
	{
		long since = 0L;
		try
		{
			since = P4Clock.Min(m);
		}
		catch
		{
		}
		Goal goal = new Goal();
		goal.Type = "Avenge";
		goal.Target = "you";
		goal.Text = "get even for being thrown out of your gang";
		goal.Since = since;
		Mind.SetGoal(r, goal);
		r.LastCameAt = 0L;
		try
		{
			m.Remember(r, "Grudge", 80, "you threw him out of your gang");
		}
		catch (Exception ex)
		{
			P4Log.Err("sentaway remember", ex);
		}
	}

	private static NemesisRecord Promote(NemesisMod m, Acquaintance a, P4ExMember x, int hate, string line)
	{
		NemesisRecord from = m.PersonRecord(a);
		NemesisRecord nemesisRecord = m.NewRecord(a.Model, a.Town);
		nemesisRecord.Gang = null;
		nemesisRecord.Name = a.Name;
		nemesisRecord.Title = a.Title ?? "";
		if (Enum.TryParse<Personality>(a.Temper ?? "", out var result))
		{
			nemesisRecord.Personality = result;
		}
		NemesisMod.CopyTraits(from, nemesisRecord);
		nemesisRecord.KinId = null;
		nemesisRecord.KinRelation = null;
		nemesisRecord.FriendIds = new List<string>();
		nemesisRecord.Origin = GrudgeOrigin.Insulted;
		nemesisRecord.KillLocation = a.Town;
		nemesisRecord.TimesKilledPlayer = 0;
		nemesisRecord.FormerAcqId = a.Id;
		nemesisRecord.Hate = hate;
		P4SentAwayRules.SetSummary(nemesisRecord.Id, angry: true);
		Grudge(m, nemesisRecord);
		m.History(nemesisRecord, line, Theme.Blood);
		nemesisRecord.Touch();
		m.Roster.Add(nemesisRecord);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Acquaintance> item in m._acqOf)
		{
			if (item.Value == a)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m._acqOf.Remove(list[i]);
		}
		m.People.Remove(a);
		m._peopleDirty = true;
		m.SaveRoster();
		return nemesisRecord;
	}

	private static void Say(NemesisMod m, P4ExMember x, string what)
	{
		string text = "SENTAWAY " + x.Name + " grudge " + x.Grudge + (x.Salty ? " (left angry)" : "") + ": " + what;
		P4Log.Line(text);
		m.GrudgeLog("P4 " + text);
		if (x.Salty)
		{
			m.Feed("EX-MEMBER " + x.Name + " left your gang angry (grudge " + x.Grudge + ") - he may come back for you", Theme.Blood);
		}
	}
}
