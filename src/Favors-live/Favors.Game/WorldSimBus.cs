using System;
using System.Globalization;
using Favors.Core;

namespace Favors.Game;

internal sealed class WorldSimBus : IWorldBus
{
	public string LastError = "";

	public int Hits;

	public int Fails;

	public bool Available
	{
		get
		{
			try
			{
				return AppDomain.CurrentDomain.GetData("WorldSim.v1.Query") != null;
			}
			catch
			{
				return false;
			}
		}
	}

	public WorldSnap Snapshot(string town)
	{
		WorldSnap worldSnap = new WorldSnap
		{
			Town = (town ?? "Valentine"),
			BusUp = Available
		};
		if (!worldSnap.BusUp)
		{
			worldSnap.BusError = "WorldSim.v1.Query not present";
			return worldSnap;
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WorldSim.v1.Query") is Func<string, string, string> func))
			{
				worldSnap.BusError = "Query is not a Func";
				worldSnap.BusUp = false;
				return worldSnap;
			}
			int.TryParse(func("day", null) ?? "", NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
			worldSnap.Day = result;
			worldSnap.Date = func("date", null) ?? "";
			worldSnap.Owner = func("owner", null) ?? "";
			worldSnap.Control = func("control", town) ?? "";
			string[] array = (func("influence", town) ?? "").Split(',');
			foreach (string text in array)
			{
				int num = text.IndexOf(':');
				if (num > 0)
				{
					string text2 = text.Substring(0, num).Trim();
					int.TryParse(text.Substring(num + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2);
					if (text2.Length > 0)
					{
						worldSnap.Influence[text2] = result2;
					}
				}
			}
			Hits++;
			LastError = "";
			return worldSnap;
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.GetType().Name + ": " + ex.Message;
			worldSnap.BusError = LastError;
			worldSnap.BusUp = false;
			return worldSnap;
		}
	}

	public string AddInfluence(InfluenceDelta d, string source)
	{
		if (d == null)
		{
			return "no delta";
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WorldSim.v1.AddInfluence") is Func<string, string, int, string, string, string> func))
			{
				return "WorldSim.v1.AddInfluence not present";
			}
			return func(d.Town, d.Faction, d.Delta, source ?? "Favors", d.Reason ?? "") ?? "ok";
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			return "bus error: " + ex.Message;
		}
	}

	public void Note(string place, string cat, string text)
	{
		try
		{
			(AppDomain.CurrentDomain.GetData("WorldSim.v1.Note") as Action<string, string, string>)?.Invoke(place ?? "", cat ?? "FAVOR", text ?? "");
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			Log.Error("WorldSim.Note: " + ex.Message);
		}
	}
}
