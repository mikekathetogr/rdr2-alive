using System;

namespace OutfitMod;

internal static class HoldTime
{
	public enum Step
	{
		Wait,
		Demand,
		Move,
		Execute,
		HoldOff
	}

	public static Step Next(int stage, double hours, int demandH, int moveH, int execH, bool offerOpen)
	{
		if (stage < 1 && hours >= (double)demandH)
		{
			return Step.Demand;
		}
		if (stage < 2 && hours >= (double)moveH)
		{
			return Step.Move;
		}
		if (stage < 3 && hours >= (double)execH)
		{
			if (!offerOpen)
			{
				return Step.Execute;
			}
			return Step.HoldOff;
		}
		return Step.Wait;
	}

	public static string Reason(string gang, int stage, double hours, int execH, int ransom, bool offer)
	{
		return "held by the " + gang + ((stage >= 1) ? (" - ransom $" + ransom) : "") + (offer ? " - they want a swap" : (" - " + Math.Max(0, (int)Math.Ceiling((double)execH - hours)) + " h before they kill him"));
	}
}
