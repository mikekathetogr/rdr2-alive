using System;

namespace DownedMod.Core;

public static class Decide
{
	public static int Jitter(uint model, int range)
	{
		if (range <= 0)
		{
			return 0;
		}
		return (int)(Places.Mix(model) % (uint)(2 * range + 1)) - range;
	}

	public static int Temper(int baseTemper, int courage, int friendsDead, uint model, TemperTuning k)
	{
		int num = Math.Max(0, Math.Min(10, courage));
		int val = baseTemper + (num - 5) * k.CouragePerRank + Math.Min(Math.Max(0, friendsDead), k.MaxFriendsCounted) * k.PerFriendDead + Jitter(model, k.JitterRange);
		return Math.Max(0, Math.Min(100, val));
	}

	public static Outcome Pick(Faction f, int temper, TemperTuning k)
	{
		if (f == Faction.Law)
		{
			if (k.LawEverExecutes && temper >= k.LawExecuteTemper && k.AllowExecute)
			{
				return Outcome.Execute;
			}
			if (k.AllowArrest)
			{
				return Outcome.Arrest;
			}
		}
		return Allowed((temper < k.RobBelow) ? Outcome.Rob : ((temper < k.PrisonerBelow) ? Outcome.Prisoner : Outcome.Execute), k);
	}

	public static Outcome Allowed(Outcome want, TemperTuning k)
	{
		Outcome[] array = want switch
		{
			Outcome.Rob => new Outcome[3]
			{
				Outcome.Rob,
				Outcome.Prisoner,
				Outcome.Execute
			}, 
			Outcome.Prisoner => new Outcome[3]
			{
				Outcome.Prisoner,
				Outcome.Execute,
				Outcome.Rob
			}, 
			_ => new Outcome[3]
			{
				Outcome.Execute,
				Outcome.Prisoner,
				Outcome.Rob
			}, 
		};
		foreach (Outcome outcome in array)
		{
			if ((outcome == Outcome.Rob && k.AllowRob) || (outcome == Outcome.Prisoner && k.AllowPrisoner) || (outcome == Outcome.Execute && k.AllowExecute))
			{
				return outcome;
			}
		}
		return Outcome.None;
	}
}
