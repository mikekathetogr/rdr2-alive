using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

internal static class KoDiagRule0951
{
	public sealed class State
	{
		public bool Rag;

		public bool Getting;

		public bool Upright;

		public bool CanRagdoll;

		public bool RagTask;

		public bool Hogtied;

		public bool BeingHogtied;

		public bool Carried;

		public bool Attached;

		public bool Hostage;

		public bool Posture;

		public bool InKo;

		public bool Cuffed;

		public int KoStatus;

		public int KoHogStatus;

		public string Tasks = "";
	}

	public static int[] Offsets(int sec)
	{
		int num = Math.Max(1, Math.Min(10, sec)) * 1000;
		int[] obj = new int[4] { 0, 250, 750, 1500 };
		List<int> list = new List<int>();
		int[] array = obj;
		foreach (int num2 in array)
		{
			if (num2 < num)
			{
				list.Add(num2);
			}
		}
		list.Add(num);
		return list.ToArray();
	}

	public static bool MayOpen(bool enabled, bool windowRunning, int perPed, int perPedMax, int total, int totalMax, int lastOpenAt, int now, int gapMs)
	{
		if (!enabled || windowRunning)
		{
			return false;
		}
		if (perPed >= Math.Max(1, perPedMax) || total >= Math.Max(1, totalMax))
		{
			return false;
		}
		if (lastOpenAt != 0 && now - lastOpenAt < gapMs && now - lastOpenAt >= 0)
		{
			return false;
		}
		return true;
	}

	public static string YN(bool v)
	{
		if (!v)
		{
			return "N";
		}
		return "Y";
	}

	public static string Line(int ped, int tMs, int order, State s)
	{
		StringBuilder stringBuilder = new StringBuilder(220);
		stringBuilder.Append("[KODIAG] ped ").Append(ped).Append(" +")
			.Append(((double)tMs / 1000.0).ToString("0.00", CultureInfo.InvariantCulture))
			.Append("s order#")
			.Append(order)
			.Append(": rag=")
			.Append(YN(s.Rag))
			.Append(" gettingUp=")
			.Append(YN(s.Getting))
			.Append(" upright=")
			.Append(YN(s.Upright))
			.Append(" canRagdoll=")
			.Append(YN(s.CanRagdoll))
			.Append(" ragTask=")
			.Append(YN(s.RagTask))
			.Append(" koTask=")
			.Append(s.KoStatus)
			.Append(" koHogTask=")
			.Append(s.KoHogStatus)
			.Append(" hogtied=")
			.Append(YN(s.Hogtied))
			.Append(" beingHogtied=")
			.Append(YN(s.BeingHogtied))
			.Append(" carried=")
			.Append(YN(s.Carried))
			.Append(" attached=")
			.Append(YN(s.Attached))
			.Append(" cuffed=")
			.Append(YN(s.Cuffed))
			.Append(" hostage=")
			.Append(YN(s.Hostage))
			.Append(" posture=")
			.Append(YN(s.Posture))
			.Append(" koRecord=")
			.Append(YN(s.InKo))
			.Append(" activeTasks=[")
			.Append(s.Tasks ?? "")
			.Append("]");
		return stringBuilder.ToString();
	}

	public static string OrderLine(int ped, int order, bool nativeReturned, bool postureBlocked, int ageMs)
	{
		return "[KODIAG] ped " + ped + " ragdoll-again order #" + order + ": SET_PED_TO_RAGDOLL returned " + YN(nativeReturned) + (postureBlocked ? " (skipped: posture owns him)" : "") + ", KO record age " + ageMs + " ms";
	}

	public static string DropLine(int ped, string kind, bool dead, bool rag, bool getting, bool upright, bool koTask, bool hostage)
	{
		return "[KODIAG] ped " + ped + " KO drop decision=" + kind + ": dead=" + YN(dead) + " rag=" + YN(rag) + " gettingUp=" + YN(getting) + " upright=" + YN(upright) + " koTask=" + YN(koTask) + " hostage=" + YN(hostage);
	}
}
