namespace Honor.Core;

public static class Qualify
{
	public static string Why(VictimFacts f, bool noLossVsGang, bool noLossVsSurrendered, out bool qualify)
	{
		qualify = false;
		if (f == null)
		{
			return "none";
		}
		if (f.Player)
		{
			return "player";
		}
		if (f.Crew)
		{
			return "crew";
		}
		bool gaveUp = f.GaveUp;
		if (f.Law && !(gaveUp && noLossVsSurrendered))
		{
			return "law";
		}
		if (noLossVsGang && f.GangOrTest)
		{
			qualify = true;
			if (f.TestEnemy)
			{
				return "test-enemy" + (gaveUp ? "+surrendered" : "") + (f.GangModel ? "+gang-model" : "");
			}
			if (f.GangRel)
			{
				return "gang-rel" + (gaveUp ? "+surrendered" : "");
			}
			return "gang-model" + (gaveUp ? "+surrendered" : "");
		}
		if (f.ArmyAttackedFirst)
		{
			qualify = true;
			return "army-attacked-first" + (gaveUp ? "+surrendered" : "");
		}
		if (noLossVsSurrendered && gaveUp)
		{
			qualify = true;
			if (f.Hogtied)
			{
				return "hogtied";
			}
			if (f.Surrendered)
			{
				return "surrendered";
			}
			return "hands-up";
		}
		if (f.Law)
		{
			return "law";
		}
		if (f.GangOrTest)
		{
			return "gang-or-test (switch off)";
		}
		if (gaveUp)
		{
			return "surrendered (switch off)";
		}
		return "civilian";
	}

	public static VictimFacts FromNames(string relName, string modelName, bool testEnemy, bool surrendered, bool hogtied, bool handsUp, bool law, bool crew, bool player)
	{
		return new VictimFacts
		{
			RelName = (relName ?? ""),
			ModelName = (modelName ?? ""),
			GangRel = Catalog.IsGangRelName(relName),
			GangModel = Catalog.IsGangModelName(modelName),
			TestEnemy = (testEnemy || Catalog.IsTestFoeRelName(relName)),
			Surrendered = surrendered,
			Hogtied = hogtied,
			HandsUp = handsUp,
			Law = (law || Catalog.IsLawRelName(relName)),
			Crew = crew,
			Player = player
		};
	}
}
