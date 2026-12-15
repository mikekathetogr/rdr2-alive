using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace OutfitMod;

internal static class SquadCore
{
	public const int Version = 1;

	private static readonly string[] A = new string[10] { "Ashby", "Boone", "Calloway", "Dempsey", "Hollis", "Kincaid", "Loomis", "Stiles", "Whitlock", "Garrity" };

	private static readonly string[] B = new string[8] { "Riders", "Guns", "Outriders", "Boys", "Wagon Guard", "Shotguns", "Pickets", "Escort" };

	private static readonly string[] SetKeys = new string[4] { "v", "seed", "nextId", "items" };

	private static readonly string[] ItemKeys = new string[6] { "id", "name", "nameKind", "leaderId", "ids", "formedDay" };

	public static int PoolSize => A.Length * B.Length;

	public static string PoolName(int i)
	{
		i = (i % PoolSize + PoolSize) % PoolSize;
		return "The " + A[i % A.Length] + " " + B[i / A.Length];
	}

	public static int ClampSquads(int v)
	{
		return Math.Max(1, Math.Min(4, v));
	}

	public static int ClampMen(int v)
	{
		return Math.Max(1, Math.Min(5, v));
	}

	public static ulong Mix(ulong z)
	{
		z += 11400714819323198485uL;
		z = (z ^ (z >> 30)) * 13787848793156543929uL;
		z = (z ^ (z >> 27)) * 10723151780598845931uL;
		return z ^ (z >> 31);
	}

	public static uint Fnv1a(string s)
	{
		uint h = 2166136261u;
		string text = s ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		return h;
	}

	public static bool Held(string st)
	{
		return st == "held";
	}

	public static bool Able(string st)
	{
		if (st != "held" && st != "recovering")
		{
			return st != "dead";
		}
		return false;
	}

	public static bool Away(string st)
	{
		if (!(st == "held") && !(st == "posted"))
		{
			return st == "enroute";
		}
		return true;
	}

	public static string Tag(string st, string place)
	{
		switch (st)
		{
		case "held":
			return "(held)";
		case "recovering":
			return "(recovering)";
		case "posted":
			if (!string.IsNullOrEmpty(place))
			{
				return "(posted: " + place + ")";
			}
			return "(posted)";
		case "enroute":
			if (!string.IsNullOrEmpty(place))
			{
				return "(riding to " + place + ")";
			}
			return "(riding to a post)";
		case "onjob":
			return "(out on a hit)";
		case "onfavor":
			return "(out on a favour)";
		case "spying":
			return "(spying)";
		case "snatching":
			return "(taking a family)";
		case "caravan":
			return "(hitting a caravan)";
		case "patrol":
			return "(riding patrol)";
		case "posse":
			return "with you";
		case "coming":
			return "riding in";
		case "home":
			return "at camp";
		default:
			return st ?? "";
		}
	}

	public static string CleanName(string s, int maxLen)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder sb = new StringBuilder();
		foreach (char c in s)
		{
			if (char.IsLetterOrDigit(c) || c == ' ' || c == '\'' || c == '-')
			{
				sb.Append(c);
			}
		}
		string t = string.Join(" ", sb.ToString().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
		int max = Math.Max(1, maxLen);
		if (t.Length <= max)
		{
			return t;
		}
		return t.Substring(0, max).TrimEnd();
	}

