namespace HostageMod;

public static class GateFacts0135
{
	public static bool Enabled = true;

	public static string Halves(MindIn s, MindRules r)
	{
		if (!Enabled)
		{
			return "";
		}
		int pp = GiveUpMind.PressurePoints(s, r);
		int need = GiveUpMind.RequiredPressure(s, r);
		int aimNeed = GiveUpMind.EffectiveAimMs(s.CrewNear, r);
		return " | points " + pp + "/" + need + ((pp >= need) ? " met" : " SHORT") + ", aim " + s.AimedMs + "/" + aimNeed + " ms" + ((s.AimedMs >= aimNeed) ? " met" : " SHORT");
	}
}
