using System;
using System.Globalization;
using StrictLaw.Core;

namespace StrictLaw.Game;

internal sealed class WorldSimBus : IWorldBus
{
	public string LastError = "";

	public int Hits;

	public int Fails;

	public bool Available => Q() != null;

	private static Func<string, string, string> Q()
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("WorldSim.v1.Query") as Func<string, string, string>;
		}
		catch
		{
			return null;
		}
	}

	public int Day()
	{
		Func<string, string, string> func = Q();
		if (func == null)
		{
			return 0;
		}
		try
		{
			Hits++;
			int.TryParse(func("day", null) ?? "", NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
			return result;
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			return 0;
		}
	}

	public void Note(string place, string cat, string text)
	{
		try
		{
			(AppDomain.CurrentDomain.GetData("WorldSim.v1.Note") as Action<string, string, string>)?.Invoke(place ?? "", cat ?? "LAW", text ?? "");
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			Log.Error("WorldSim.Note: " + ex.Message);
		}
	}
}
