using System;
using System.Collections.Generic;
using System.IO;
using RDR2;
using RDR2.Native;

public static class KatHold
{
	public const int Rev = 1;

	public const string Version = "kathold 1.1 (hub P3 resume)";

	private const string TableKey = "KATHETO.Hold.v1";

	private const string BeatKey = "KATHETO.Hold.v1.Beat";

	private const string RevKey = "KATHETO.Hold.v1.Rev";

	public const int MHostage = 1;

	public const int MWounds = 2;

	public const int MOutfit = 3;

	public const int MDowned = 4;

	public const int MNeeds = 5;

	public const int MNemesis = 6;

	public const int IRestraint = 1;

	public const int IIncapacitated = 2;

	public const int ICare = 3;

	public const int ICommand = 4;

	public const int IDowned = 5;

	public const int IHealer = 6;

	public const int IWatch = 7;

	public const int Active = 1;

	public const int Suspended = 2;

	public const int Story = -1;

	public const int Gone = -2;

	public const int Tomb = -3;

	public const int Off = -4;

	public static bool Enabled = true;

	public static int LeaseMs = 1500;

	public static int HeartbeatStaleMs = 1000;

	public static int TombstoneMs = 4000;

	public static int SweepEveryMs = 250;

	public static int LogEveryMs = 3000;

	public static int PrioDowned = 75;

	public static int PrioIncapacitated = 70;

	public static int PrioRestraint = 60;

	public static int PrioCare = 45;

	public static int PrioCommand = 40;

	public static int PrioHealer = 45;

	public static bool CareIsOverlay = true;

	public static bool NeverTouchStory = true;

	public static bool StoryOnlyInMission = true;

	public static bool Resume = true;

	public static bool ResumeOnOverlayEnd = true;

	public static bool ResumeOnPlayerUp = true;

	public static int ResumeCooldownMs = 1500;

	public static int ResumeWindowMs = 6000;

	public static int Mod;

	public static string ModName = "?";

	private static Action<string> _log;

	private static bool _revOk = true;

	private static int _lastSweep;

	private static int _lastPlayer;

	private static int _lastGt;

	private static readonly Dictionary<string, int> _logAt = new Dictionary<string, int>();

	private static readonly Dictionary<int, HashSet<int>> _synced = new Dictionary<int, HashSet<int>>();

	private static readonly Dictionary<long, int[]> _rs = new Dictionary<long, int[]>();

	private static readonly List<int[]> _rq = new List<int[]>();

	private static readonly Dictionary<int, int> _rLast = new Dictionary<int, int>();

	private static Action<int, int, int, int> _onResume;

	private static bool _wasDown;

	private static readonly HashSet<int> _watched = new HashSet<int>();

	private static Dictionary<int, List<int[]>> T()
	{
		lock (typeof(AppDomain))
		{
			Dictionary<int, List<int[]>> d = AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1") as Dictionary<int, List<int[]>>;
			if (d == null)
			{
				d = new Dictionary<int, List<int[]>>();
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1", d);
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1.Rev", new int[1] { 1 });
			}
			return d;
		}
	}

	private static Dictionary<int, int> Beats()
	{
		lock (typeof(AppDomain))
		{
			Dictionary<int, int> d = AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1.Beat") as Dictionary<int, int>;
			if (d == null)
			{
				d = new Dictionary<int, int>();
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1.Beat", d);
			}
			return d;
		}
	}

	private static int Now()
	{
		try
		{
			return Game.GameTime;
		}
		catch
		{
			return Environment.TickCount;
		}
	}

	private static uint Age(int now, int then)
	{
		return (uint)(now - then);
	}

	private static bool On()
	{
		if (Enabled && _revOk)
		{
			return Mod != 0;
		}
		return false;
	}

	public static string ModLabel(int m)
	{
		return m switch
		{
			1 => "Hostage", 
			2 => "Wounds", 
			3 => "Outfit", 
			4 => "Downed", 
			5 => "Needs", 
			6 => "Nemesis", 
			_ => "mod" + m, 
		};
	}

	public static string IntentLabel(int i)
	{
		return i switch
		{
			1 => "holding him", 
			2 => "out cold / can't stand", 
			3 => "being treated", 
			4 => "gang order", 
			5 => "you are down", 
			6 => "treating someone", 
			7 => "my man", 
			_ => "intent" + i, 
		};
	}

