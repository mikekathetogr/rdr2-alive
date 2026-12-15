using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using RDR2.Native;

namespace HostageMod;

internal static class NemesisBridge
{
	private sealed class PrintRow
	{
		public uint Model;

		public string Name;

		public string Temper;

		public string AcqId;

		public string NemId;

		public int Grudge;

		public long GameMin;

		public bool Dead;
	}

	private sealed class PersonRow
	{
		public string Name;

		public string Temper;

		public int Fear = -1;

		public int Grudge = -1;

		public bool Dead;
	}

	private sealed class NemRow
	{
		public string Name;

		public string Personality;

		public int Fear = -1;

		public int Hate = -1;

		public int Aggression = -1;

		public int Bravery = -1;

		public int Anger = -1;

		public int LastHandle;

		public uint LastModel;

		public bool Alive = true;
	}

	private sealed class Snap
	{
		public Dictionary<int, PrintRow> ByHandle = new Dictionary<int, PrintRow>();

		public Dictionary<string, PersonRow> People = new Dictionary<string, PersonRow>();

		public Dictionary<string, NemRow> Nems = new Dictionary<string, NemRow>();

		public Dictionary<int, NemRow> NemByHandle = new Dictionary<int, NemRow>();

		public DateTime LoadedUtc;
	}

	private static volatile Snap _snap;

	private static string _dir;

	private static int _nextPoll;

	private static int _loading;

	private static DateTime _mPrints;

	private static DateTime _mPeople;

	private static DateTime _mNems;

	private static bool _loggedDir;

	private static int _nextLoadOk;

	private static readonly string[] PrintKeys = new string[9] { "Handle", "Fp", "Name", "Temper", "AcqId", "NemesisId", "Grudge", "LastGameMin", "Dead" };

	private static readonly string[] PeopleKeys = new string[6] { "Id", "Name", "Temper", "Fear", "Grudge", "Dead" };

	private static readonly string[] NemKeys = new string[10] { "Id", "Name", "Personality", "Fear", "Hate", "Aggression", "LastHandle", "LastHandleModel", "IsAlive", "Facets" };

	private static long _gameMin;

	private static int _nextClock;

	public static string Status
	{
		get
		{
			Snap s = _snap;
			if (_dir == null)
			{
				return "no enRAGE folder";
			}
			if (s == null)
			{
				return "not loaded yet";
			}
			return "prints=" + s.ByHandle.Count + " people=" + s.People.Count + " nemeses=" + s.Nems.Count + " age=" + (int)(DateTime.UtcNow - s.LoadedUtc).TotalSeconds + "s";
		}
	}

