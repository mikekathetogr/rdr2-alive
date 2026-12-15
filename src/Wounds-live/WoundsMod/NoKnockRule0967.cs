namespace WoundsMod;

public static class NoKnockRule0967
{
	public static bool PointBlankDrop;

	public static bool ForceKnock;

	public static bool RunPointBlankDrop(bool on)
	{
		return on;
	}

	public static bool RunForceKnock(bool on)
	{
		return on;
	}

	public static string LoadLine(bool pointBlankDrop, bool forceKnock)
	{
		return "[Hit] NoKnockback PointBlankDrop=" + TF(pointBlankDrop) + " ForceKnock=" + TF(forceKnock) + ((pointBlankDrop || forceKnock) ? " (true = old close-range / energy drop is back)" : " (both removed: no gun knocks a man down by range or energy)");
	}

	public static string DryCheck(bool pointBlankDrop, bool forceKnock)
	{
		bool flag = !RunPointBlankDrop(pointBlankDrop);
		bool flag2 = !RunForceKnock(forceKnock);
		bool flag3 = flag && flag2;
		return (flag3 ? "PASS" : "FAIL") + " noknock: PointBlankDrop=" + TF(pointBlankDrop) + " (" + (flag ? "point-blank drop path returns early" : "point-blank drop path RUNS") + "), ForceKnock=" + TF(forceKnock) + " (" + (flag2 ? "energy / shotgun knock path returns early" : "energy / shotgun knock path RUNS") + ")";
	}

	private static string TF(bool b)
	{
		if (!b)
		{
			return "false";
		}
		return "true";
	}
}
