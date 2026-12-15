namespace OutfitMod;

internal static class Frisk07425
{
	public static bool Enabled = true;

	public static float CrewM = 15f;

	public static float ReachM = 1.4f;

	public static int WalkMs = 20000;

	public static int ClipMs = 2500;

	public static int RetryMs = 30000;

	public const string Dict = "script_re@mech_patdown";

	public const string Clip = "loot_loop_rob";

	public static string Why(bool on, bool exists, bool dead, bool tied, bool armed, bool done, bool fightOn, bool beingTreatedOrTied)
	{
		if (on)
		{
			if (exists)
			{
				if (!dead)
				{
					if (tied)
					{
						if (!done)
						{
							if (armed)
							{
								if (!fightOn)
								{
									if (!beingTreatedOrTied)
									{
										return null;
									}
									return "a rider is still on him";
								}
								return "fight on";
							}
							return "no guns on him";
						}
						return "already searched";
					}
					return "not tied";
				}
				return "dead (never written to)";
			}
			return "gone";
		}
		return "off";
	}

	public static bool RiderOk(bool alive, bool downed, bool busy, float dist)
	{
		if (alive && !downed && !busy)
		{
			return dist <= CrewM;
		}
		return false;
	}

	public static string Say(string crew, string man, int guns)
	{
		return (crew ?? "Your man") + " searches " + (man ?? "him") + ((guns > 0) ? " and drops his guns at his feet." : " - nothing on him.");
	}

	public static string CfgLine()
	{
		return "[FRISK] cfg [CrewTie] FriskAfterTie=" + Enabled + " CrewM=" + CrewM + " (false = 0.7.424: a tied man keeps his holstered guns)";
	}
}
