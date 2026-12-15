using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class LawHeatWitness07409
{
	public sealed class Decisions
	{
		public const int Cap = 512;

		private readonly Dictionary<int, bool> _skip = new Dictionary<int, bool>();

		private readonly Dictionary<int, string> _how = new Dictionary<int, string>();

		public int Count => _skip.Count;

		public bool TryGet(int ped, out bool skip, out string how)
		{
			how = null;
			if (!_skip.TryGetValue(ped, out skip))
			{
				return false;
			}
			_how.TryGetValue(ped, out how);
			return true;
		}

		public void Put(int ped, bool skip, string how)
		{
			if (_skip.Count >= 512)
			{
				_skip.Clear();
				_how.Clear();
			}
			_skip[ped] = skip;
			if (how != null)
			{
				_how[ped] = how;
			}
			else
			{
				_how.Remove(ped);
			}
		}

		public void Clear()
		{
			_skip.Clear();
			_how.Clear();
		}
	}

	public static bool Enabled = true;

	public static bool Skip(bool witnessOnly, bool anyoneSaw)
	{
		if (witnessOnly)
		{
			return !anyoneSaw;
		}
		return false;
	}

	private static string F1(double v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string BumpLine(bool law, int ped, double add, string how)
	{
		return "[LAWHEAT] bump: you hurt a " + (law ? "lawman" : "civilian") + " ped " + ped + " - seen by " + (how ?? "a witness") + " -> heat +" + F1(add);
	}

	public static string SkipLine(bool law, int ped, double add, bool dead)
	{
		return "[LAWHEAT] skip: you hurt a " + (law ? "lawman" : "civilian") + " ped " + ped + (dead ? " (dead)" : "") + " - nobody saw or heard it (no living NPC with a clear line within WORD's see range, or close enough to hear) -> no heat (would have been +" + F1(add) + "), law standing and response delay unchanged.";
	}

	public static string OffLine(bool law, int ped, double add)
	{
		return "[LAWHEAT] bump: you hurt a " + (law ? "lawman" : "civilian") + " ped " + ped + " -> heat +" + F1(add) + " ([LawHeat] WitnessOnly=false = 0.7.408: no witness check)";
	}

	public static string CfgLine()
	{
		return "[LAWHEAT] cfg [LawHeat] WitnessOnly=" + Enabled + (Enabled ? " (law heat from hurting a civilian / lawman only when a living NPC saw or heard it)" : " (= 0.7.408: every hurt civilian / lawman adds law heat)");
	}
}
