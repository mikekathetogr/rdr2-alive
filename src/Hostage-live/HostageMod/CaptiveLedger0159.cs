using System;
using System.Collections.Generic;
using System.Linq;

namespace HostageMod;

// 0.6.159 (OWNERSHIP.md: Hostage owns the captive lifecycle; Mike 13 Dec Q66/Q70 "i captured one of their lieutenants and he
// is nowhere to be seen ... BRO I CAPTURED HIM ALIVE").
// One ledger of every captive: captured -> bound -> escorted -> caged | released | escaped | dead | lost.
//  - Bus HostageMod.v1.CaptiveState(id, ped, name, state, where) -> "ok" (or a warning). Outfit reports every escort and
//    cage captive every 5 s and on every change.
//  - Self-check: a captive still "escorted"/"caged" that nobody has reported for 30 s, without a released/escaped/dead
//    change, is logged [CAPTIVELOST] and you're told on screen: "Lost track of <name> (<where>) - check F2".
//  - The same id reported under a different name is logged [NAMEMISMATCH] (the first name stays).
//  - Bus HostageMod.v1.CaptiveList -> "name|where" lines for F2 (lost / escaped captives, newest first).
//  - Hostage's own held men are logged [CAPTIVE] when they start or stop being held, so a drop is always visible.
// Kill switch: Hostage.ini [Captives] Ledger=false.
internal static class CaptiveLedger0159
{
	internal static bool On = true;

	private sealed class Row
	{
		public string Id;

		public int Ped;

		public string Name;

		public string State;

		public string Where;

		public int SeenAt;

		public int ChangedAt;

		public bool Flagged;
	}

	private static readonly object L = new object();

	private static readonly Dictionary<string, Row> _rows = new Dictionary<string, Row>();

	private static readonly List<string> _gone = new List<string>();

	private static bool _reg;

	private static int _nextCheck;

	private static Dictionary<int, string> _lastHeld = new Dictionary<int, string>();

	internal static Action<string> Tell;

	internal static int Lost;

	private static bool Active(string s)
	{
		return s == "captured" || s == "bound" || s == "escorted" || s == "caged";
	}

