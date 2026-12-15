namespace WoundsMod;

public static class KoStatusRule0962
{
	public static bool Enabled = true;

	public static bool Running(int status, bool isKoTask)
	{
		if (status == 7)
		{
			return false;
		}
		if (Enabled && isKoTask && status == 8)
		{
			return false;
		}
		return true;
	}

	public static string Judge(bool upright, bool koTaskRunning, bool outCold, out string why)
	{
		if (!upright)
		{
			why = "the man is not standing - stand next to a man on his feet";
			return "INFO";
		}
		if (!koTaskRunning && !outCold)
		{
			why = null;
			return "PASS";
		}
		why = (koTaskRunning ? "a standing man still reads as in the knock-out task" : "a standing man reads out cold");
		return "FAIL";
	}
}
