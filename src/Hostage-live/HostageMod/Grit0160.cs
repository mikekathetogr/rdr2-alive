using System;
using System.Globalization;

namespace HostageMod;

// 0.6.160 (Mike 14 Dec 02:26 "i dont wanna make this game too easy. the enemies arent retarded..."; 02:51 "the guys who
// protect camps should be fucking ruthless and same for the assassins and goon squads/ hit squads"; 03:06 approved: "not
// never - everyone much grittier, even cowards only give up when truly surrounded, around 4 to 1; camp defenders, guards,
// assassins and hit squads grittier still").
// A healthy man only gives up when your side outnumbers his: coward 4:1, normal man 5:1, stubborn 6:1, and hard men
// (camp/post defenders, tip-site guards, raiders, Nemesis ambushers/hit squads) 7:1. Everyone also gets +15 grit, hard men
// +35. A badly hurt man (under 30% health) skips the numbers gate - that is the downed-surrender path.
// Hostage.ini [Grit] Tougher=false turns it all off; CowardRatio/NormalRatio/HardRatio/GritAll/GritHard tune it.
public static class Grit0160
{
	public static bool On = true;

	public static float CowardRatio = 4f;

	public static float NormalRatio = 5f;

	public static float StubbornRatio = 6f;

	public static float HardRatio = 7f;

	public static int GritAll = 15;

	public static int GritHard = 35;

	public static bool IsHard(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.HardMan") is Func<int, bool> o && o(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.HardMan") is Func<int, bool> n && n(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool Holds(MindIn s, ref int grit, out string why)
	{
		why = null;
		if (!On || s == null)
		{
			return false;
		}
		bool hard = IsHard(s.Ped);
		grit += hard ? GritHard : GritAll;
		if (s.HealthFrac < 0.3f)
		{
			return false;
		}
		int mine = (s.OddsMine >= 0) ? s.OddsMine : (s.CrewNear + 1);
		int his = (s.OddsHis >= 1) ? s.OddsHis : (Math.Max(0, s.Allies) + 1);
		float ratio = (float)mine / (float)Math.Max(1, his);
		float need = hard ? HardRatio : ((s.Personality == "coward") ? CowardRatio : ((s.Personality == "stubborn") ? StubbornRatio : NormalRatio));
		if (ratio + 0.001f >= need)
		{
			return false;
		}
		why = (hard ? "hard man (guard / defender / hit squad)" : (s.Personality ?? "normal")) + " - only gives up when outnumbered " + need.ToString("0", CultureInfo.InvariantCulture) + " to 1, it's " + mine + " to " + his;
		return true;
	}
}
