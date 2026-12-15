using System.Globalization;

namespace HostageMod;

internal static class WritheCore
{
	public static bool HogtieEnabled = true;

	public static bool CloseTalkLog = true;

	public const string Tag = "[WRITHE]";

	public const string CheckTag = "[WRITHECHECK]";

	public const float CheckRangeM = 6f;

	public const float NearM = 2.6f;

	public static bool IsWritheWord(string body)
	{
		if (!(body == "writhing"))
		{
			return body == "downed";
		}
		return true;
	}

	public static bool ShouldArm(bool enabled, string body, bool writhe, bool ragdoll, bool cantStand, bool lying, bool hogtied, bool beingHogtied, bool carried, bool dead, bool alreadyArmed)
	{
		if (!enabled || alreadyArmed || dead || hogtied || beingHogtied || carried)
		{
			return false;
		}
		if (!IsWritheWord(body))
		{
			return false;
		}
		return writhe || ragdoll || cantStand || lying;
	}

	public static string ArmedLine(int ped, string body, int carriable, bool writhe, bool ragdoll, float distM)
	{
		return "[WRITHE] armed ped " + ped + " (Wounds '" + body + "'): lasso flag 0 set once, nothing else written (no task, no ragdoll, no clear) | carriableState=" + carriable + " writhe=" + writhe + " ragdoll=" + ragdoll + " dist=" + distM.ToString("0.0", CultureInfo.InvariantCulture) + " m | vanilla decides the F prompt";
	}

	public static string TiedLine(int ped)
	{
		return "[WRITHE] ped " + ped + " was armed and is now hogtied (vanilla hogtie worked on a writhing man)";
	}

	public static string WithheldLine(int ped, string body, int koStatus)
	{
		return "[WRITHE] body-stack Interrogate withheld for ped " + ped + " (Wounds '" + body + "'): KO-task status reads " + koStatus + " (8 = not running, Wounds 0.9.9.62) but the body stack treats any status but 7 as out cold; Nemesis' own D-pad Up Interrogate is not affected";
	}

	public static string Verdict(bool hogtieOn, bool judge, bool anyNear, bool armed, bool nearInRange, bool tiedAfterArm, int armedCount, int tiedCount)
	{
		if (!hogtieOn)
		{
			return "[WRITHECHECK] INFO [Writhe] HogtieEnabled=false (= 0.6.132): nothing is armed - set it true and reload scripts";
		}
		if (judge)
		{
			if (tiedCount > 0)
			{
				return "[WRITHECHECK] PASS " + tiedCount + " armed writhing man/men now hogtied - vanilla hogtie worked";
			}
			if (armedCount > 0)
			{
				return "[WRITHECHECK] INFO " + armedCount + " man armed but none hogtied yet - lock on to him and tap F (hold the lock-on), then run judge again";
			}
			return "[WRITHECHECK] INFO nobody was armed yet - run hogtiewrithe next to a writhing man first";
		}
		if (!anyNear)
		{
			return "[WRITHECHECK] INFO no writhing / downed man within " + 6f.ToString("0") + " m - shoot a man in the leg or gut, step within " + 2.6f.ToString("0.0") + " m of him, run again";
		}
		if (armed)
		{
			return "[WRITHECHECK] PASS writhing man armed - lock on to him (vanilla lock-on) and tap F: the vanilla Hogtie prompt should be there";
		}
		if (nearInRange)
		{
			return "[WRITHECHECK] FAIL writhing man within " + 2.6f.ToString("0.0") + " m but NOT armed - HelpNativeCarry did not run for him (read the [WRITHE] / native-carry lines in Hostage.log)";
		}
		return "[WRITHECHECK] INFO writhing man " + 6f.ToString("0") + " m away is not armed yet - step within " + 2.6f.ToString("0.0") + " m and run again";
	}
}
