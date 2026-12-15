using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OutfitMod;

public sealed class Census07398
{
	public int Total;

	public int Alive;

	public int Dead;

	public int Male;

	public int Female;

	public int Child;

	public int Unknown;

	public int Mission;

	public int NotMission;

	public readonly SortedDictionary<int, int> PopTypes = new SortedDictionary<int, int>();

	public readonly SortedDictionary<string, int> Owners = new SortedDictionary<string, int>(StringComparer.Ordinal);

	public readonly Dictionary<string, int> Models = new Dictionary<string, int>();

	public int MissionAlive;

	public int MissionDead;

	public int NotMissionAlive;

	public int NotMissionDead;

	public void Add(CensusRow07398 r)
	{
		Total++;
		if (r.Dead)
		{
			Dead++;
		}
		else
		{
			Alive++;
		}
		switch (r.Sex)
		{
		case 'M':
			Male++;
			break;
		case 'F':
			Female++;
			break;
		case 'C':
			Child++;
			break;
		default:
			Unknown++;
			break;
		}
		if (r.Mission)
		{
			Mission++;
			if (r.Dead)
			{
				MissionDead++;
			}
			else
			{
				MissionAlive++;
			}
		}
		else
		{
			NotMission++;
			if (r.Dead)
			{
				NotMissionDead++;
			}
			else
			{
				NotMissionAlive++;
			}
		}
		PopTypes[r.PopType] = (PopTypes.TryGetValue(r.PopType, out var a) ? a : 0) + 1;
		string o = (string.IsNullOrEmpty(r.Owner) ? "none" : r.Owner);
		Owners[o] = (Owners.TryGetValue(o, out var b) ? b : 0) + 1;
		string i = (string.IsNullOrEmpty(r.Model) ? "?" : r.Model);
		Models[i] = (Models.TryGetValue(i, out var c) ? c : 0) + 1;
	}

	public string TopModels(int n)
	{
		return string.Join(", ", from k in Models.OrderByDescending((KeyValuePair<string, int> k) => k.Value).ThenBy((KeyValuePair<string, int> k) => k.Key, StringComparer.Ordinal).Take(Math.Max(1, n))
			select k.Key + " x" + k.Value);
	}

	public string Summary(int radiusM)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[CENSUS] humans within ").Append(radiusM).Append(" m: ")
			.Append(Total)
			.Append(" | alive ")
			.Append(Alive)
			.Append(" dead ")
			.Append(Dead)
			.Append(" | male ")
			.Append(Male)
			.Append(" female ")
			.Append(Female)
			.Append(" child ")
			.Append(Child)
			.Append(" unknown ")
			.Append(Unknown)
			.Append(" | mission-entity ")
			.Append(Mission)
			.Append(" (alive ")
			.Append(MissionAlive)
			.Append(", dead ")
			.Append(MissionDead)
			.Append(") not-mission ")
			.Append(NotMission)
			.Append(" (alive ")
			.Append(NotMissionAlive)
			.Append(", dead ")
			.Append(NotMissionDead)
			.Append(")")
			.Append(" | poptype ")
			.Append(string.Join(" ", PopTypes.Select((KeyValuePair<int, int> k) => k.Key + ":" + k.Value)))
			.Append(" | owner ")
			.Append(string.Join(" ", Owners.Select((KeyValuePair<string, int> k) => k.Key + ":" + k.Value)));
		return stringBuilder.ToString();
	}

	public string Short()
	{
		return Total + " people: " + Alive + " alive, " + Dead + " dead | " + Male + " m " + Female + " f " + Child + " kids | " + Mission + " mission-flagged";
	}
}
