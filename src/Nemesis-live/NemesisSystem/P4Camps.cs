using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace NemesisSystem;

internal static class P4Camps
{
	private static string _text = "";

	private static bool _up;

	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	internal static int Builds;

	internal static int Sites;

	internal static int Known;

	internal static string Read()
	{
		return _text ?? "";
	}

	private static bool On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt < 20000)
		{
			return _on;
		}
		_cfgAt = tickCount;
		try
		{
			string path = Path.Combine(Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE"), "nemesis_phase4.ini");
			if (File.Exists(path))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
				if (lastWriteTimeUtc != _stamp)
				{
					_stamp = lastWriteTimeUtc;
					_on = P4CampsRules.Parse(File.ReadAllLines(path));
					P4Log.Line("[CAMPSBUS] settings read: [Bus] Camps=" + (_on ? "true" : "false"));
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_on = true;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("campsbus ini", ex);
		}
		return _on;
	}

	internal static void Tick(NemesisMod mod)
	{
		if (!On())
		{
			if (_up)
			{
				try
				{
					AppDomain.CurrentDomain.SetData("NemesisMod.v1.Camps", null);
					AppDomain.CurrentDomain.SetData("NemesisMod.v1.Camps.Version", null);
				}
				catch
				{
				}
				_up = false;
				_text = "";
				P4Log.Line("[CAMPSBUS] bus taken down ([Bus] Camps=false)");
			}
			return;
		}
		if (!_up)
		{
			try
			{
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Camps", new Func<string>(Read));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Camps.Version", "nemesis-camps 1 (2.66): CAMP|1|<id>|<owner|none>|<x>|<y>|<z>|<hideout 0/1>|<known 0/1>|<label>|<nemesis|game|learned>, rebuilt <= 1/5s");
				_up = true;
				if (!_said)
				{
					_said = true;
					P4Log.Line("[CAMPSBUS] bus published: NemesisMod.v1.Camps (nemesis-camps 1 (2.66): CAMP|1|<id>|<owner|none>|<x>|<y>|<z>|<hideout 0/1>|<known 0/1>|<label>|<nemesis|game|learned>, rebuilt <= 1/5s)");
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("campsbus publish", ex);
			}
		}
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 5000)
		{
			_at = tickCount;
			_text = Build(mod);
		}
	}

	internal static string Build(NemesisMod mod)
	{
		HashSet<string> hashSet = new HashSet<string>();
		try
		{
			if (mod != null && mod.Roster != null)
			{
				foreach (NemesisRecord item in mod.Roster)
				{
					if (item != null && item.CampKnown && item.CampId != null)
					{
						hashSet.Add(item.CampId);
					}
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("campsbus roster", ex);
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		HashSet<string> hashSet3 = new HashSet<string>();
		CampSite[] oDriscoll = Camps.ODriscoll;
		foreach (CampSite campSite in oDriscoll)
		{
			if (campSite != null)
			{
				hashSet2.Add(campSite.Id);
			}
		}
		foreach (CampSite item2 in Camps.Extra)
		{
			if (item2 != null)
			{
				hashSet3.Add(item2.Id);
			}
		}
		// 1.0.3.9 (Mike Q1: camp icon on an empty hilltop; O'Driscoll camps marked after the gang was wiped out). A camp whose
		// gang has no living man left is published as owner 'none'. Kill switch: NemesisMod.ini [Camps] DeadGangCampsEmpty=false.
		HashSet<string> alive1039 = null;
		HashSet<string> seen1039 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (NemesisMod.DeadGangCampsEmpty1039 && mod != null && mod.Roster != null && mod.Roster.Count > 0)
			{
				alive1039 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (NemesisRecord r in mod.Roster)
				{
					if (r != null && !string.IsNullOrEmpty(r.Gang))
					{
						seen1039.Add(r.Gang);
						if (r.IsAlive)
						{
							alive1039.Add(r.Gang);
						}
					}
				}
			}
		}
		catch
		{
			alive1039 = null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		foreach (CampSite allSite in Camps.AllSites)
		{
			if (allSite == null)
			{
				continue;
			}
			string owner = allSite.Gang;
			try
			{
				if (CampSite.OwnerOf != null)
				{
					string text = CampSite.OwnerOf(allSite);
					if (text != null)
					{
						owner = text;
					}
				}
			}
			catch
			{
			}
			if (alive1039 != null && !string.IsNullOrEmpty(owner) && owner != "none" && seen1039.Contains(owner) && !alive1039.Contains(owner))
			{
				owner = "none";
			}
			string label = allSite.Id;
			try
			{
				label = allSite.Label;
			}
			catch
			{
			}
			bool flag = hashSet.Contains(allSite.Id);
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(P4CampsRules.Line(allSite.Id, owner, allSite.X, allSite.Y, allSite.Z, allSite.Hideout, flag, label, hashSet2.Contains(allSite.Id) ? "nemesis" : (hashSet3.Contains(allSite.Id) ? "learned" : "game")));
			num++;
			if (flag)
			{
				num2++;
			}
		}
		Builds++;
		Sites = num;
		Known = num2;
		return stringBuilder.ToString();
	}

	internal static string Test(NemesisMod mod)
	{
		Build(mod);
		string text = ((_up && Sites > 0) ? "PASS" : "FAIL") + ": bus " + (_up ? "up" : "DOWN") + ", " + Sites + " camp sites, " + Known + " known to you, contract nemesis-camps 1 (2.66): CAMP|1|<id>|<owner|none>|<x>|<y>|<z>|<hideout 0/1>|<known 0/1>|<label>|<nemesis|game|learned>, rebuilt <= 1/5s";
		P4Log.Line("[CAMPSBUS-TEST] " + text);
		return text;
	}
}
