using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TestBench;

public static class SubdueTestCore
{
	public sealed class Sample
	{
		public int T;

		public int Hp = -1;

		public bool Alive = true;

		public bool Held;

		public bool Bound;

		public bool Hogtied;

		public bool BeingHogtied;

		public bool RiderAlive = true;

		public bool RiderGun;

		public bool TargetGun;

		public bool DamagedByRider;

		public bool RiderNear;
	}

	public sealed class Tracker
	{
		public bool Started;

		public bool Died;

		public bool DiedBeforeStart;

		public bool TiedDuringBeating;

		public bool RiderGunWhileBeating;

		public bool HandsUpSeen;

		public string EndReason;

		public int EndBlows = -1;

		public int EndT = -1;

		public int StartT = -1;

		public int GaveUpAt = -1;

		public int DiedAt = -1;

		public int TiedT = -1;

		public int FistHits;

		public int DropsTotal;

		public int DropsAfterGrace;

		public int DropAfterHp;

		public int DropAfterT = -1;

		public string GaveUpKind = "";

		private int _prevHp = -1;

		private int _prevT = -1;

		private int _gunMs;

		private bool _prevHandsUp;

		public bool Active
		{
			get
			{
				if (Started)
				{
					return EndReason == null;
				}
				return false;
			}
		}

		public bool Violation
		{
			get
			{
				if (!TiedDuringBeating && !RiderGunWhileBeating)
				{
					return DropsAfterGrace > 0;
				}
				return true;
			}
		}

		public string Level
		{
			get
			{
				if (!Violation)
				{
					if (!Started || EndReason == null)
					{
						return "INFO";
					}
					return "PASS";
				}
				return "FAIL";
			}
		}

		public void NoteLog(int t, bool started, string endReason, int endBlows)
		{
			if (started && !Started)
			{
				Started = true;
				StartT = t;
			}
			if (endReason != null && EndReason == null)
			{
				EndReason = endReason;
				EndBlows = endBlows;
				EndT = t;
			}
		}

		public void Feed(Sample s)
		{
			int num = ((_prevT >= 0) ? Math.Max(0, s.T - _prevT) : 0);
			if (!s.Alive)
			{
				if (!Died)
				{
					Died = true;
					DiedAt = s.T;
					DiedBeforeStart = !Started;
				}
				_prevT = s.T;
				return;
			}
			bool flag = s.Bound || s.Hogtied || s.BeingHogtied;
			bool flag2 = s.Held && !flag;
			bool flag3 = s.Held || flag;
			if (_prevHp >= 0 && s.Hp >= 0 && s.Hp < _prevHp)
			{
				DropsTotal++;
				if (GaveUpAt >= 0 && s.T - GaveUpAt > 1000 && s.DamagedByRider && s.RiderNear && _prevHp - s.Hp >= 2)
				{
					DropsAfterGrace++;
					if (DropAfterT < 0)
					{
						DropAfterT = s.T;
						DropAfterHp = _prevHp - s.Hp;
					}
				}
				else if (GaveUpAt < 0 && s.DamagedByRider && !s.RiderGun)
				{
					FistHits++;
				}
			}
			if (s.Hp >= 0)
			{
				_prevHp = s.Hp;
			}
			if (flag3 && GaveUpAt < 0)
			{
				GaveUpAt = s.T;
				GaveUpKind = ((!flag) ? "hands up" : ((_prevHandsUp || flag2) ? "hands up then tied" : "tied"));
			}
			if (flag && TiedT < 0)
			{
				TiedT = s.T;
			}
			if (flag && Active && !HandsUpSeen && !_prevHandsUp && !flag2)
			{
				TiedDuringBeating = true;
			}
			if (flag2)
			{
				HandsUpSeen = true;
			}
			_prevHandsUp = flag2;
			if (Active && s.RiderAlive && s.RiderGun && !s.TargetGun && !flag3)
			{
				_gunMs += num;
				if (_gunMs >= 1500)
				{
					RiderGunWhileBeating = true;
				}
			}
			else
			{
				_gunMs = 0;
			}
			_prevT = s.T;
		}

		public bool ShouldConclude(int t)
		{
			if (t < 52000 && (EndReason == null || t < EndT + 6000))
			{
				if (Died)
				{
					return t >= DiedAt + 2000;
				}
				return false;
			}
			return true;
		}

