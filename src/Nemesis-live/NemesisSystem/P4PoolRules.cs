using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4PoolRules
{
	internal const int HardPool = 150;

	internal const int DefaultMax = 140;

	internal const int MinMax = 60;

	private const string Optional = "|NemesisMod.SpawnFortHQ|NemesisMod.SpawnCampPed|NemesisMod.CheckpointMan|NemesisMod.SpawnLaidUp|NemesisMod.SpawnPatrolMen|NemesisMod.TrySpawnRegular|NemesisMod.BeginProcession|NemesisMod.StartBodyCarry|NemesisMod.SpawnSaloonMan|NemesisMod.SpawnSighting|NemesisMod.SpawnSupplies|NemesisMod.MaybeSpawnSurvivors|NemesisMod.SpawnAftermath|NemesisMod.SpawnSide|NemesisMod.SpawnTownPresence|CampKit.SpawnRig|P4LetterJobs.Herd|";

	internal static int ClampMax(int v)
	{
		if (v >= 60)
		{
			if (v <= 149)
			{
				return v;
			}
			return 149;
		}
		return 60;
	}

	private static bool No(string v)
	{
		switch (v)
		{
		default:
			return v == "off";
		case "false":
		case "0":
		case "no":
			return true;
		}
	}

	public static P4PoolCfg Parse(string[] lines)
	{
		P4PoolCfg p4PoolCfg = new P4PoolCfg();
		if (lines == null)
		{
			return p4PoolCfg;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[Spawn]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
					string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					int result;
					if (text2 == "poolguard")
					{
						p4PoolCfg.Enabled = !No(text3);
					}
					else if (text2 == "poolguardmax" && int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
					{
						p4PoolCfg.Max = ClampMax(result);
					}
				}
			}
		}
		return p4PoolCfg;
	}

	public static int Classify(string key)
	{
		if (string.IsNullOrEmpty(key) || "|NemesisMod.SpawnFortHQ|NemesisMod.SpawnCampPed|NemesisMod.CheckpointMan|NemesisMod.SpawnLaidUp|NemesisMod.SpawnPatrolMen|NemesisMod.TrySpawnRegular|NemesisMod.BeginProcession|NemesisMod.StartBodyCarry|NemesisMod.SpawnSaloonMan|NemesisMod.SpawnSighting|NemesisMod.SpawnSupplies|NemesisMod.MaybeSpawnSurvivors|NemesisMod.SpawnAftermath|NemesisMod.SpawnSide|NemesisMod.SpawnTownPresence|CampKit.SpawnRig|P4LetterJobs.Herd|".IndexOf("|" + key + "|", StringComparison.Ordinal) < 0)
		{
			return 0;
		}
		return 1;
	}

	public static int Decide(bool enabled, int count, int max, int cls, bool engaged, bool grant)
	{
		if (!enabled || cls != 1 || engaged)
		{
			return 0;
		}
		if (grant && count < 149)
		{
			return 0;
		}
		return (count >= max) ? 1 : 0;
	}
}
