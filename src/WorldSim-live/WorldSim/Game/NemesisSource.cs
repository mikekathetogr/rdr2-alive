// Read-only view of Nemesis' district Control table (the one owner of town influence while Nemesis runs).
// Same access Outfit uses (NemesisSystem.OutfitTurf.Mod -> ControlMap). WorldSim only COPIES rows, every
// NemesisReadSeconds, on the script thread; it never writes into Nemesis and never calls its methods.
using System;
using System.Collections.Generic;
using System.Reflection;
using WorldSim.Core;

namespace WorldSim.Game;

internal sealed class NemesisSource : IInfluenceSource
{
	private object _mod;
	private PropertyInfo _pControl;
	private int _nextLook, _nextRead, _lastOkAt = int.MinValue / 2;
	private readonly int _readMs;
	private readonly List<string> _districts;
	private readonly Dictionary<string, Dictionary<string, int>> _cache = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
	public int Reads, Fails, Looks;
	public string LastError = "", Version = "";

	public NemesisSource(int readSeconds, IEnumerable<string> districts)
	{
		_readMs = Math.Max(1000, readSeconds * 1000);
		_districts = new List<string>(districts);
	}

	public string Name => "Nemesis";
	public bool Found => _mod != null;
	public bool Available { get; private set; }

	public Dictionary<string, int> Row(string district)
	{
		return district != null && _cache.TryGetValue(district, out var r) ? Influence.Copy(r) : null;
	}

	/// call every frame; does real work only every few seconds
	public void Update(int now)
	{
		if (_mod == null)
		{
			if (now < _nextLook) { Available = false; return; }
			_nextLook = now + 3000; Looks++;
			_mod = FindMod(out _pControl);
			if (_mod == null) { Available = false; return; }
			Log.Info("NEMESIS found (" + Version + "): reading its district Control table, read only, every " + _readMs / 1000 + " s");
			_nextRead = 0;
		}
		if (now < _nextRead) return;
		_nextRead = now + _readMs;
		try
		{
			var map = _pControl.GetValue(_mod, null) as Dictionary<string, Dictionary<string, int>>;
			if (map == null) { Available = now - _lastOkAt < _readMs * 3; return; }
			foreach (var d in _districts)
			{
				if (map.TryGetValue(d, out var row) && row != null)
				{
					var copy = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					foreach (var kv in row) copy[kv.Key] = kv.Value < 0 ? 0 : (kv.Value > 100 ? 100 : kv.Value);
					_cache[d] = copy;
				}
				else _cache.Remove(d);
			}
			Reads++; _lastOkAt = now; Available = true;
		}
		catch (Exception ex)
		{
			Fails++; LastError = ex.GetType().Name + ": " + ex.Message;
			Available = now - _lastOkAt < _readMs * 3;      // one bad read (table busy) is not "Nemesis gone"
			if (Fails % 20 == 1) Log.Error("NEMESIS read failed (" + Fails + "): " + LastError);
			if (ex is TargetException || ex is NullReferenceException) { _mod = null; Available = false; }
		}
	}

	private object FindMod(out PropertyInfo control)
	{
		control = null;
		const BindingFlags st = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		const BindingFlags inst = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
		{
			Type t;
			try { t = a.GetType("NemesisSystem.OutfitTurf", false); } catch { continue; }
			if (t == null) continue;
			object m = null;
			try { m = t.GetProperty("Mod", st)?.GetValue(null, null) ?? t.GetField("_mod", st)?.GetValue(null); } catch { }
			if (m == null) continue;
			control = m.GetType().GetProperty("ControlMap", inst);
			if (control == null) { LastError = "NemesisMod has no ControlMap (version too old?)"; continue; }
			try { Version = a.GetName().Version.ToString(); } catch { }
			return m;
		}
		return null;
	}
}