		public string Line(int t)
		{
			string level = Level;
			string text = ((EndReason != null) ? ("\"" + EndReason + "\"" + ((EndBlows >= 0) ? (" (Outfit counted " + EndBlows + " blows)") : "")) : "none");
			string text2 = "started=" + (Started ? "yes" : "no") + " fistHits=" + FistHits + " end=" + text + " gaveUp=" + ((GaveUpAt >= 0) ? GaveUpKind : "no") + " tiedBeforeGaveUp=" + (TiedDuringBeating ? "YES" : "no") + " punchedOrShotAfterGaveUp=" + ((DropsAfterGrace > 0) ? ("YES (-" + DropAfterHp + " hp at " + DropAfterT / 1000 + " s)") : "no") + " riderGunOnUnarmedMan=" + (RiderGunWhileBeating ? "YES" : "no");
			if (level == "FAIL")
			{
				return "[SUBDUE-TEST] FAIL " + text2 + " | " + string.Join("; ", Reasons());
			}
			if (level == "PASS")
			{
				return "[SUBDUE-TEST] PASS " + text2;
			}
			return "[SUBDUE-TEST] INFO " + text2 + " | " + WhyNot();
		}

		public string[] Reasons()
		{
			List<string> list = new List<string>();
			if (TiedDuringBeating)
			{
				list.Add("he was tied (t=" + TiedT / 1000 + " s) during the beating without ever being seen with his hands up");
			}
			if (DropsAfterGrace > 0)
			{
				list.Add("he lost " + DropAfterHp + " hp " + 1 + "+ s after giving up with your rider next to him (bleeding can also do this: check Outfit.log [SUBDUE] end line)");
			}
			if (RiderGunWhileBeating)
			{
				list.Add("your rider had a gun in hand for " + 1.5 + "+ s while beating an unarmed man");
			}
			return list.ToArray();
		}

		public string WhyNot()
		{
			if (Died && DiedBeforeStart)
			{
				return "he died before any beating started (shot by the crew first? Outfit.log has no [SUBDUE] start line for him)";
			}
			if (!Started && EndReason != null)
			{
				return "Outfit refused to start: \"" + EndReason + "\"";
			}
			if (!Started)
			{
				return "no [SUBDUE] start line for him in " + 52 + " s: he may not have attacked you (needs a hit or melee), the crew man may have shot first, hold fire / fists-only mode / hostage room may block it, or no free crew man was in range";
			}
			if (EndReason == null)
			{
				return "the beating started but Outfit logged no end within the window (still running, or the line was missed)";
			}
			return "";
		}
	}

	public const string Tag = "[SUBDUE-TEST]";

	public const string MinOutfit = "0.7.382.0";

	public const int RunMs = 52000;

	public const int PollMs = 250;

	public const int LogPollMs = 1000;

	public const int GraceMs = 1000;

	public const int SettleMs = 6000;

	public const int GunMs = 1500;

	public const int MinDropHp = 2;

	public const int LogTailBytes = 400000;

	public const float RiderNearM = 3.5f;

	private static readonly Regex EndRx = new Regex("\\[SUBDUE\\] end (.+?) -> ped (\\d+): (.+?) \\((\\d+) blows, ([0-9.]+) s\\)", RegexOptions.Compiled);

	public static bool VersionOk(string live)
	{
		return PatchCheckCore.VersionAtLeast(live, "0.7.382.0");
	}

	public static string NeedText(string live)
	{
		return "INFO: needs Outfit 0.7.382 or newer (live Outfit is " + (string.IsNullOrEmpty(live) ? "not running" : live) + "). That build is not installed yet - the Subdue hook is part of it. Nothing was spawned and nothing is wrong with what is installed.";
	}

	public static string OffText()
	{
		return "INFO: Outfit 0.7.382 is running but [Posse] SubdueAttackers=false, so it behaves like 0.7.381. Nothing was spawned. Set it true (default) to test.";
	}

	public static bool ParseStart(string line, int ped)
	{
		if (line != null && line.IndexOf("[SUBDUE] ", StringComparison.Ordinal) >= 0)
		{
			return line.IndexOf(" goes at ped " + ped + " with fists", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	public static bool ParseEnd(string line, int ped, out string reason, out int blows)
	{
		reason = null;
		blows = -1;
		if (line == null)
		{
			return false;
		}
		Match match = EndRx.Match(line);
		if (!match.Success || match.Groups[2].Value != ped.ToString())
		{
			return false;
		}
		reason = match.Groups[3].Value;
		blows = int.Parse(match.Groups[4].Value);
		return true;
	}

	public static bool IsGiveUpReason(string r)
	{
		if (!(r == "hands up") && !(r == "hogtied"))
		{
			return r == "Hostage holds him";
		}
		return true;
	}
}