	public static int PrioOf(int intent)
	{
		return intent switch
		{
			5 => PrioDowned, 
			2 => PrioIncapacitated, 
			1 => PrioRestraint, 
			3 => PrioCare, 
			4 => PrioCommand, 
			6 => PrioHealer, 
			_ => 0, 
		};
	}

	private static bool IsOverlay(int intent)
	{
		if (intent == 3)
		{
			return CareIsOverlay;
		}
		return false;
	}

	private static void Say(string key, string s)
	{
		try
		{
			if (_log == null)
			{
				return;
			}
			int now = Now();
			if (key == null || !_logAt.TryGetValue(key, out var at) || Age(now, at) >= (uint)LogEveryMs)
			{
				if (key != null)
				{
					_logAt[key] = now;
				}
				_log("[hold " + ModName + "] " + s);
			}
		}
		catch
		{
		}
	}

	private static bool Exists(int e)
	{
		try
		{
			return e != 0 && Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	private static bool Dead(int e)
	{
		try
		{
			return Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	private static int Model(int e)
	{
		try
		{
			return (int)Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0;
		}
	}

	private static bool Mission(int e)
	{
		try
		{
			return Function.Call<bool>(1405563946256350161uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	private static bool OurScript(int e)
	{
		try
		{
			return Function.Call<bool>(7073775680682537778uL, new InputArgument[2] { e, false });
		}
		catch
		{
			return true;
		}
	}

	private static int Player()
	{
		try
		{
			return Function.Call<int>(676232123644776160uL, Array.Empty<InputArgument>());
		}
		catch
		{
			return 0;
		}
	}

	public static bool IsStory(int ped)
	{
		if (!NeverTouchStory || ped == 0)
		{
			return false;
		}
		try
		{
			if (ped == Player() || !Mission(ped) || OurScript(ped))
			{
				return false;
			}
			if (!StoryOnlyInMission)
			{
				return true;
			}
			bool i = false;
			try
			{
				i = Game.IsMissionActive;
			}
			catch
			{
			}
			return i;
		}
		catch
		{
			return false;
		}
	}

	public static void LoadIni(string path, int mod, string name, Action<string> log)
	{
		Mod = mod;
		ModName = name;
		_log = log;
		try
		{
			_revOk = !(AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1.Rev") is int[] rv) || rv.Length == 0 || rv[0] == 1;
			if (path != null && File.Exists(path))
			{
				bool inSec = false;
				string[] array = File.ReadAllLines(path);
				for (int l = 0; l < array.Length; l++)
				{
					string j = array[l].Trim();
					int sc = j.IndexOf(';');
					if (sc >= 0)
					{
						j = j.Substring(0, sc).Trim();
					}
					if (j.Length == 0)
					{
						continue;
					}
					if (j.StartsWith("["))
					{
						inSec = string.Equals(j, "[Hold]", StringComparison.OrdinalIgnoreCase);
					}
					else
					{
						if (!inSec)
						{
							continue;
						}
						int eq = j.IndexOf('=');
						if (eq <= 0)
						{
							continue;
						}
						string i = j.Substring(0, eq).Trim().ToLowerInvariant();
						string v = j.Substring(eq + 1).Trim();
						bool b = v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1";
						int k;
						bool ok = int.TryParse(v, out k);
						switch (i)
						{
						case "enabled":
							Enabled = b;
							continue;
						case "careisoverlay":
							CareIsOverlay = b;
							continue;
						case "nevertouchstory":
							NeverTouchStory = b;
							continue;
						case "storyonlyinmission":
							StoryOnlyInMission = b;
							continue;
						case "resume":
							Resume = b;
							continue;
						case "resumeonoverlayend":
							ResumeOnOverlayEnd = b;
							continue;
						case "resumeonplayerup":
							ResumeOnPlayerUp = b;
							continue;
						}
						if (ok)
						{
							switch (i)
							{
							case "leasems":
								LeaseMs = Math.Max(250, k);
								break;
							case "heartbeatstalems":
								HeartbeatStaleMs = Math.Max(250, k);
								break;
							case "tombstonems":
								TombstoneMs = Math.Max(0, k);
								break;
							case "sweepeveryms":
								SweepEveryMs = Math.Max(50, k);
								break;
							case "logeveryms":
								LogEveryMs = Math.Max(250, k);
								break;
							case "priodowned":
								PrioDowned = k;
								break;
							case "prioincapacitated":
								PrioIncapacitated = k;
								break;
							case "priorestraint":
								PrioRestraint = k;
								break;
							case "priocare":
								PrioCare = k;
								break;
							case "priocommand":
								PrioCommand = k;
								break;
							case "priohealer":
								PrioHealer = k;
								break;
							case "resumecooldownms":
								ResumeCooldownMs = Math.Max(0, k);
								break;
							case "resumewindowms":
								ResumeWindowMs = Math.Max(0, k);
								break;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (TombstoneMs < LeaseMs)
		{
			TombstoneMs = LeaseMs;
		}
		Say(null, "kathold 1.1 (hub P3 resume)" + (On() ? " on" : (" OFF" + (_revOk ? "" : " (another mod has a different registry rev - fail-open to old rules)"))) + ": lease=" + LeaseMs + " beatStale=" + HeartbeatStaleMs + " tomb=" + TombstoneMs + " prio downed/ko/hold/care/gang=" + PrioDowned + "/" + PrioIncapacitated + "/" + PrioRestraint + "/" + PrioCare + "/" + PrioCommand + " resume=" + Resume + (Resume ? (" (overlay end=" + ResumeOnOverlayEnd + ", you get up=" + ResumeOnPlayerUp + ", cooldown " + ResumeCooldownMs + " ms)") : ""));
	}

	public static void Tick()
	{
		if (!On())
		{
			return;
		}
		try
		{
			int now = Now();
			Dictionary<int, int> beats = Beats();
			lock (beats)
			{
				beats[Mod] = now;
			}
			int pl = Player();
			bool num = (_lastPlayer != 0 && pl != 0 && pl != _lastPlayer) || (_lastGt != 0 && now - _lastGt < 0);
			_lastPlayer = pl;
			_lastGt = now;
			Dictionary<int, List<int[]>> t = T();
			if (num)
			{
				int i = 0;
				lock (t)
				{
					foreach (KeyValuePair<int, List<int[]>> kv in t)
					{
						i += kv.Value.RemoveAll((int[] r) => r[0] == Mod);
					}
				}
				Say(null, "world reset (load / respawn) - dropped " + i + " of my claims");
				_rs.Clear();
				_rq.Clear();
				return;
			}
			ResumeTick(now);
			if (Age(now, _lastSweep) < (uint)SweepEveryMs)
			{
				return;
			}
			_lastSweep = now;
			List<int> peds;
			lock (t)
			{
				peds = new List<int>(t.Keys);
			}
			foreach (int ped in peds)
			{
				List<int[]> rows;
				lock (t)
				{
					if (!t.TryGetValue(ped, out rows))
					{
						continue;
					}
				}
				bool exists = Exists(ped);
				int model = (exists ? Model(ped) : 0);
				bool dead = exists && Dead(ped);
				lock (t)
				{
					rows.RemoveAll((int[] r) => Age(now, r[4]) > (uint)(Math.Max(LeaseMs, TombstoneMs) * 2));
					if (rows.RemoveAll((int[] r) => r[0] == Mod && (!exists || (r[5] != 0 && model != 0 && r[5] != model) || (dead && r[1] != 1))) > 0)
					{
						Say("sw" + ped, "ped " + ped + ": " + ((!exists) ? "gone" : (dead ? "dead" : "different man on that handle")) + " - claim dropped");
					}
					if (rows.Count == 0)
					{
						t.Remove(ped);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static bool Stale(int mod, int now, Dictionary<int, int> beats)
	{
		int b;
		lock (beats)
		{
			if (!beats.TryGetValue(mod, out b))
			{
				return true;
			}
		}
		return Age(now, b) > (uint)HeartbeatStaleMs;
	}

	private static List<int[]> Live(int ped, int now, out bool tomb)
	{
		tomb = false;
		List<int[]> res = new List<int[]>();
		Dictionary<int, List<int[]>> t = T();
		Dictionary<int, int> beats = Beats();
		List<int[]> rows;
		lock (t)
		{
			if (!t.TryGetValue(ped, out rows))
			{
				return res;
			}
			rows = new List<int[]>(rows);
		}
		foreach (int[] r in rows)
		{
			uint age = Age(now, r[4]);
			if (Stale(r[0], now, beats))
			{
				if (age <= (uint)TombstoneMs)
				{
					tomb = true;
					res.Add(r);
				}
			}
			else if (age <= (uint)LeaseMs)
			{
				res.Add(r);
			}
		}
		return res;
	}

	public static int Claim(int ped, int intent)
	{
		if (!On())
		{
			return -4;
		}
		try
		{
			if (ped == 0 || !Exists(ped))
			{
				Forget(ped, intent);
				return -2;
			}
			if (IsStory(ped))
			{
				Forget(ped, intent);
				Say("st" + ped, "ped " + ped + ": story character - " + IntentLabel(intent) + " refused (mods never touch mission characters)");
				return -1;
			}
			int now = Now();
			bool tomb;
			List<int[]> live = Live(ped, now, out tomb);
			foreach (int[] r3 in live)
			{
				if (r3[0] != Mod && tomb && Stale(r3[0], now, Beats()))
				{
					Forget(ped, intent);
					Say("tb" + ped, "ped " + ped + ": " + ModLabel(r3[0]) + " stopped (crash?) while " + IntentLabel(r3[1]) + " - nobody moves him for " + TombstoneMs + " ms");
					return -3;
				}
			}
			Dictionary<int, List<int[]>> t = T();
			int prio = PrioOf(intent);
			lock (t)
			{
				if (!t.TryGetValue(ped, out var rows))
				{
					rows = (t[ped] = new List<int[]>());
				}
				int[] mine = null;
				foreach (int[] r2 in rows)
				{
					if (r2[0] == Mod && r2[1] == intent)
					{
						mine = r2;
						break;
					}
				}
				if (mine == null)
				{
					mine = new int[7]
					{
						Mod,
						intent,
						prio,
						now,
						now,
						Model(ped),
						IsOverlay(intent) ? 1 : 0
					};
					rows.Add(mine);
					Say("cl" + ped + "/" + intent, "ped " + ped + ": claimed (" + IntentLabel(intent) + ", priority " + prio + ")");
				}
				else
				{
					mine[4] = now;
					mine[2] = prio;
				}
			}
			if (IsOverlay(intent))
			{
				return 1;
			}
			int[] top = TopBody(live, Mod);
			int[] ov = null;
			foreach (int[] r in live)
			{
				if (r[0] != Mod && r[6] == 1)
				{
					ov = r;
					break;
				}
			}
			if (top != null && top[0] != Mod && top[2] > prio)
			{
				Say("su" + ped, "ped " + ped + ": " + ModLabel(top[0]) + " (" + IntentLabel(top[1]) + ", " + top[2] + ") is above me - I keep him but do not move him");
				Track(ped, intent, 2, top, ov, now);
				return 2;
			}
			Track(ped, intent, 1, null, ov, now);
			return 1;
		}
		catch
		{
			return 1;
		}
	}

	private static int[] TopBody(List<int[]> live, int excludeMod)
	{
		int[] best = null;
		foreach (int[] r in live)
		{
			if (r[6] != 1 && (best == null || r[2] > best[2] || (r[2] == best[2] && r[3] - best[3] < 0)))
			{
				best = r;
			}
		}
		return best;
	}

	public static void Release(int ped, int intent)
	{
		if (Mod == 0)
		{
			return;
		}
		try
		{
			Dictionary<int, List<int[]>> t = T();
			lock (t)
			{
				if (t.TryGetValue(ped, out var rows))
				{
					Forget(ped, intent);
					if (rows.RemoveAll((int[] r) => r[0] == Mod && (intent == 0 || r[1] == intent)) > 0)
					{
						Say("rl" + ped + "/" + intent, "ped " + ped + ": released (" + ((intent == 0) ? "all" : IntentLabel(intent)) + ")");
					}
					if (rows.Count == 0)
					{
						t.Remove(ped);
					}
				}
			}
		}
		catch
		{
		}
	}

	public static Dictionary<int, int> Sync(ICollection<int> peds, int intent)
	{
		Dictionary<int, int> res = new Dictionary<int, int>();
		try
		{
			if (!_synced.TryGetValue(intent, out var prev))
			{
				prev = new HashSet<int>();
				_synced[intent] = prev;
			}
			if (!On())
			{
				prev.Clear();
				return res;
			}
			HashSet<int> cur = new HashSet<int>();
			if (peds != null)
			{
				foreach (int p3 in peds)
				{
					if (p3 != 0 && !cur.Contains(p3))
					{
						cur.Add(p3);
						res[p3] = Claim(p3, intent);
					}
				}
			}
			foreach (int p2 in prev)
			{
				if (!cur.Contains(p2))
				{
					Release(p2, intent);
				}
			}
			prev.Clear();
			foreach (int p in cur)
			{
				if (res[p] > 0)
				{
					prev.Add(p);
				}
			}
		}
		catch
		{
		}
		return res;
	}

	public static bool CanTask(int ped)
	{
		if (!On())
		{
			return true;
		}
		return HeldByOther(ped) == null;
	}

	public static string HeldByOther(int ped)
	{
		return HeldByOtherThan(ped, Mod, story: true);
	}

	public static string HeldByOtherThan(int ped, int me, bool story)
	{
		if (!On() || ped == 0)
		{
			return null;
		}
		try
		{
			if (story && IsStory(ped))
			{
				return "story character (mods never touch him)";
			}
			int now = Now();
			bool tomb;
			List<int[]> list = Live(ped, now, out tomb);
			Dictionary<int, int> beats = Beats();
			foreach (int[] r in list)
			{
				if (r[0] != me)
				{
					if (Stale(r[0], now, beats))
					{
						return ModLabel(r[0]) + " stopped while " + IntentLabel(r[1]) + " (nobody moves him for a moment)";
					}
					if (r[6] != 1)
					{
						return ModLabel(r[0]) + ": " + IntentLabel(r[1]);
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string AboveMe(int ped, int intent)
	{
		if (!On() || ped == 0)
		{
			return null;
		}
		try
		{
			bool tomb;
			int[] top = TopBody(Live(ped, Now(), out tomb), Mod);
			if (top != null && top[0] != Mod && top[2] > PrioOf(intent))
			{
				return ModLabel(top[0]) + ": " + IntentLabel(top[1]);
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool PlayerDown()
	{
		if (!On())
		{
			return false;
		}
		try
		{
			int pl = Player();
			if (pl == 0)
			{
				return false;
			}
			bool tomb;
			foreach (int[] r in Live(pl, Now(), out tomb))
			{
				if (r[0] == 4 && r[1] == 5)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static long RKey(int ped, int intent)
	{
		return ((long)ped << 8) | (uint)(intent & 0xFF);
	}

	public static void OnResume(Action<int, int, int, int> cb)
	{
		_onResume = cb;
	}

	private static void Forget(int ped, int intent)
	{
		if (intent == 0)
		{
			List<long> ks = new List<long>();
			foreach (long j in _rs.Keys)
			{
				if ((int)(j >> 8) == ped)
				{
					ks.Add(j);
				}
			}
			{
				foreach (long i in ks)
				{
					_rs.Remove(i);
				}
				return;
			}
		}
		_rs.Remove(RKey(ped, intent));
	}

	private static void Track(int ped, int intent, int code, int[] top, int[] ov, int now)
	{
		if (!Resume)
		{
			return;
		}
		long i = RKey(ped, intent);
		if (!_rs.TryGetValue(i, out var st))
		{
			_rs[i] = new int[5]
			{
				code,
				(top != null) ? top[0] : 0,
				(top != null) ? top[1] : 0,
				(ov != null) ? ov[0] : 0,
				(ov != null) ? ov[1] : 0
			};
			return;
		}
		if (code == 1)
		{
			if (st[0] == 2)
			{
				_rq.Add(new int[4]
				{
					ped,
					intent,
					st[1],
					st[2]
				});
			}
			else if (ResumeOnOverlayEnd && st[3] != 0 && ov == null)
			{
				_rq.Add(new int[4]
				{
					ped,
					intent,
					st[3],
					st[4]
				});
			}
		}
		st[0] = code;
		if (top != null)
		{
			st[1] = top[0];
			st[2] = top[1];
		}
		st[3] = ((ov != null) ? ov[0] : 0);
		st[4] = ((ov != null) ? ov[1] : 0);
	}

	private static void ResumeTick(int now)
	{
		if (!Resume)
		{
			_rq.Clear();
			return;
		}
		if (Mod != 4 && ResumeOnPlayerUp)
		{
			bool down = PlayerDown();
			if (_wasDown && !down)
			{
				foreach (KeyValuePair<long, int[]> kv in _rs)
				{
					if (kv.Value[0] == 1 && (kv.Key & 0xFF) != 7)
					{
						_rq.Add(new int[4]
						{
							(int)(kv.Key >> 8),
							(int)(kv.Key & 0xFF),
							4,
							5
						});
					}
				}
			}
			_wasDown = down;
		}
		if (_rq.Count == 0)
		{
			return;
		}
		List<int[]> list = new List<int[]>(_rq);
		_rq.Clear();
		HashSet<int> done = new HashSet<int>();
		foreach (int[] e in list)
		{
			int ped = e[0];
			if (done.Contains(ped))
			{
				continue;
			}
			if (_rLast.TryGetValue(ped, out var at) && Age(now, at) < (uint)ResumeCooldownMs)
			{
				Say("rc" + ped, "ped " + ped + ": resume skipped (cooldown " + ResumeCooldownMs + " ms)");
			}
			else
			{
				if (!Exists(ped) || Dead(ped))
				{
					continue;
				}
				done.Add(ped);
				_rLast[ped] = now;
				Say(null, "ped " + ped + ": " + ModLabel(e[2]) + " (" + IntentLabel(e[3]) + ") let go - I pick him back up (" + IntentLabel(e[1]) + ")");
				try
				{
					if (_onResume != null)
					{
						_onResume(ped, e[1], e[2], e[3]);
					}
				}
				catch (Exception ex)
				{
					Say("re" + ped, "resume handler error: " + ex.Message);
				}
			}
		}
		if (_rLast.Count > 256)
		{
			_rLast.Clear();
		}
	}

	public static void Watch(ICollection<int> peds)
	{
		try
		{
			if (!On() || !Resume)
			{
				foreach (int item in _watched)
				{
					Forget(item, 7);
				}
				_watched.Clear();
				return;
			}
			int now = Now();
			HashSet<int> cur = new HashSet<int>();
			if (peds != null)
			{
				foreach (int p3 in peds)
				{
					if (p3 == 0 || cur.Contains(p3))
					{
						continue;
					}
					cur.Add(p3);
					bool tomb;
					List<int[]> live = Live(p3, now, out tomb);
					if (tomb)
					{
						Forget(p3, 7);
						continue;
					}
					List<int[]> others = new List<int[]>();
					foreach (int[] r2 in live)
					{
						if (r2[0] != Mod)
						{
							others.Add(r2);
						}
					}
					int[] top = TopBody(others, Mod);
					int[] ov = null;
					foreach (int[] r in others)
					{
						if (r[6] == 1)
						{
							ov = r;
							break;
						}
					}
					Track(p3, 7, (top == null) ? 1 : 2, top, ov, now);
				}
			}
			foreach (int p2 in _watched)
			{
				if (!cur.Contains(p2))
				{
					Forget(p2, 7);
				}
			}
			_watched.Clear();
			foreach (int p in cur)
			{
				_watched.Add(p);
			}
		}
		catch
		{
		}
	}

	public static bool WatchHeld(int ped)
	{
		if (Resume && On() && _rs.TryGetValue(RKey(ped, 7), out var st))
		{
			return st[0] == 2;
		}
		return false;
	}

	public static string Dump(int ped)
	{
		try
		{
			bool tomb;
			List<int[]> i = Live(ped, Now(), out tomb);
			if (i.Count == 0)
			{
				return "nobody";
			}
			List<string> parts = new List<string>();
			foreach (int[] r in i)
			{
				parts.Add(ModLabel(r[0]) + "/" + IntentLabel(r[1]) + "/" + r[2] + ((r[6] == 1) ? "/overlay" : ""));
			}
			return string.Join(", ", parts.ToArray()) + (tomb ? " (tombstone)" : "");
		}
		catch
		{
			return "?";
		}
	}
}
