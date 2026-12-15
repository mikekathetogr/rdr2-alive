namespace OutfitMod;

internal static class CagePlace
{
	public struct Plan
	{
		public bool Walk;

		public int FadeMs;

		public int PutDelayMs;

		public int ResnapMs;
	}

	public static Plan For(string kind, bool instantCage, bool campFade)
	{
		Plan result;
		if (kind == "cage" && instantCage)
		{
			result = default(Plan);
			result.Walk = false;
			result.FadeMs = 0;
			result.PutDelayMs = 0;
			result.ResnapMs = 700;
			return result;
		}
		result = default(Plan);
		result.Walk = kind == "cage";
		result.FadeMs = (campFade ? 1500 : 0);
		result.PutDelayMs = 700;
		result.ResnapMs = 0;
		return result;
	}

	public static bool AutoCellWalks(bool instantCage)
	{
		return !instantCage;
	}
}