	public static void Poll(int now, Config cfg)
	{
		if (!cfg.UseNemesis || now < _nextPoll)
		{
			return;
		}
		_nextPoll = now + Math.Max(1000, cfg.NemesisPollMs);
		try
		{
			if (_dir == null)
			{
				string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE");
				if (!string.IsNullOrWhiteSpace(cfg.NemesisDir))
				{
					d = cfg.NemesisDir.Trim();
				}
				if (!Directory.Exists(d))
				{
					if (!_loggedDir)
					{
						_loggedDir = true;
						Log.Info("nemesis bridge: folder not found (" + d + "); hold-ups use the game's courage only");
					}
					return;
				}
				_dir = d;
				Log.Info("nemesis bridge: reading " + d);
			}
			DateTime a = MTime("fingerprints2.json");
			DateTime b = MTime("people.json");
			DateTime c = MTime("nemeses.json");
			if (a == _mPrints && b == _mPeople && c == _mNems)
			{
				return;
			}
			DateTime newest = ((a > b) ? a : b);
			if (c > newest)
			{
				newest = c;
			}
			if (_nextLoadOk - now > 15000)
			{
				_nextLoadOk = 0;
			}
			if ((DateTime.UtcNow - newest).TotalMilliseconds < 2000.0 || now < _nextLoadOk)
			{
				_nextPoll = Math.Min(_nextPoll, now + 1000);
			}
			else
			{
				if (Interlocked.CompareExchange(ref _loading, 1, 0) != 0)
				{
					return;
				}
				_nextLoadOk = now + 15000;
				ThreadPool.QueueUserWorkItem(delegate
				{
					try
					{
						Snap snap = Load();
						if (snap != null)
						{
							bool num = _snap == null;
							_snap = snap;
							_mPrints = a;
							_mPeople = b;
							_mNems = c;
							if (num)
							{
								Log.Info("nemesis bridge: loaded " + Status);
							}
						}
					}
					catch (Exception ex2)
					{
						Log.Info("nemesis bridge: load failed (" + ex2.GetType().Name + ": " + ex2.Message + "), keeping last data");
					}
					finally
					{
						Interlocked.Exchange(ref _loading, 0);
					}
				});
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("nemesis bridge poll: " + ex.Message);
		}
	}

	private static DateTime MTime(string f)
	{
		try
		{
			string p = Path.Combine(_dir, f);
			return File.Exists(p) ? File.GetLastWriteTimeUtc(p) : DateTime.MinValue;
		}
		catch
		{
			return DateTime.MinValue;
		}
	}

	private static string ReadShared(string f)
	{
		string p = Path.Combine(_dir, f);
		if (!File.Exists(p))
		{
			return null;
		}
		using FileStream fs = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		using StreamReader sr = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		return sr.ReadToEnd();
	}

	private static object Parse(string f, string[] keep)
	{
		string p = Path.Combine(_dir, f);
		if (!File.Exists(p))
		{
			return null;
		}
		try
		{
			return LeanJson.ReadRecords(p, keep);
		}
		catch
		{
			string bak = p + ".bak";
			return File.Exists(bak) ? LeanJson.ReadRecords(bak, keep) : null;
		}
	}

	private static Snap Load()
	{
		Snap old = _snap;
		Snap s = new Snap
		{
			LoadedUtc = DateTime.UtcNow
		};
		if (Parse("fingerprints2.json", PrintKeys) is Dictionary<string, object> pd)
		{
			foreach (KeyValuePair<string, object> kv in pd)
			{
				if (!(kv.Value is Dictionary<string, object> r3))
				{
					continue;
				}
				int h = Int(r3, "Handle", 0);
				if (h != 0)
				{
					PrintRow row = new PrintRow
					{
						Model = ModelOf(Str(r3, "Fp") ?? kv.Key),
						Name = Str(r3, "Name"),
						Temper = Low(Str(r3, "Temper")),
						AcqId = Str(r3, "AcqId"),
						NemId = Str(r3, "NemesisId"),
						Grudge = Int(r3, "Grudge", -1),
						GameMin = Long(r3, "LastGameMin", 0L),
						Dead = Bool(r3, "Dead")
					};
					if (!s.ByHandle.TryGetValue(h, out var prev) || row.GameMin >= prev.GameMin)
					{
						s.ByHandle[h] = row;
					}
				}
			}
		}
		else if (old != null)
		{
			s.ByHandle = old.ByHandle;
		}
		if (Parse("people.json", PeopleKeys) is IList pa)
		{
			foreach (object item in pa)
			{
				if (item is Dictionary<string, object> r2)
				{
					string id2 = Str(r2, "Id");
					if (id2 != null)
					{
						s.People[id2] = new PersonRow
						{
							Name = Str(r2, "Name"),
							Temper = Low(Str(r2, "Temper")),
							Fear = Int(r2, "Fear", -1),
							Grudge = Int(r2, "Grudge", -1),
							Dead = Bool(r2, "Dead")
						};
					}
				}
			}
		}
		else if (old != null)
		{
			s.People = old.People;
		}
		if (Parse("nemeses.json", NemKeys) is IList na)
		{
			foreach (object item2 in na)
			{
				if (!(item2 is Dictionary<string, object> r))
				{
					continue;
				}
				string id = Str(r, "Id");
				if (id != null)
				{
					NemRow i = new NemRow
					{
						Name = Str(r, "Name"),
						Personality = Low(Str(r, "Personality")),
						Fear = Int(r, "Fear", -1),
						Hate = Int(r, "Hate", -1),
						Aggression = Int(r, "Aggression", -1),
						LastHandle = Int(r, "LastHandle", 0),
						LastModel = (uint)Long(r, "LastHandleModel", 0L),
						Alive = (!r.ContainsKey("IsAlive") || Bool(r, "IsAlive"))
					};
					if (r.TryGetValue("Facets", out var fo) && fo is Dictionary<string, object> fc)
					{
						i.Bravery = Int(fc, "Bravery", -1);
						i.Anger = Int(fc, "Anger", -1);
					}
					s.Nems[id] = i;
					if (i.LastHandle != 0 && i.Alive)
					{
						s.NemByHandle[i.LastHandle] = i;
					}
				}
			}
		}
		else if (old != null)
		{
			s.Nems = old.Nems;
			s.NemByHandle = old.NemByHandle;
		}
		return s;
	}

	private static long GameMinute(int now)
	{
		if (now >= _nextClock && _dir != null)
		{
			_nextClock = now + 10000;
			try
			{
				if (long.TryParse((ReadShared("clock.txt") ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
				{
					_gameMin = v;
				}
			}
			catch
			{
			}
		}
		return _gameMin;
	}

	public static string NameOf(int ped)
	{
		Snap s = _snap;
		if (s == null || ped == 0)
		{
			return null;
		}
		uint model = 0u;
		try
		{
			model = N.Model(ped);
		}
		catch
		{
		}
		if (s.NemByHandle.TryGetValue(ped, out var nr) && nr.Alive && (nr.LastModel == 0 || nr.LastModel == model) && !string.IsNullOrEmpty(nr.Name))
		{
			return nr.Name;
		}
		if (s.ByHandle.TryGetValue(ped, out var pr) && !pr.Dead && (pr.Model == 0 || pr.Model == model) && !string.IsNullOrEmpty(pr.Name))
		{
			return pr.Name;
		}
		return null;
	}

	public static NemInfo Lookup(int ped, int player, int now, Config cfg)
	{
		NemInfo info = new NemInfo();
		if (!cfg.UseNemesis)
		{
			return info;
		}
		uint model = 0u;
		try
		{
			model = N.Model(ped);
		}
		catch
		{
		}
		Snap s = _snap;
		NemRow nem = null;
		if (s != null)
		{
			if (s.NemByHandle.TryGetValue(ped, out var nr) && (nr.LastModel == 0 || nr.LastModel == model))
			{
				nem = nr;
			}
			if (s.ByHandle.TryGetValue(ped, out var pr) && !pr.Dead && (pr.Model == 0 || pr.Model == model))
			{
				long gm = GameMinute(now);
				if (gm <= 0 || pr.GameMin <= 0 || gm - pr.GameMin <= cfg.NemesisPrintMaxGameMin)
				{
					info.Source = "stranger";
					info.Name = pr.Name;
					info.Temper = pr.Temper;
					info.Grudge = pr.Grudge;
					if (pr.AcqId != null && s.People.TryGetValue(pr.AcqId, out var pe) && !pe.Dead)
					{
						info.Source = "acquaintance";
						if (pe.Temper != null)
						{
							info.Temper = pe.Temper;
						}
						if (pe.Fear >= 0)
						{
							info.Fear = pe.Fear;
						}
						if (pe.Grudge >= 0)
						{
							info.Grudge = Math.Max(info.Grudge, pe.Grudge);
						}
					}
					if (nem == null && pr.NemId != null && s.Nems.TryGetValue(pr.NemId, out var n2) && n2.Alive)
					{
						nem = n2;
					}
				}
				else
				{
					Log.Dbg("nemesis bridge: ped=" + ped + " matched " + pr.Name + " but stale (" + (gm - pr.GameMin) + " game min)");
				}
			}
			if (nem != null)
			{
				info.Source = "nemesis";
				info.Name = nem.Name;
				if (nem.Personality != null)
				{
					info.Temper = nem.Personality;
				}
				info.Fear = nem.Fear;
				info.Hate = nem.Hate;
				info.Aggression = nem.Aggression;
				info.Bravery = nem.Bravery;
				info.Anger = nem.Anger;
			}
		}
		if (cfg.UseLiveMotivation)
		{
			try
			{
				info.MotFear = Function.Call<float>(4785231374303877556uL, new InputArgument[3] { ped, 1, 0 });
				info.MotAnger = Function.Call<float>(4785231374303877556uL, new InputArgument[3] { ped, 2, player });
				info.MotBrave = Function.Call<float>(4785231374303877556uL, new InputArgument[3] { ped, 7, 0 });
			}
			catch
			{
				info.MotFear = (info.MotAnger = (info.MotBrave = -1f));
			}
			if ((info.MotFear > 0.001f || info.MotAnger > 0.001f || info.MotBrave > 0.001f) && (info.Source == "nemesis" || cfg.MotivationForStrangers))
			{
				info.MindsApplied = info.Source == "nemesis";
				if (info.MotFear > 0.001f)
				{
					info.Fear = Clamp100(info.MotFear * 100f);
				}
				if (info.MotAnger > 0.001f)
				{
					info.Anger = Math.Max(info.Anger, Clamp100(info.MotAnger * 100f));
				}
				if (info.MotBrave > 0.001f)
				{
					info.Bravery = Clamp100(info.MotBrave * 100f);
				}
				if (info.Source == "none")
				{
					info.Source = "motivation";
				}
			}
		}
		return info;
	}

	private static int Clamp100(float v)
	{
		return (int)Math.Max(0f, Math.Min(100f, (float)Math.Round(v)));
	}

	private static uint ModelOf(string fp)
	{
		if (string.IsNullOrEmpty(fp))
		{
			return 0u;
		}
		int dash = fp.IndexOf('-');
		if (!uint.TryParse((dash > 0) ? fp.Substring(0, dash) : fp, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var i))
		{
			return 0u;
		}
		return i;
	}

	private static string Str(Dictionary<string, object> r, string k)
	{
		if (!r.TryGetValue(k, out var v) || v == null)
		{
			return null;
		}
		return Convert.ToString(v, CultureInfo.InvariantCulture);
	}

	private static string Low(string s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return s.Trim().ToLowerInvariant();
		}
		return null;
	}

	private static bool Bool(Dictionary<string, object> r, string k)
	{
		bool b = default(bool);
		int num;
		if (r.TryGetValue(k, out var v))
		{
			if (v is bool)
			{
				b = (bool)v;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (b ? 1u : 0u)) != 0;
	}

	private static int Int(Dictionary<string, object> r, string k, int d)
	{
		try
		{
			object v;
			return (int)((r.TryGetValue(k, out v) && v != null) ? Math.Max(-2147483648L, Math.Min(2147483647L, Convert.ToInt64(v, CultureInfo.InvariantCulture))) : d);
		}
		catch
		{
			return d;
		}
	}

	private static long Long(Dictionary<string, object> r, string k, long d)
	{
		try
		{
			object v;
			return (r.TryGetValue(k, out v) && v != null) ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : d;
		}
		catch
		{
			return d;
		}
	}
}