	internal static void Register()
	{
		if (_reg)
		{
			return;
		}
		_reg = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.CaptiveState", new Func<string, int, string, string, string, string>(State));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.CaptiveList", new Func<string[]>(List));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.CaptiveLedger.Version", "hostage-ledger 0.6.159");
			Log.Info("[OWNERCHECK] captive ledger up: HostageMod.v1.CaptiveState / CaptiveList (Hostage owns captives)");
		}
		catch
		{
		}
	}

	internal static string State(string id, int ped, string name, string state, string where)
	{
		if (!On || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(state))
		{
			return "off";
		}
		state = state.ToLowerInvariant();
		int now = Environment.TickCount;
		string warn = "ok";
		string say = null;
		lock (L)
		{
			if (!_rows.TryGetValue(id, out var r))
			{
				r = new Row
				{
					Id = id,
					Name = name,
					State = state,
					Where = where,
					Ped = ped,
					SeenAt = now,
					ChangedAt = now
				};
				_rows[id] = r;
				if (state != "beat")
				{
					Log.Info("[CAPTIVE] " + name + " (" + id + "): " + state + " - " + where);
				}
				if (state == "lost")
				{
					say = name + " was lost: " + where + ".";
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(name) && name != "?" && !string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					Log.Info("[NAMEMISMATCH] captive " + id + ": was '" + r.Name + "', now reported as '" + name + "' - keeping '" + r.Name + "'");
					warn = "name kept: " + r.Name;
				}
				if (r.State != state)
				{
					Log.Info("[CAPTIVE] " + r.Name + " (" + id + "): " + r.State + " -> " + state + " - " + where);
					if (state == "lost" && Active(r.State))
					{
						say = r.Name + " was lost: " + where + ".";
					}
					r.ChangedAt = now;
					if (r.Flagged && Active(state))
					{
						say = r.Name + " is accounted for again (" + where + ").";
						r.Flagged = false;
					}
				}
				r.State = state;
				r.Where = where;
				if (ped != 0)
				{
					r.Ped = ped;
				}
				r.SeenAt = now;
			}
			if (state == "lost" || state == "escaped")
			{
				_gone.Insert(0, r.Name + "|" + state + " - " + where);
				if (_gone.Count > 12)
				{
					_gone.RemoveAt(_gone.Count - 1);
				}
			}
		}
		if (say != null)
		{
			TellSafe(say);
		}
		return warn;
	}

	internal static string[] List()
	{
		lock (L)
		{
			return _gone.ToArray();
		}
	}

	private static void TellSafe(string s)
	{
		try
		{
			Tell?.Invoke(s);
		}
		catch
		{
		}
	}

	internal static void Tick(Dictionary<int, string> heldNow, Func<int, string> nameOf)
	{
		if (!On)
		{
			return;
		}
		int now = Environment.TickCount;
		try
		{
			if (heldNow != null)
			{
				foreach (KeyValuePair<int, string> kv in heldNow)
				{
					if (!_lastHeld.ContainsKey(kv.Key))
					{
						Log.Info("[CAPTIVE] hostage ped " + kv.Key + " " + (nameOf?.Invoke(kv.Key) ?? "?") + ": held (" + kv.Value + ")");
					}
				}
				foreach (KeyValuePair<int, string> kv2 in _lastHeld)
				{
					if (!heldNow.ContainsKey(kv2.Key))
					{
						Log.Info("[CAPTIVE] hostage ped " + kv2.Key + " " + (nameOf?.Invoke(kv2.Key) ?? "?") + ": no longer held (was " + kv2.Value + ")");
					}
				}
				_lastHeld = new Dictionary<int, string>(heldNow);
			}
		}
		catch
		{
		}
		if (now - _nextCheck < 0)
		{
			return;
		}
		_nextCheck = now + 5000;
		List<string> says = new List<string>();
		lock (L)
		{
			// Only judge a captive lost while his reporter is still reporting others (a paused mod is not a lost man).
			Dictionary<string, int> latest = new Dictionary<string, int>();
			foreach (Row r0 in _rows.Values)
			{
				string src0 = (r0.Id.IndexOf(':') > 0) ? r0.Id.Substring(0, r0.Id.IndexOf(':')) : "?";
				if (!latest.TryGetValue(src0, out var at0) || r0.SeenAt - at0 > 0)
				{
					latest[src0] = r0.SeenAt;
				}
			}
			foreach (Row r in _rows.Values)
			{
				if (!Active(r.State) || r.Flagged)
				{
					continue;
				}
				string src = (r.Id.IndexOf(':') > 0) ? r.Id.Substring(0, r.Id.IndexOf(':')) : "?";
				if (!latest.TryGetValue(src, out var srcAt) || now - srcAt > 10000)
				{
					continue;
				}
				if (now - r.SeenAt > 30000)
				{
					r.Flagged = true;
					Lost++;
					Log.Info("[CAPTIVELOST] " + r.Name + " (" + r.Id + ") last " + r.State + " - " + r.Where + " - nobody has reported him for " + (now - r.SeenAt) / 1000 + " s and he was never released, freed or killed");
					_gone.Insert(0, r.Name + "|lost track - last " + r.State + ", " + r.Where);
					if (_gone.Count > 12)
					{
						_gone.RemoveAt(_gone.Count - 1);
					}
					says.Add("Lost track of " + r.Name + " (" + r.Where + ") - check F2 Human resources.");
				}
			}
			foreach (string k in _rows.Where((KeyValuePair<string, Row> x) => !Active(x.Value.State) && now - x.Value.ChangedAt > 600000).Select((KeyValuePair<string, Row> x) => x.Key).ToList())
			{
				_rows.Remove(k);
			}
		}
		foreach (string s in says)
		{
			TellSafe(s);
		}
	}
}
