using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TestBench;

internal static class DspReg
{
	public static string Session = DespawnCore.NewSession();

	public static readonly Dictionary<int, DespawnCore.Rec> Mine = new Dictionary<int, DespawnCore.Rec>();

	public static List<DespawnCore.Rec> Old = new List<DespawnCore.Rec>();

	private static string _path;

	private static readonly object _lock = new object();

	public static void Init(string dir)
	{
		try
		{
			if (string.IsNullOrEmpty(dir))
			{
				return;
			}
			_path = Path.Combine(dir, "TestBench-spawns.txt");
			List<DespawnCore.Rec> list = (File.Exists(_path) ? DespawnCore.ParseAll(File.ReadAllLines(_path), DespawnCore.RegCap) : new List<DespawnCore.Rec>());
			lock (_lock)
			{
				Old = list.Where((DespawnCore.Rec r) => r.Session != Session).ToList();
			}
			Save(list);
			Log.Info("[DESPAWN] registry " + _path + ": " + Old.Count + " record(s) from earlier sessions, session " + Session + " Enabled=" + DespawnCore.Enabled + " OldSessions=" + DespawnCore.OldSessions + " MatchM=" + DespawnCore.MatchM + " MaxPerRun=" + DespawnCore.MaxPerRun);
		}
		catch (Exception ex)
		{
			Log.Error("[DESPAWN] registry init: " + ex.Message);
		}
	}

	public static void Note(int ped, uint model, float x, float y, float z)
	{
		try
		{
			if (ped == 0 || !DespawnCore.Enabled)
			{
				return;
			}
			DespawnCore.Rec rec = new DespawnCore.Rec
			{
				Session = Session,
				Ped = ped,
				Model = model,
				X = x,
				Y = y,
				Z = z,
				Utc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
			};
			lock (_lock)
			{
				Mine[ped] = rec;
				if (Mine.Count > 400)
				{
					foreach (int item in Mine.Keys.Take(100).ToList())
					{
						Mine.Remove(item);
					}
				}
			}
			if (_path != null)
			{
				File.AppendAllText(_path, DespawnCore.FormatRec(rec) + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	public static void Forget(int ped, bool rewrite)
	{
		lock (_lock)
		{
			Mine.Remove(ped);
		}
		if (rewrite)
		{
			SaveCurrent();
		}
	}

	public static void ForgetOld(DespawnCore.Rec r)
	{
		lock (_lock)
		{
			Old.Remove(r);
		}
	}

	public static void SaveCurrent()
	{
		List<DespawnCore.Rec> all;
		lock (_lock)
		{
			all = Old.Concat(Mine.Values).ToList();
		}
		Save(all);
	}

	private static void Save(List<DespawnCore.Rec> all)
	{
		try
		{
			if (_path != null)
			{
				File.WriteAllLines(_path, all.Select(DespawnCore.FormatRec).ToArray());
			}
		}
		catch
		{
		}
	}
}
