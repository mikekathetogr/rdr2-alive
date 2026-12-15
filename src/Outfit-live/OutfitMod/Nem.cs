using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace OutfitMod;

internal static class Nem
{
	public static volatile NemSnap Snap;

	private static string _dir;

	private static int _nextPoll;

	private static int _loading;

	private static readonly Dictionary<string, DateTime> _mtimes = new Dictionary<string, DateTime>();

	private static bool _logged;

	private static readonly string[] Files = new string[5] { "world.json", "nemeses.json", "fingerprints2.json", "people.json", "state.ini" };

	private static volatile bool _fresh;

	private static readonly string[] WorldKeys = new string[3] { "Control", "TreasuryRobbedAt", "Treasuries" };

	private static readonly string[] NemKeys = new string[17]
	{
		"Id", "Name", "Gang", "Personality", "CampId", "Rank", "Fear", "Hate", "LastHandle", "LastHandleModel",
		"OriginX", "OriginY", "OriginZ", "IsAlive", "Quirks", "Skills", "Status"
	};

	private static readonly string[] PrintKeys = new string[10] { "Handle", "Fp", "Name", "Temper", "Affil", "NemesisId", "AcqId", "Grudge", "Dead", "Town" };

	private static readonly string[] PeopleKeys = new string[10] { "Id", "Temper", "Fear", "Grudge", "Dead", "Affil", "Town", "Name", "Like", "Met" };

	public static string Status
	{
		get
		{
			NemSnap s = Snap;
			if (_dir != null)
			{
				if (s != null)
				{
					return "men=" + s.ById.Count + " prints=" + s.Prints.Count + " districts=" + s.Control.Count + " world=" + s.HasWorld;
				}
				return "not loaded";
			}
			return "no enRAGE folder";
		}
	}

	public static bool FreshPending => _fresh;

	public static void RequestFresh()
	{
		_fresh = true;
		_nextPoll = 0;
	}

