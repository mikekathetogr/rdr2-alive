using RDR2.Native;

namespace NemesisSystem;

public static class NemesisHeldWander
{
	public static void Wander(int ped, float radius, int flags)
	{
		bool flag = false;
		try
		{
			flag = NemesisHeld.NoWalkPlain(ped);
		}
		catch
		{
		}
		if (!flag)
		{
			TASK.TASK_WANDER_STANDARD(ped, radius, flags);
		}
	}
}
