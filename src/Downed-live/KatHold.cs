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
			Dictionary<int, List<int[]>> dictionary = AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1") as Dictionary<int, List<int[]>>;
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, List<int[]>>();
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1", dictionary);
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1.Rev", new int[1] { 1 });
			}
			return dictionary;
		}
	}

	private static Dictionary<int, int> Beats()
	{
		lock (typeof(AppDomain))
		{
			Dictionary<int, int> dictionary = AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1.Beat") as Dictionary<int, int>;
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
				AppDomain.CurrentDomain.SetData("KATHETO.Hold.v1.Beat", dictionary);
			}
			return dictionary;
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
			int num = Now();
			if (key == null || !_logAt.TryGetValue(key, out var value) || Age(num, value) >= (uint)LogEveryMs)
			{
				if (key != null)
				{
					_logAt[key] = num;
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
			return e != 0 && Function.Call<bool>(15288549665617679991uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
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
			return Function.Call<bool>(9032848150478474170uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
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
			return (int)Function.Call<uint>(15741956411112870757uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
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
			return Function.Call<bool>(1405563946256350161uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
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
			return Function.Call<bool>(7073775680682537778uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(e),
				(InputArgument)(false)
			});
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
			bool result = false;
			try
			{
				result = Game.IsMissionActive;
			}
			catch
			{
			}
			return result;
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
			_revOk = !(AppDomain.CurrentDomain.GetData("KATHETO.Hold.v1.Rev") is int[] array) || array.Length == 0 || array[0] == 1;
			if (path != null && File.Exists(path))
			{
				bool flag = false;
				string[] array2 = File.ReadAllLines(path);
				for (int i = 0; i < array2.Length; i++)
				{
					string text = array2[i].Trim();
					int num = text.IndexOf(';');
					if (num >= 0)
					{
						text = text.Substring(0, num).Trim();
					}
					if (text.Length == 0)
					{
						continue;
					}
					if (text.StartsWith("["))
					{
						flag = string.Equals(text, "[Hold]", StringComparison.OrdinalIgnoreCase);
					}
					else
					{
						if (!flag)
						{
							continue;
						}
						int num2 = text.IndexOf('=');
						if (num2 <= 0)
						{
							continue;
						}
						string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
						string text3 = text.Substring(num2 + 1).Trim();
						bool flag2 = text3.Equals("true", StringComparison.OrdinalIgnoreCase) || text3 == "1";
						int result;
						bool flag3 = int.TryParse(text3, out result);
						switch (text2)
						{
						case "enabled":
							Enabled = flag2;
							continue;
						case "careisoverlay":
							CareIsOverlay = flag2;
							continue;
						case "nevertouchstory":
							NeverTouchStory = flag2;
							continue;
						case "storyonlyinmission":
							StoryOnlyInMission = flag2;
							continue;
						case "resume":
							Resume = flag2;
							continue;
						case "resumeonoverlayend":
							ResumeOnOverlayEnd = flag2;
							continue;
						case "resumeonplayerup":
							ResumeOnPlayerUp = flag2;
							continue;
						}
						if (flag3)
						{
							switch (text2)
							{
							case "leasems":
								LeaseMs = Math.Max(250, result);
								break;
							case "heartbeatstalems":
								HeartbeatStaleMs = Math.Max(250, result);
								break;
							case "tombstonems":
								TombstoneMs = Math.Max(0, result);
								break;
							case "sweepeveryms":
								SweepEveryMs = Math.Max(50, result);
								break;
							case "logeveryms":
								LogEveryMs = Math.Max(250, result);
								break;
							case "priodowned":
								PrioDowned = result;
								break;
							case "prioincapacitated":
								PrioIncapacitated = result;
								break;
							case "priorestraint":
								PrioRestraint = result;
								break;
							case "priocare":
								PrioCare = result;
								break;
							case "priocommand":
								PrioCommand = result;
								break;
							case "priohealer":
								PrioHealer = result;
								break;
							case "resumecooldownms":
								ResumeCooldownMs = Math.Max(0, result);
								break;
							case "resumewindowms":
								ResumeWindowMs = Math.Max(0, result);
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
			Dictionary<int, int> dictionary = Beats();
			lock (dictionary)
			{
				dictionary[Mod] = now;
			}
			int num = Player();
			bool num2 = (_lastPlayer != 0 && num != 0 && num != _lastPlayer) || (_lastGt != 0 && now - _lastGt < 0);
			_lastPlayer = num;
			_lastGt = now;
			Dictionary<int, List<int[]>> dictionary2 = T();
			if (num2)
			{
				int num3 = 0;
				lock (dictionary2)
				{
					foreach (KeyValuePair<int, List<int[]>> item in dictionary2)
					{
						num3 += item.Value.RemoveAll((int[] r) => r[0] == Mod);
					}
				}
				Say(null, "world reset (load / respawn) - dropped " + num3 + " of my claims");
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
			List<int> list;
			lock (dictionary2)
			{
				list = new List<int>(dictionary2.Keys);
			}
			foreach (int item2 in list)
			{
				List<int[]> value;
				lock (dictionary2)
				{
					if (!dictionary2.TryGetValue(item2, out value))
					{
						continue;
					}
				}
				bool exists = Exists(item2);
				int model = (exists ? Model(item2) : 0);
				bool dead = exists && Dead(item2);
				lock (dictionary2)
				{
					value.RemoveAll((int[] r) => Age(now, r[4]) > (uint)(Math.Max(LeaseMs, TombstoneMs) * 2));
					if (value.RemoveAll((int[] r) => r[0] == Mod && (!exists || (r[5] != 0 && model != 0 && r[5] != model) || (dead && r[1] != 1))) > 0)
					{
						Say("sw" + item2, "ped " + item2 + ": " + ((!exists) ? "gone" : (dead ? "dead" : "different man on that handle")) + " - claim dropped");
					}
					if (value.Count == 0)
					{
						dictionary2.Remove(item2);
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
		int value;
		lock (beats)
		{
			if (!beats.TryGetValue(mod, out value))
			{
				return true;
			}
		}
		return Age(now, value) > (uint)HeartbeatStaleMs;
	}

	private static List<int[]> Live(int ped, int now, out bool tomb)
	{
		tomb = false;
		List<int[]> list = new List<int[]>();
		Dictionary<int, List<int[]>> dictionary = T();
		Dictionary<int, int> beats = Beats();
		List<int[]> value;
		lock (dictionary)
		{
			if (!dictionary.TryGetValue(ped, out value))
			{
				return list;
			}
			value = new List<int[]>(value);
		}
		foreach (int[] item in value)
		{
			uint num = Age(now, item[4]);
			if (Stale(item[0], now, beats))
			{
				if (num <= (uint)TombstoneMs)
				{
					tomb = true;
					list.Add(item);
				}
			}
			else if (num <= (uint)LeaseMs)
			{
				list.Add(item);
			}
		}
		return list;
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
			int num = Now();
			bool tomb;
			List<int[]> list = Live(ped, num, out tomb);
			foreach (int[] item in list)
			{
				if (item[0] != Mod && tomb && Stale(item[0], num, Beats()))
				{
					Forget(ped, intent);
					Say("tb" + ped, "ped " + ped + ": " + ModLabel(item[0]) + " stopped (crash?) while " + IntentLabel(item[1]) + " - nobody moves him for " + TombstoneMs + " ms");
					return -3;
				}
			}
			Dictionary<int, List<int[]>> dictionary = T();
			int num2 = PrioOf(intent);
			lock (dictionary)
			{
				if (!dictionary.TryGetValue(ped, out var value))
				{
					value = (dictionary[ped] = new List<int[]>());
				}
				int[] array = null;
				foreach (int[] item2 in value)
				{
					if (item2[0] == Mod && item2[1] == intent)
					{
						array = item2;
						break;
					}
				}
				if (array == null)
				{
					array = new int[7]
					{
						Mod,
						intent,
						num2,
						num,
						num,
						Model(ped),
						IsOverlay(intent) ? 1 : 0
					};
					value.Add(array);
					Say("cl" + ped + "/" + intent, "ped " + ped + ": claimed (" + IntentLabel(intent) + ", priority " + num2 + ")");
				}
				else
				{
					array[4] = num;
					array[2] = num2;
				}
			}
			if (IsOverlay(intent))
			{
				return 1;
			}
			int[] array2 = TopBody(list, Mod);
			int[] ov = null;
			foreach (int[] item3 in list)
			{
				if (item3[0] != Mod && item3[6] == 1)
				{
					ov = item3;
					break;
				}
			}
			if (array2 != null && array2[0] != Mod && array2[2] > num2)
			{
				Say("su" + ped, "ped " + ped + ": " + ModLabel(array2[0]) + " (" + IntentLabel(array2[1]) + ", " + array2[2] + ") is above me - I keep him but do not move him");
				Track(ped, intent, 2, array2, ov, num);
				return 2;
			}
			Track(ped, intent, 1, null, ov, num);
			return 1;
		}
		catch
		{
			return 1;
		}
	}

	private static int[] TopBody(List<int[]> live, int excludeMod)
	{
		int[] array = null;
		foreach (int[] item in live)
		{
			if (item[6] != 1 && (array == null || item[2] > array[2] || (item[2] == array[2] && item[3] - array[3] < 0)))
			{
				array = item;
			}
		}
		return array;
	}

	public static void Release(int ped, int intent)
	{
		if (Mod == 0)
		{
			return;
		}
		try
		{
			Dictionary<int, List<int[]>> dictionary = T();
			lock (dictionary)
			{
				if (dictionary.TryGetValue(ped, out var value))
				{
					Forget(ped, intent);
					if (value.RemoveAll((int[] r) => r[0] == Mod && (intent == 0 || r[1] == intent)) > 0)
					{
						Say("rl" + ped + "/" + intent, "ped " + ped + ": released (" + ((intent == 0) ? "all" : IntentLabel(intent)) + ")");
					}
					if (value.Count == 0)
					{
						dictionary.Remove(ped);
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
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		try
		{
			if (!_synced.TryGetValue(intent, out var value))
			{
				value = new HashSet<int>();
				_synced[intent] = value;
			}
			if (!On())
			{
				value.Clear();
				return dictionary;
			}
			HashSet<int> hashSet = new HashSet<int>();
			if (peds != null)
			{
				foreach (int ped in peds)
				{
					if (ped != 0 && !hashSet.Contains(ped))
					{
						hashSet.Add(ped);
						dictionary[ped] = Claim(ped, intent);
					}
				}
			}
			foreach (int item in value)
			{
				if (!hashSet.Contains(item))
				{
					Release(item, intent);
				}
			}
			value.Clear();
			foreach (int item2 in hashSet)
			{
				if (dictionary[item2] > 0)
				{
					value.Add(item2);
				}
			}
		}
		catch
		{
		}
		return dictionary;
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
			foreach (int[] item in list)
			{
				if (item[0] != me)
				{
					if (Stale(item[0], now, beats))
					{
						return ModLabel(item[0]) + " stopped while " + IntentLabel(item[1]) + " (nobody moves him for a moment)";
					}
					if (item[6] != 1)
					{
						return ModLabel(item[0]) + ": " + IntentLabel(item[1]);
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
			int[] array = TopBody(Live(ped, Now(), out tomb), Mod);
			if (array != null && array[0] != Mod && array[2] > PrioOf(intent))
			{
				return ModLabel(array[0]) + ": " + IntentLabel(array[1]);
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
			int num = Player();
			if (num == 0)
			{
				return false;
			}
			bool tomb;
			foreach (int[] item in Live(num, Now(), out tomb))
			{
				if (item[0] == 4 && item[1] == 5)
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
			List<long> list = new List<long>();
			foreach (long key in _rs.Keys)
			{
				if ((int)(key >> 8) == ped)
				{
					list.Add(key);
				}
			}
			{
				foreach (long item in list)
				{
					_rs.Remove(item);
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
		long key = RKey(ped, intent);
		if (!_rs.TryGetValue(key, out var value))
		{
			_rs[key] = new int[5]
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
			if (value[0] == 2)
			{
				_rq.Add(new int[4]
				{
					ped,
					intent,
					value[1],
					value[2]
				});
			}
			else if (ResumeOnOverlayEnd && value[3] != 0 && ov == null)
			{
				_rq.Add(new int[4]
				{
					ped,
					intent,
					value[3],
					value[4]
				});
			}
		}
		value[0] = code;
		if (top != null)
		{
			value[1] = top[0];
			value[2] = top[1];
		}
		value[3] = ((ov != null) ? ov[0] : 0);
		value[4] = ((ov != null) ? ov[1] : 0);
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
			bool flag = PlayerDown();
			if (_wasDown && !flag)
			{
				foreach (KeyValuePair<long, int[]> r in _rs)
				{
					if (r.Value[0] == 1 && (r.Key & 0xFF) != 7)
					{
						_rq.Add(new int[4]
						{
							(int)(r.Key >> 8),
							(int)(r.Key & 0xFF),
							4,
							5
						});
					}
				}
			}
			_wasDown = flag;
		}
		if (_rq.Count == 0)
		{
			return;
		}
		List<int[]> list = new List<int[]>(_rq);
		_rq.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int[] item in list)
		{
			int num = item[0];
			if (hashSet.Contains(num))
			{
				continue;
			}
			if (_rLast.TryGetValue(num, out var value) && Age(now, value) < (uint)ResumeCooldownMs)
			{
				Say("rc" + num, "ped " + num + ": resume skipped (cooldown " + ResumeCooldownMs + " ms)");
			}
			else
			{
				if (!Exists(num) || Dead(num))
				{
					continue;
				}
				hashSet.Add(num);
				_rLast[num] = now;
				Say(null, "ped " + num + ": " + ModLabel(item[2]) + " (" + IntentLabel(item[3]) + ") let go - I pick him back up (" + IntentLabel(item[1]) + ")");
				try
				{
					if (_onResume != null)
					{
						_onResume(num, item[1], item[2], item[3]);
					}
				}
				catch (Exception ex)
				{
					Say("re" + num, "resume handler error: " + ex.Message);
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
			HashSet<int> hashSet = new HashSet<int>();
			if (peds != null)
			{
				foreach (int ped in peds)
				{
					if (ped == 0 || hashSet.Contains(ped))
					{
						continue;
					}
					hashSet.Add(ped);
					bool tomb;
					List<int[]> list = Live(ped, now, out tomb);
					if (tomb)
					{
						Forget(ped, 7);
						continue;
					}
					List<int[]> list2 = new List<int[]>();
					foreach (int[] item2 in list)
					{
						if (item2[0] != Mod)
						{
							list2.Add(item2);
						}
					}
					int[] array = TopBody(list2, Mod);
					int[] ov = null;
					foreach (int[] item3 in list2)
					{
						if (item3[6] == 1)
						{
							ov = item3;
							break;
						}
					}
					Track(ped, 7, (array == null) ? 1 : 2, array, ov, now);
				}
			}
			foreach (int item4 in _watched)
			{
				if (!hashSet.Contains(item4))
				{
					Forget(item4, 7);
				}
			}
			_watched.Clear();
			foreach (int item5 in hashSet)
			{
				_watched.Add(item5);
			}
		}
		catch
		{
		}
	}

	public static bool WatchHeld(int ped)
	{
		if (Resume && On() && _rs.TryGetValue(RKey(ped, 7), out var value))
		{
			return value[0] == 2;
		}
		return false;
	}

	public static string Dump(int ped)
	{
		try
		{
			bool tomb;
			List<int[]> list = Live(ped, Now(), out tomb);
			if (list.Count == 0)
			{
				return "nobody";
			}
			List<string> list2 = new List<string>();
			foreach (int[] item in list)
			{
				list2.Add(ModLabel(item[0]) + "/" + IntentLabel(item[1]) + "/" + item[2] + ((item[6] == 1) ? "/overlay" : ""));
			}
			return string.Join(", ", list2.ToArray()) + (tomb ? " (tombstone)" : "");
		}
		catch
		{
			return "?";
		}
	}
}
