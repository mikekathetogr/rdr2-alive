using System.Collections.Generic;

namespace Honor.Core;

public sealed class CombatTally
{
	private sealed class Rec
	{
		public int LastHit;

		public int FightStart;

		public int FightId;

		public int FightSignals;

		public bool Subdued;

		public bool SummaryPending;
	}

	public int Hit;

	public int Hostage;

	public int Subdued;

	public int Killed;

	public int KilledCrew;

	public int FightGapMs = 30000;

	private readonly Dictionary<int, Rec> _r = new Dictionary<int, Rec>();

	private readonly HashSet<int> _captive = new HashSet<int>();

	private readonly HashSet<int> _dead = new HashSet<int>();

	public bool NoteHit(int now, int ped, out int fightId)
	{
		fightId = 0;
		if (ped == 0)
		{
			return false;
		}
		if (!_r.TryGetValue(ped, out var value))
		{
			value = new Rec();
			_r[ped] = value;
		}
		int num;
		if (value.FightId != 0)
		{
			num = ((now - value.LastHit > FightGapMs) ? 1 : 0);
			if (num == 0)
			{
				goto IL_007a;
			}
		}
		else
		{
			num = 1;
		}
		value.FightId++;
		value.FightStart = now;
		value.FightSignals = 0;
		value.SummaryPending = true;
		Hit++;
		goto IL_007a;
		IL_007a:
		value.LastHit = now;
		value.FightSignals++;
		fightId = value.FightId;
		if (_r.Count > 400)
		{
			Prune(now);
		}
		return (byte)num != 0;
	}

	public bool Knows(int ped)
	{
		if (_r.TryGetValue(ped, out var value))
		{
			return value.FightId > 0;
		}
		return false;
	}

	public bool HitRecently(int now, int ped)
	{
		if (_r.TryGetValue(ped, out var value) && value.FightId > 0)
		{
			return now - value.LastHit <= FightGapMs;
		}
		return false;
	}

	public bool NoteSubdued(int now, int ped)
	{
		if (!_r.TryGetValue(ped, out var value) || value.FightId == 0 || value.Subdued)
		{
			return false;
		}
		if (now - value.LastHit > FightGapMs)
		{
			return false;
		}
		value.Subdued = true;
		Subdued++;
		return true;
	}

	public bool NoteCaptured(int ped)
	{
		if (ped == 0 || !_captive.Add(ped))
		{
			return false;
		}
		Hostage++;
		return true;
	}

	public void NoteCaptureEnded(int ped)
	{
		_captive.Remove(ped);
	}

	public bool NoteKilled(int ped, bool byYou, bool byCrew)
	{
		if (ped == 0 || (!byYou && !byCrew))
		{
			return false;
		}
		if (!_dead.Add(ped))
		{
			return false;
		}
		if (byYou)
		{
			Killed++;
		}
		else
		{
			KilledCrew++;
		}
		if (_dead.Count > 400)
		{
			_dead.Clear();
		}
		return true;
	}

	public bool IsCounted(int ped)
	{
		return _dead.Contains(ped);
	}

	public List<string> Sweep(int now, ICollection<int> deadNow)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, Rec> item in _r)
		{
			Rec value = item.Value;
			if (value.SummaryPending && (now - value.LastHit > FightGapMs || (deadNow != null && deadNow.Contains(item.Key))))
			{
				value.SummaryPending = false;
				list.Add("[HITS] ped " + item.Key + " fight #" + value.FightId + " over: " + value.FightSignals + " hit signal(s) in " + (value.LastHit - value.FightStart) / 1000 + " s" + (value.Subdued ? ", subdued" : ""));
			}
		}
		return list;
	}

	private void Prune(int now)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Rec> item in _r)
		{
			if (!item.Value.SummaryPending && now - item.Value.LastHit > FightGapMs * 4)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			_r.Remove(item2);
		}
	}

	public string Line()
	{
		return "hit=" + Hit + " hostage=" + Hostage + " subdued=" + Subdued + " killed=" + Killed + " (crew killed " + KilledCrew + ")";
	}

	public static bool IsKnockOutState(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		string text = s.ToLowerInvariant();
		if (!text.StartsWith("unconscious"))
		{
			return false;
		}
		if (text.Contains("looks dead") || text.Contains("blood loss"))
		{
			return false;
		}
		if (!text.Contains("knocked out"))
		{
			return text.Contains("coming to");
		}
		return true;
	}

	public static bool IsCaptureStart(string kind)
	{
		string text = (kind ?? "").ToLowerInvariant();
		if (!(text == "captured"))
		{
			return text == "recaptured";
		}
		return true;
	}

	public static bool IsCaptureEnd(string kind)
	{
		string text = (kind ?? "").ToLowerInvariant();
		switch (text)
		{
		default:
			return text == "died";
		case "released":
		case "letgo":
		case "lapsed":
		case "escaped":
		case "executed":
			return true;
		}
	}
}
