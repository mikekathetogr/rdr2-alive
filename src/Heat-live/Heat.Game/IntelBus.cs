using System;
using Heat.Core;

namespace Heat.Game;

internal sealed class IntelBus : IIntelBus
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
				return AppDomain.CurrentDomain.GetData("Intel.v1.AddClue") != null;
			}
			catch
			{
				return false;
			}
		}
	}

	public string Query(string what, string arg)
	{
		try
		{
			Func<string, string, string> obj = AppDomain.CurrentDomain.GetData("Intel.v1.Query") as Func<string, string, string>;
			Hits++;
			return obj?.Invoke(what, arg);
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			return null;
		}
	}

	public string AddClue(string targetId, int tier, string source, string text, bool isLie)
	{
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("Intel.v1.AddClue") is Func<string, int, string, string, bool, string> func))
			{
				return "Intel.v1.AddClue not present";
			}
			Hits++;
			return func(targetId, tier, source, text, isLie) ?? "no answer";
		}
		catch (Exception ex)
		{
			Fails++;
			LastError = ex.Message;
			return "Intel error: " + ex.Message;
		}
	}
}
