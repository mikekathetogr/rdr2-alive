namespace OutfitMod;

internal static class CaptiveList
{
	public static bool Skip(bool pedExists, bool pedDead, bool recordDead)
	{
		if (!recordDead)
		{
			return pedExists && pedDead;
		}
		return true;
	}

	public static string Name(string saved, string nemName, string holdLabel)
	{
		if (string.IsNullOrEmpty(saved))
		{
			if (string.IsNullOrEmpty(nemName))
			{
				return (holdLabel ?? "Captive") + " (unnamed)";
			}
			return nemName;
		}
		return saved;
	}

	public static string HeldMan(string name, string heldLine)
	{
		return (name ?? "Your man") + " - yours, " + (heldLine ?? "held by a rival outfit");
	}
}
