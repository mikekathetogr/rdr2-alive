namespace WoundsMod;

public static class DeadNeverKoRule0963
{
	public static bool Enabled = true;

	public const string DeadLabel = "dead";

	public static bool VanillaKoNotDead(bool on, bool gameDead, bool woundsKoRecord, bool oldVerdict)
	{
		if (!on)
		{
			return oldVerdict;
		}
		if (gameDead && !woundsKoRecord)
		{
			return false;
		}
		return oldVerdict;
	}

	public static bool LabelDead(bool on, bool gameDead, bool woundsKoRecord, bool leftForDead)
	{
		if (on && gameDead && !woundsKoRecord)
		{
			return !leftForDead;
		}
		return false;
	}
}