	public static void Poll(int now, Config cfg)
	{
		if (!cfg.UseNemesis || (now < _nextPoll && !_fresh))
		{
			return;
		}
		_nextPoll = now + cfg.NemesisPollMs;
		SkipUnchanged07522 = cfg.NemSkipUnchanged07522;
		try
		{
			if (_dir == null)
			{
				string d = ((!string.IsNullOrWhiteSpace(cfg.NemesisDir)) ? cfg.NemesisDir.Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE"));
				if (!Directory.Exists(d))
				{
					if (!_logged)
					{
						_logged = true;
						Log.Info("enRAGE folder not found (" + d + "): districts use default holders");
					}
					return;
				}
				_dir = d;
				Log.Info("enRAGE: reading " + d + " (read-only)");
			}
			bool changed = false;
			Dictionary<string, DateTime> i = new Dictionary<string, DateTime>();
			string[] files = Files;
			foreach (string f in files)
			{
				DateTime t = MTime(f);
				i[f] = t;
				if (!_mtimes.TryGetValue(f, out var o) || o != t)
				{
					changed = true;
				}
			}
			bool fresh = _fresh;
			if (!changed && Snap != null && !fresh)
			{
				return;
			}
			DateTime newest = DateTime.MinValue;
			foreach (KeyValuePair<string, DateTime> kv in i)
			{
				if (kv.Value > newest)
				{
					newest = kv.Value;
				}
			}
			if (!fresh && Snap != null && (DateTime.UtcNow - newest).TotalMilliseconds < 2000.0)
			{
				_nextPoll = now + 2500;
			}
			else
			{
				if (Interlocked.CompareExchange(ref _loading, 1, 0) != 0)
				{
					return;
				}
				_fresh = false;
				ThreadPool.QueueUserWorkItem(delegate
				{
					try
					{
						NemSnap nemSnap = Load(i);
						if (nemSnap != null)
						{
							bool flag = Snap == null;
							Snap = nemSnap;
							lock (_mtimes)
							{
								foreach (KeyValuePair<string, DateTime> current in i)
								{
									_mtimes[current.Key] = current.Value;
								}
							}
							if (flag)
							{
								Log.Info("enRAGE loaded: " + Status);
							}
						}
					}
					catch (Exception ex2)
					{
						Log.Info("enRAGE load failed (" + ex2.GetType().Name + ": " + ex2.Message + "), keeping last data");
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
			Log.Dbg("enRAGE poll: " + ex.Message);
		}
	}

	// 0.7.522 (#20 memory): nemeses.json (about 2.2 MB) was parsed again whenever ANY of the five enRAGE files changed
	// (state.ini, people.json change often). It is now re-read only when nemeses.json itself changed.
	// Kill switch: Outfit.ini NemSkipUnchanged=false.
	internal static volatile bool SkipUnchanged07522 = true;

	private static bool NemUnchanged07522(NemSnap old, Dictionary<string, DateTime> m)
	{
		if (!SkipUnchanged07522 || old == null || old.ById == null || old.ById.Count == 0 || m == null)
		{
			return false;
		}
		if (!m.TryGetValue("nemeses.json", out var now) || now == DateTime.MinValue)
		{
			return false;
		}
		lock (_mtimes)
		{
			return _mtimes.TryGetValue("nemeses.json", out var was) && was == now;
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

	private static object Parse(string f, string[] keep, bool root)
	{
		string p = Path.Combine(_dir, f);
		if (!File.Exists(p))
		{
			return null;
		}
		try
		{
			return root ? LeanJson.ReadRoot(p, keep) : LeanJson.ReadRecords(p, keep);
		}
		catch
		{
			string b = p + ".bak";
			return (!File.Exists(b)) ? null : (root ? LeanJson.ReadRoot(b, keep) : LeanJson.ReadRecords(b, keep));
		}
	}

	private static NemSnap Load(Dictionary<string, DateTime> m)
	{
		NemSnap old = Snap;
		NemSnap s = new NemSnap
		{
			LoadedUtc = DateTime.UtcNow
		};
		if (Parse("world.json", WorldKeys, root: true) is Dictionary<string, object> w)
		{
			s.HasWorld = true;
			if (w.TryGetValue("Control", out var co) && co is Dictionary<string, object> cd)
			{
				foreach (KeyValuePair<string, object> kv4 in cd)
				{
					if (!(kv4.Value is Dictionary<string, object> fd))
					{
						continue;
					}
					Dictionary<string, int> row = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					foreach (KeyValuePair<string, object> f in fd)
					{
						row[f.Key] = ToInt(f.Value, 0);
					}
					s.Control[kv4.Key] = row;
				}
			}
			if (w.TryGetValue("TreasuryRobbedAt", out var tr) && tr is Dictionary<string, object> td)
			{
				foreach (KeyValuePair<string, object> kv3 in td)
				{
					s.TreasuryRobbedAt[kv3.Key] = ToLong(kv3.Value, 0L);
				}
			}
			if (w.TryGetValue("Treasuries", out var ts) && ts is Dictionary<string, object> tsd)
			{
				foreach (KeyValuePair<string, object> kv2 in tsd)
				{
					s.Treasuries[kv2.Key] = kv2.Value as string;
				}
			}
		}
		else if (old != null)
		{
			s.HasWorld = old.HasWorld;
			s.Control = old.Control;
			s.TreasuryRobbedAt = old.TreasuryRobbedAt;
			s.Treasuries = old.Treasuries;
		}
		if (NemUnchanged07522(old, m))
		{
			s.ById = old.ById;
			s.ByHandle = old.ByHandle;
		}
		else if (Parse("nemeses.json", NemKeys, root: false) is IList na)
		{
			bool b = default(bool);
			foreach (object item in na)
			{
				if (!(item is Dictionary<string, object> r3))
				{
					continue;
				}
				string id2 = Str(r3, "Id");
				if (id2 == null)
				{
					continue;
				}
				NemMan obj = new NemMan
				{
					Id = id2,
					Name = Str(r3, "Name"),
					Gang = Low(Str(r3, "Gang")),
					Temper = Low(Str(r3, "Personality")),
					CampId = Str(r3, "CampId"),
					Rank = ToInt(Get(r3, "Rank"), 0),
					Fear = ToInt(Get(r3, "Fear"), -1),
					Hate = ToInt(Get(r3, "Hate"), -1),
					LastHandle = ToInt(Get(r3, "LastHandle"), 0),
					LastModel = (uint)ToLong(Get(r3, "LastHandleModel"), 0L),
					X = ToFloat(Get(r3, "OriginX")),
					Y = ToFloat(Get(r3, "OriginY")),
					Z = ToFloat(Get(r3, "OriginZ"))
				};
				int alive;
				if (r3.ContainsKey("IsAlive"))
				{
					object obj2 = Get(r3, "IsAlive");
					int num;
					if (obj2 is bool)
					{
						b = (bool)obj2;
						num = 1;
					}
					else
					{
						num = 0;
					}
					alive = num & (b ? 1 : 0);
				}
				else
				{
					alive = 1;
				}
				obj.Alive = (byte)alive != 0;
				obj.Personality = Str(r3, "Personality");
				obj.Quirks = StrList(r3, "Quirks");
				obj.Skills = StrList(r3, "Skills");
				NemMan j = obj;
				string st = Str(r3, "Status");
				if (st != null && st.Equals("Dead", StringComparison.OrdinalIgnoreCase))
				{
					j.Alive = false;
				}
				s.ById[id2] = j;
				if (j.LastHandle != 0 && j.Alive)
				{
					s.ByHandle[j.LastHandle] = j;
				}
			}
		}
		else if (old != null)
		{
			s.ById = old.ById;
			s.ByHandle = old.ByHandle;
		}
		if (Parse("fingerprints2.json", PrintKeys, root: false) is Dictionary<string, object> pd)
		{
			bool d2 = default(bool);
			foreach (KeyValuePair<string, object> kv in pd)
			{
				if (!(kv.Value is Dictionary<string, object> r2))
				{
					continue;
				}
				int h = ToInt(Get(r2, "Handle"), 0);
				if (h != 0)
				{
					Dictionary<int, NemPrint> prints = s.Prints;
					NemPrint obj3 = new NemPrint
					{
						Model = ModelOf(Str(r2, "Fp") ?? kv.Key),
						Name = Str(r2, "Name"),
						Temper = Low(Str(r2, "Temper")),
						Affil = Low(Str(r2, "Affil")),
						NemId = Str(r2, "NemesisId"),
						AcqId = Str(r2, "AcqId"),
						Grudge = ToInt(Get(r2, "Grudge"), -1)
					};
					object obj2 = Get(r2, "Dead");
					int num2;
					if (obj2 is bool)
					{
						d2 = (bool)obj2;
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					obj3.Dead = (byte)((uint)num2 & (d2 ? 1u : 0u)) != 0;
					obj3.Town = Str(r2, "Town");
					prints[h] = obj3;
				}
			}
		}
		else if (old != null)
		{
			s.Prints = old.Prints;
		}
		if (Parse("people.json", PeopleKeys, root: false) is IList pa)
		{
			bool d = default(bool);
			bool mt = default(bool);
			foreach (object item2 in pa)
			{
				if (!(item2 is Dictionary<string, object> r))
				{
					continue;
				}
				string id = Str(r, "Id");
				if (id != null)
				{
					Dictionary<string, NemPerson> people = s.People;
					NemPerson obj4 = new NemPerson
					{
						Temper = Low(Str(r, "Temper")),
						Fear = ToInt(Get(r, "Fear"), -1),
						Grudge = ToInt(Get(r, "Grudge"), -1)
					};
					object obj2 = Get(r, "Dead");
					int num3;
					if (obj2 is bool)
					{
						d = (bool)obj2;
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
					obj4.Dead = (byte)((uint)num3 & (d ? 1u : 0u)) != 0;
					obj4.Affil = Low(Str(r, "Affil"));
					obj4.Town = Str(r, "Town");
					obj4.Name = Str(r, "Name");
					obj4.Like = ToInt(Get(r, "Like"), 0);
					obj2 = Get(r, "Met");
					int num4;
					if (obj2 is bool)
					{
						mt = (bool)obj2;
						num4 = 1;
					}
					else
					{
						num4 = 0;
					}
					obj4.Met = (byte)((uint)num4 & (mt ? 1u : 0u)) != 0;
					people[id] = obj4;
				}
			}
		}
		else if (old != null)
		{
			s.People = old.People;
		}
		try
		{
			string ini = ReadShared("state.ini");
			if (ini != null)
			{
				s.HasState = true;
				string sec = "";
				string[] array = ini.Split('\n');
				for (int k = 0; k < array.Length; k++)
				{
					string i = array[k].Trim();
					if (i.StartsWith("["))
					{
						sec = i;
					}
					else if (sec.Equals("[Camps]", StringComparison.OrdinalIgnoreCase) && i.StartsWith("Cleared=", StringComparison.OrdinalIgnoreCase))
					{
						string[] array2 = i.Substring(8).Split(new char[3] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string c in array2)
						{
							s.CampsCleared.Add(c.Trim().Split(':')[0]);
						}
					}
				}
			}
			else if (old != null)
			{
				s.HasState = old.HasState;
				s.CampsCleared = old.CampsCleared;
			}
		}
		catch
		{
			if (old != null)
			{
				s.HasState = old.HasState;
				s.CampsCleared = old.CampsCleared;
			}
		}
		return s;
	}

	public static void Describe(int ped, uint model, out string name, out string temper, out string faction, out int fear, out int grudge, out int rank, out string nemId)
	{
		name = null;
		temper = null;
		faction = null;
		fear = -1;
		grudge = -1;
		rank = 0;
		nemId = null;
		NemSnap s = Snap;
		if (s == null || ped == 0)
		{
			return;
		}
		NemMan nm = null;
		if (s.ByHandle.TryGetValue(ped, out var n0) && n0.Alive && (n0.LastModel == 0 || n0.LastModel == model))
		{
			nm = n0;
		}
		if (s.Prints.TryGetValue(ped, out var pr) && !pr.Dead && (pr.Model == 0 || pr.Model == model))
		{
			name = pr.Name;
			temper = pr.Temper;
			faction = pr.Affil;
			grudge = pr.Grudge;
			if (pr.AcqId != null && s.People.TryGetValue(pr.AcqId, out var pe) && !pe.Dead)
			{
				if (pe.Temper != null)
				{
					temper = pe.Temper;
				}
				if (pe.Fear >= 0)
				{
					fear = pe.Fear;
				}
				if (pe.Grudge >= 0)
				{
					grudge = Math.Max(grudge, pe.Grudge);
				}
			}
			if (nm == null && pr.NemId != null && s.ById.TryGetValue(pr.NemId, out var n) && n.Alive)
			{
				nm = n;
			}
		}
		if (nm != null)
		{
			name = nm.Name ?? name;
			if (nm.Temper != null)
			{
				temper = nm.Temper;
			}
			if (nm.Gang != null)
			{
				faction = nm.Gang;
			}
			if (nm.Fear >= 0)
			{
				fear = nm.Fear;
			}
			rank = nm.Rank;
			nemId = nm.Id;
			if (nm.Hate >= 0)
			{
				grudge = Math.Max(grudge, nm.Hate);
			}
		}
	}

	public static NemInfo Info(int ped, uint model)
	{
		NemInfo i = new NemInfo();
		NemSnap s = Snap;
		if (s == null || ped == 0)
		{
			return i;
		}
		NemMan nm = null;
		if (s.ByHandle.TryGetValue(ped, out var n0) && n0.Alive && (n0.LastModel == 0 || n0.LastModel == model))
		{
			nm = n0;
		}
		if (s.Prints.TryGetValue(ped, out var pr) && !pr.Dead && (pr.Model == 0 || pr.Model == model))
		{
			i.Name = pr.Name;
			i.Temper = pr.Temper;
			i.Faction = pr.Affil;
			i.Grudge = pr.Grudge;
			i.Town = pr.Town;
			if (pr.AcqId != null && s.People.TryGetValue(pr.AcqId, out var pe) && !pe.Dead)
			{
				i.AcqId = pr.AcqId;
				if (pe.Temper != null)
				{
					i.Temper = pe.Temper;
				}
				if (pe.Fear >= 0)
				{
					i.Fear = pe.Fear;
				}
				if (pe.Grudge >= 0)
				{
					i.Grudge = Math.Max(i.Grudge, pe.Grudge);
				}
				if (pe.Affil != null)
				{
					i.Faction = pe.Affil;
				}
				if (pe.Town != null)
				{
					i.Town = pe.Town;
				}
				if (i.Name == null)
				{
					i.Name = pe.Name;
				}
				i.Like = pe.Like;
				i.Met = pe.Met;
			}
			if (nm == null && pr.NemId != null && s.ById.TryGetValue(pr.NemId, out var n) && n.Alive)
			{
				nm = n;
			}
		}
		if (nm != null)
		{
			i.Name = nm.Name ?? i.Name;
			if (nm.Temper != null)
			{
				i.Temper = nm.Temper;
			}
			if (nm.Gang != null)
			{
				i.Faction = nm.Gang;
			}
			if (nm.Fear >= 0)
			{
				i.Fear = nm.Fear;
			}
			i.Rank = nm.Rank;
			i.NemId = nm.Id;
			if (nm.Hate >= 0)
			{
				i.Grudge = Math.Max(i.Grudge, nm.Hate);
			}
			i.Quirks = nm.Quirks ?? i.Quirks;
			i.Skills = nm.Skills ?? i.Skills;
		}
		return i;
	}

	private static List<string> StrList(Dictionary<string, object> r, string k)
	{
		List<string> i = new List<string>();
		if (r.TryGetValue(k, out var v) && v is IEnumerable e && !(v is string))
		{
			foreach (object o in e)
			{
				if (o != null)
				{
					string t = Convert.ToString(o, CultureInfo.InvariantCulture).Trim();
					if (t.Length > 0)
					{
						i.Add(t);
					}
				}
			}
		}
		return i;
	}

	private static uint ModelOf(string fp)
	{
		if (string.IsNullOrEmpty(fp))
		{
			return 0u;
		}
		int dash = fp.IndexOf('-');
		if (!uint.TryParse((dash > 0) ? fp.Substring(0, dash) : fp, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var mm))
		{
			return 0u;
		}
		return mm;
	}

	private static object Get(Dictionary<string, object> r, string k)
	{
		if (!r.TryGetValue(k, out var v))
		{
			return null;
		}
		return v;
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

	public static int ToInt(object v, int d)
	{
		try
		{
			return (v == null) ? d : ((int)Math.Max(-2147483648.0, Math.Min(2147483647.0, Convert.ToDouble(v, CultureInfo.InvariantCulture))));
		}
		catch
		{
			return d;
		}
	}

	public static long ToLong(object v, long d)
	{
		try
		{
			return (v == null) ? d : Convert.ToInt64(Convert.ToDouble(v, CultureInfo.InvariantCulture));
		}
		catch
		{
			return d;
		}
	}

	private static float ToFloat(object v)
	{
		try
		{
			return (v == null) ? 0f : ((float)Convert.ToDouble(v, CultureInfo.InvariantCulture));
		}
		catch
		{
			return 0f;
		}
	}
}
