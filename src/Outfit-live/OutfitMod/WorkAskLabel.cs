namespace OutfitMod;

public static class WorkAskLabel
{
	public const string Base = "Ask around for work";

	public const string WhyCap = "no more work today";

	public const string WhyOpen = "you already took a job here";

	public static string For(bool canWork, string why)
	{
		return For(canWork, why, null);
	}

	public static string For(bool canWork, string why, string job)
	{
		if (canWork || why == null)
		{
			return "Ask around for work";
		}
		if (why == "you already took a job here")
		{
			if (!string.IsNullOrWhiteSpace(job))
			{
				return "Ask around for work (finish your job first: " + job + ")";
			}
			return "Ask around for work (finish your job first)";
		}
		if (why == "no more work today")
		{
			return "Ask around for work (no more today)";
		}
		return "Ask around for work";
	}
}
