namespace OutfitMod;

internal static class HoldTime2
{
	public const HoldTime.Step Warn = (HoldTime.Step)99;

	public static HoldTime.Step Next(int stage, double hours, double sinceStepH, double warnAgoH, int demandH, int moveH, int execH, int gapH, bool offerOpen)
	{
		if (stage == 3)
		{
			return HoldTime.Step.Wait;
		}
		if (stage < 1)
		{
			if (!(hours >= (double)demandH))
			{
				return HoldTime.Step.Wait;
			}
			return HoldTime.Step.Demand;
		}
		if (stage < 2)
		{
			if (!(hours >= (double)moveH) || !(sinceStepH >= (double)gapH))
			{
				return HoldTime.Step.Wait;
			}
			return HoldTime.Step.Move;
		}
		if (offerOpen)
		{
			if (!(hours >= (double)(execH - gapH)))
			{
				return HoldTime.Step.Wait;
			}
			return HoldTime.Step.HoldOff;
		}
		if (warnAgoH < 0.0)
		{
			if (!(hours >= (double)(execH - gapH)))
			{
				return HoldTime.Step.Wait;
			}
			return (HoldTime.Step)99;
		}
		if (!(hours >= (double)execH) || !(warnAgoH >= (double)gapH))
		{
			return HoldTime.Step.Wait;
		}
		return HoldTime.Step.Execute;
	}
}
