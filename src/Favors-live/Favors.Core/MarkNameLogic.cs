using System;
using System.Collections.Generic;

namespace Favors.Core;

internal static class MarkNameLogic
{
	public static string Status(RosterSnap snap, string markId, string markName)
	{
		if (snap == null || !snap.Loaded)
		{
			return "unknown";
		}
		RosterMan rosterMan = null;
		foreach (RosterMan person in snap.People)
		{
			if (person == null)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(markId))
			{
				if (string.Equals(person.Id, markId, StringComparison.OrdinalIgnoreCase))
				{
					rosterMan = person;
					break;
				}
			}
			else if (!string.IsNullOrEmpty(markName) && string.Equals(person.Name, markName, StringComparison.Ordinal))
			{
				rosterMan = person;
				break;
			}
		}
		if (rosterMan == null)
		{
			return "missing";
		}
		if (!NemesisRoster.Alive(rosterMan))
		{
			return "dead";
		}
		return "alive";
	}

	public static bool ShouldDrop(MissionPlan m, FavorState state, bool sceneUp, string status, bool dropOn, bool spawnBound, out string why)
	{
		why = "";
		if (!dropOn || m == null)
		{
			return false;
		}
		if (!string.Equals(m.MarkSource, "roster", StringComparison.Ordinal))
		{
			return false;
		}
		if (state != FavorState.Offered && state != FavorState.Active)
		{
			return false;
		}
		if (m.Stage == MissionStage.Done || m.Stage == MissionStage.Failed)
		{
			return false;
		}
		if (sceneUp)
		{
			return false;
		}
		if (status != "dead" && status != "missing")
		{
			return false;
		}
		if (spawnBound)
		{
			return false;
		}
		why = (string.IsNullOrEmpty(m.Mark) ? "the mark" : m.Mark) + ((status == "dead") ? " is dead on the Nemesis roster" : " is not on the Nemesis roster any more");
		return true;
	}

	public static string NameFor(bool bind, int ped, int markPed, bool sceneUp, bool jobOpen, string mark)
	{
		if (!bind || ped == 0 || markPed == 0 || ped != markPed || !sceneUp || !jobOpen)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(mark))
		{
			return mark;
		}
		return null;
	}

	public static string KindFor(bool publish, int ped, int markPed, IEnumerable<int> decoys, IEnumerable<int> guards, bool sceneUp, bool jobOpen)
	{
		if (!publish || ped == 0 || !sceneUp || !jobOpen)
		{
			return null;
		}
		if (markPed != 0 && ped == markPed)
		{
			return "mark";
		}
		if (decoys != null)
		{
			foreach (int decoy in decoys)
			{
				if (decoy == ped)
				{
					return "lookalike";
				}
			}
		}
		if (guards != null)
		{
			foreach (int guard in guards)
			{
				if (guard == ped)
				{
					return "guard";
				}
			}
		}
		return null;
	}
}