	public static bool Taken(SqSet s, string name, SqItem except = null)
	{
		return s.Items.Any((SqItem i) => i != except && string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));
	}

	public static List<string> ParseCustom(string pipe, int maxLen)
	{
		return (from x in (pipe ?? "").Split('|')
			select CleanName(x, maxLen) into x
			where x.Length > 0
			select x).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static string DefaultName(SqSet s, string nemName, int maxLen, out string kind)
	{
		kind = "auto";
		string nn = CleanName(nemName, maxLen);
		if (nn.Length > 0 && !Taken(s, nn))
		{
			kind = "auto";
			return nn;
		}
		int k = PoolSize;
		int start = (int)(Mix((ulong)(s.Seed ^ (s.Items.Count + 1))) % (ulong)k);
		for (int j = 0; j < k; j++)
		{
			string p2 = PoolName(start + j * 3);
			if (!Taken(s, p2))
			{
				return CleanName(p2, maxLen);
			}
		}
		for (int i = 1; i < 100; i++)
		{
			string p = "Squad " + (s.Items.Count + i);
			if (!Taken(s, p))
			{
				return p;
			}
		}
		return "Squad " + s.NextId;
	}

	public static List<(string name, string kind)> Suggestions(SqSet s, SqItem it, IEnumerable<string> nem, IEnumerable<string> custom, int maxLen, int page, int count)
	{
		List<(string, string)> all = new List<(string, string)>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in nem ?? Enumerable.Empty<string>())
		{
			Add(item, "pick");
		}
		foreach (string item2 in custom ?? Enumerable.Empty<string>())
		{
			Add(item2, "custom");
		}
		int start = (int)(Mix((ulong)s.Seed ^ 0xA5A5uL ^ ((it != null) ? Fnv1a(it.Id) : 0u)) % (ulong)PoolSize);
		for (int i = 0; i < PoolSize; i++)
		{
			Add(PoolName(start + i * 3), "pick");
		}
		if (all.Count == 0)
		{
			return new List<(string, string)>();
		}
		int pages = (all.Count + count - 1) / count;
		int p = (page % pages + pages) % pages;
		return all.Skip(p * count).Take(count).ToList();
		void Add(string n, string k)
		{
			n = CleanName(n, maxLen);
			if (n.Length != 0 && !Taken(s, n) && seen.Add(n))
			{
				all.Add((n, k));
			}
		}
	}

	public static string Rename(SqSet s, SqItem it, string name, string kind, int maxLen)
	{
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		if (it == null || !s.Items.Contains(it))
		{
			return "no:That squad is gone.";
		}
		string i = CleanName(name, maxLen);
		if (i.Length == 0)
		{
			return "no:That name is empty.";
		}
		if (Taken(s, i, it))
		{
			return "no:Another squad is already called " + i + ".";
		}
		string old = it.Name;
		it.Name = i;
		it.NameKind = ((kind == "custom") ? "custom" : "pick");
		return "ok:" + old + " is now " + i + ".";
	}

	public static string Form(SqSet s, int maxSquads, string nemName, int maxLen, int day, out SqItem made)
	{
		made = null;
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		int max = ClampSquads(maxSquads);
		if (s.Items.Count >= max)
		{
			return "no:You already have " + max + " squads.";
		}
		string kind;
		string name = DefaultName(s, nemName, maxLen, out kind);
		made = new SqItem
		{
			Id = "S" + s.NextId,
			Name = name,
			NameKind = kind,
			FormedDay = day
		};
		s.NextId++;
		s.Items.Add(made);
		return "ok:" + name + " formed.";
	}

	public static string Disband(SqSet s, SqItem it)
	{
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		if (it == null || !s.Items.Remove(it))
		{
			return "no:That squad is gone.";
		}
		return "ok:" + it.Name + " disbanded (" + it.Ids.Count + " men freed).";
	}

	public static string Add(SqSet s, SqItem it, SqMan m, int maxMen, bool allowPosted, Func<string, SqMan> roster)
	{
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		if (it == null || !s.Items.Contains(it))
		{
			return "no:That squad is gone.";
		}
		if (m == null || m.State == "dead")
		{
			return "no:He is no longer with you.";
		}
		if (it.Ids.Contains(m.Id))
		{
			return "no:" + m.Name + " is already in " + it.Name + ".";
		}
		if (!allowPosted && (m.State == "posted" || m.State == "enroute"))
		{
			return "no:" + m.Name + " is posted - posted men can't join a squad (AllowPostedMen=false).";
		}
		int max = ClampMen(maxMen);
		if (it.Ids.Count >= max)
		{
			return "no:" + it.Name + " is full (" + max + ").";
		}
		SqItem from = s.Of(m.Id);
		if (from != null)
		{
			from.Ids.Remove(m.Id);
			if (from.LeaderId == m.Id)
			{
				from.LeaderId = PickLeader(from, roster);
			}
		}
		it.Ids.Add(m.Id);
		if (string.IsNullOrEmpty(it.LeaderId) || !it.Ids.Contains(it.LeaderId))
		{
			it.LeaderId = m.Id;
		}
		if (from == null)
		{
			return "ok:" + m.Name + " joins " + it.Name + ".";
		}
		return "ok:" + m.Name + " moves from " + from.Name + " to " + it.Name + ".";
	}

	public static string Remove(SqSet s, SqItem it, string manId, string manName, Func<string, SqMan> roster)
	{
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		if (it == null || !it.Ids.Remove(manId))
		{
			return "no:" + manName + " is not in that squad.";
		}
		if (it.LeaderId == manId)
		{
			it.LeaderId = PickLeader(it, roster);
		}
		return "ok:" + manName + " leaves " + it.Name + ".";
	}

	public static string MakeLeader(SqSet s, SqItem it, SqMan m)
	{
		if (s.Frozen)
		{
			return "no:Squads are read-only (saved by a newer Outfit).";
		}
		if (it == null || m == null || !it.Ids.Contains(m.Id))
		{
			return "no:He is not in that squad.";
		}
		if (it.LeaderId == m.Id)
		{
			return "no:" + m.Name + " already leads " + it.Name + ".";
		}
		if (Held(m.State))
		{
			return "no:" + m.Name + " is held - a held man can't lead.";
		}
		it.LeaderId = m.Id;
		return "ok:" + m.Name + " now leads " + it.Name + ".";
	}

	public static string PickLeader(SqItem it, Func<string, SqMan> roster)
	{
		if (it == null || it.Ids.Count == 0)
		{
			return "";
		}
		List<(string id, int i, SqMan m)> men = it.Ids.Select((string id, int i) => (id: id, i: i, m: roster?.Invoke(id))).ToList();
		List<(string id, int i, SqMan m)> able = (from x in men
			where x.m != null && Able(x.m.State)
			orderby x.m.Loyalty descending, x.i
			select x).ToList();
		if (able.Count > 0)
		{
			return able[0].Item1;
		}
		return (from x in men
			orderby x.m?.Loyalty ?? (-1) descending, x.i
			select x).ToList()[0].Item1;
	}

	public static int FixLeaders(SqSet s, Func<string, SqMan> roster)
	{
		int i = 0;
		foreach (SqItem it in s.Items)
		{
			string cur = it.LeaderId ?? "";
			string want = cur;
			if (it.Ids.Count == 0)
			{
				want = "";
			}
			else if (!it.Ids.Contains(cur))
			{
				want = PickLeader(it, roster);
			}
			else
			{
				SqMan lm = roster?.Invoke(cur);
				bool anyAble = it.Ids.Any(delegate(string id)
				{
					SqMan sqMan = roster?.Invoke(id);
					return sqMan != null && Able(sqMan.State);
				});
				if (lm != null && !Able(lm.State) && anyAble)
				{
					want = PickLeader(it, roster);
				}
			}
			if (want != cur)
			{
				it.LeaderId = want;
				i++;
			}
		}
		return i;
	}

	public static string OnManGone(SqSet s, string manId, string reason, Func<string, SqMan> roster)
	{
		if (s.Frozen)
		{
			return null;
		}
		SqItem it = s.Of(manId);
		if (it == null)
		{
			return null;
		}
		it.Ids.Remove(manId);
		if (it.LeaderId == manId)
		{
			it.LeaderId = PickLeader(it, roster);
		}
		return it.Id;
	}

	public static int Sweep(SqSet s, IList<SqMan> roster, bool rosterReady, List<string> removed = null)
	{
		if (s.Frozen)
		{
			return 0;
		}
		if (!s.Items.Any((SqItem i) => i.Ids.Count > 0))
		{
			return 0;
		}
		if (!rosterReady || roster == null || roster.Count == 0)
		{
			return -1;
		}
		Dictionary<string, SqMan> live = new Dictionary<string, SqMan>();
		foreach (SqMan k in roster)
		{
			if (k != null && k.Id != null && !live.ContainsKey(k.Id))
			{
				live[k.Id] = k;
			}
		}
		int l = 0;
		foreach (SqItem it in s.Items)
		{
			foreach (string id2 in it.Ids.ToList())
			{
				if (!live.TryGetValue(id2, out var j) || j.State == "dead")
				{
					it.Ids.Remove(id2);
					l++;
					removed?.Add(id2);
				}
			}
		}
		if (l > 0)
		{
			FixLeaders(s, (string id) => (!live.TryGetValue(id, out var value)) ? null : value);
		}
		return l;
	}

	private static int Int(object o, int def)
	{
		try
		{
			return (o == null) ? def : Convert.ToInt32(o, CultureInfo.InvariantCulture);
		}
		catch
		{
			return def;
		}
	}

	private static string Str(object o)
	{
		object obj = o as string;
		if (obj == null)
		{
			if (o != null)
			{
				return Convert.ToString(o, CultureInfo.InvariantCulture);
			}
			obj = "";
		}
		return (string)obj;
	}

	private static IEnumerable<object> List(object o)
	{
		if (!(o is IEnumerable e) || o is string)
		{
			return Enumerable.Empty<object>();
		}
		return e.Cast<object>();
	}

	public static SqSet Load(object raw, uint newSeed, int maxLen, Action<string> log, out bool migrated)
	{
		migrated = false;
		if (raw == null)
		{
			migrated = true;
			log?.Invoke("migrate none -> v1 (0 squads)");
			return new SqSet
			{
				Seed = ((newSeed == 0) ? 1u : newSeed)
			};
		}
		if (!(raw is IDictionary<string, object> d))
		{
			log?.Invoke("WARN squads block unreadable, started empty: " + Str(raw));
			migrated = true;
			return new SqSet
			{
				Seed = ((newSeed == 0) ? 1u : newSeed)
			};
		}
		try
		{
			SqSet s = new SqSet();
			s.V = Int(d.TryGetValue("v", out var v) ? v : null, 1);
			long seed = 0L;
			try
			{
				seed = ((d.TryGetValue("seed", out var sd) && sd != null) ? Convert.ToInt64(sd, CultureInfo.InvariantCulture) : 0);
			}
			catch
			{
			}
			s.Seed = (uint)((seed != 0L) ? seed : ((newSeed == 0) ? 1u : newSeed));
			s.NextId = Math.Max(1, Int(d.TryGetValue("nextId", out var ni) ? ni : null, 1));
			foreach (KeyValuePair<string, object> kv2 in d)
			{
				if (!SetKeys.Contains(kv2.Key))
				{
					s.Extra[kv2.Key] = kv2.Value;
				}
			}
			HashSet<string> seenMen = new HashSet<string>();
			HashSet<string> seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			object its;
			foreach (object item in List(d.TryGetValue("items", out its) ? its : null))
			{
				if (!(item is IDictionary<string, object> e))
				{
					continue;
				}
				object a;
				object b;
				object c;
				object i;
				object f;
				SqItem it = new SqItem
				{
					Id = Str(e.TryGetValue("id", out a) ? a : null),
					Name = Str(e.TryGetValue("name", out b) ? b : null),
					NameKind = Str(e.TryGetValue("nameKind", out c) ? c : null),
					LeaderId = Str(e.TryGetValue("leaderId", out i) ? i : null),
					FormedDay = Int(e.TryGetValue("formedDay", out f) ? f : null, 0)
				};
				if (string.IsNullOrEmpty(it.NameKind))
				{
					it.NameKind = "auto";
				}
				foreach (KeyValuePair<string, object> kv in e)
				{
					if (!ItemKeys.Contains(kv.Key))
					{
						it.Extra[kv.Key] = kv.Value;
					}
				}
				if (string.IsNullOrEmpty(it.Id) || s.Items.Any((SqItem x) => x.Id == it.Id))
				{
					log?.Invoke("WARN squad without a unique id dropped: " + it.Name);
					continue;
				}
				if (s.V <= 1)
				{
					string cn = CleanName(it.Name, maxLen);
					it.Name = ((cn.Length == 0) ? ("Squad " + it.Id) : cn);
				}
				if (!seenNames.Add(it.Name))
				{
					log?.Invoke("WARN duplicate squad name " + it.Name + " kept on " + it.Id);
				}
				object ids;
				foreach (object item2 in List(e.TryGetValue("ids", out ids) ? ids : null))
				{
					string mid = Str(item2);
					if (!string.IsNullOrEmpty(mid))
					{
						if (!seenMen.Add(mid))
						{
							log?.Invoke("WARN man " + mid + " in two squads: kept in the first, dropped from " + it.Id);
						}
						else
						{
							it.Ids.Add(mid);
						}
					}
				}
				int idn = ((it.Id.Length > 1 && it.Id[0] == 'S') ? Int(it.Id.Substring(1), 0) : 0);
				if (idn >= s.NextId)
				{
					s.NextId = idn + 1;
				}
				if (!it.Ids.Contains(it.LeaderId))
				{
					it.LeaderId = ((it.Ids.Count > 0) ? it.Ids[0] : "");
				}
				s.Items.Add(it);
			}
			if (s.V > 1)
			{
				s.Frozen = true;
				log?.Invoke("WARN squads v=" + s.V + " newer than " + 1 + ", squads frozen");
			}
			return s;
		}
		catch (Exception ex)
		{
			log?.Invoke("WARN squads block unreadable, started empty: " + ex.Message);
			migrated = true;
			return new SqSet
			{
				Seed = ((newSeed == 0) ? 1u : newSeed)
			};
		}
	}

	public static Dictionary<string, object> Save(SqSet s, object original)
	{
		if (s.Frozen && original is Dictionary<string, object> keep)
		{
			return keep;
		}
		Dictionary<string, object> d = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> kv2 in s.Extra)
		{
			d[kv2.Key] = kv2.Value;
		}
		d["v"] = Math.Max(1, s.V);
		d["seed"] = (long)s.Seed;
		d["nextId"] = s.NextId;
		List<object> items = new List<object>();
		foreach (SqItem it in s.Items)
		{
			Dictionary<string, object> e = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> kv in it.Extra)
			{
				e[kv.Key] = kv.Value;
			}
			e["id"] = it.Id;
			e["name"] = it.Name;
			e["nameKind"] = it.NameKind;
			e["leaderId"] = it.LeaderId ?? "";
			e["ids"] = it.Ids.Cast<object>().ToList();
			e["formedDay"] = it.FormedDay;
			items.Add(e);
		}
		d["items"] = items;
		return d;
	}

	private static string Bc(string x)
	{
		return (x ?? "").Replace("|", " ").Replace("\n", " ").Replace("\r", " ");
	}

	public static string Bus(SqSet s, Func<string, SqMan> roster, string key, int maxSquads, int maxMen)
	{
		try
		{
			IEnumerable<SqItem> pick = s.Items;
			if (!string.IsNullOrEmpty(key))
			{
				SqItem one = s.Items.FirstOrDefault((SqItem i) => i.Id == key) ?? s.Items.FirstOrDefault((SqItem i) => string.Equals(i.Name, key, StringComparison.Ordinal));
				if (one == null)
				{
					return "";
				}
				pick = new SqItem[1] { one };
			}
			StringBuilder sb = new StringBuilder();
			List<SqItem> list = pick.ToList();
			sb.Append("V|1|").Append(list.Count).Append('|')
				.Append(ClampSquads(maxSquads))
				.Append('x')
				.Append(ClampMen(maxMen));
			foreach (SqItem it in list)
			{
				List<(string id, SqMan m)> list2 = it.Ids.Select((string id) => (id: id, m: roster?.Invoke(id))).ToList();
				int able = list2.Count(((string id, SqMan m) x) => x.m != null && Able(x.m.State));
				int away = list2.Count(((string id, SqMan m) x) => x.m != null && Away(x.m.State));
				sb.Append('\n').Append("S|").Append(Bc(it.Id))
					.Append('|')
					.Append(Bc(it.Name))
					.Append('|')
					.Append(Bc(it.LeaderId))
					.Append('|')
					.Append(it.Ids.Count)
					.Append('|')
					.Append(able)
					.Append('|')
					.Append(away);
				foreach (var x2 in list2)
				{
					sb.Append('\n').Append("M|").Append(Bc(it.Id))
						.Append('|')
						.Append(Bc(x2.id))
						.Append('|')
						.Append(Bc(x2.m?.Name ?? "?"))
						.Append('|')
						.Append(Bc(x2.m?.State ?? "gone"))
						.Append('|')
						.Append(x2.m?.Loyalty ?? 0)
						.Append('|')
						.Append((x2.id == it.LeaderId) ? 1 : 0);
				}
			}
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	public static string Msg(string r)
	{
		if (r != null)
		{
			if (r.Length <= 3 || (!r.StartsWith("ok:") && !r.StartsWith("no:")))
			{
				return r;
			}
			return r.Substring(3);
		}
		return "";
	}
}
