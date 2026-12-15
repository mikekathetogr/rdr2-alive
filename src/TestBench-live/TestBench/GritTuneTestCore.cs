namespace TestBench;

public static class GritTuneTestCore
{
	public sealed class Reading
	{
		public bool HostagePresent;

		public bool TunePresent;

		public bool TuneEnabled;

		public int Bonus;

		public int GatesBase = 50;

		public int BraveBase = 45;

		public int NormalBase = 50;

		public int CowardBase = 60;

		public int GatesEff = -1;

		public int BraveEff = -1;

		public int NormalEff = -1;

		public int CowardEff = -1;
	}

	public const string Step = "grittune";

	public const string RowId = "grittune";

	public static bool Enabled = true;

	public const int DefaultBonus = 5;

	public static string Label()
	{
		return "Grit grid: +5 surrender thresholds";
	}

	public static string DoText()
	{
		return "Press Enter. Nothing spawns and nothing is written: the row reads Hostage's live grit numbers and prints the grit grid (Gates 50, Layered brave 45 / normal 50 / coward 60) with the effective thresholds. Needs Hostage 0.6.106 or newer.";
	}

	public static string SeeText()
	{
		return "One line: PASS: grit grid shows +5 (Gates 50->55, brave 45->50, normal 50->55, coward 60->65). INFO when [GritTune] is switched off or the bonus is 0 (0.6.105 numbers). FAIL when Hostage is older or the grid does not match.";
	}

	public static string StartNote()
	{
		return "grit grid";
	}

	public static string Off()
	{
		return "The grit grid row is off ([TestBench] GritTuneRow=false).";
	}

	public static int Clamp(int v)
	{
		if (v >= 1)
		{
			if (v <= 99)
			{
				return v;
			}
			return 99;
		}
		return 1;
	}

	public static string Grid(Reading r)
	{
		return "Gates " + r.GatesBase + "->" + r.GatesEff + ", brave " + r.BraveBase + "->" + r.BraveEff + ", normal " + r.NormalBase + "->" + r.NormalEff + ", coward " + r.CowardBase + "->" + r.CowardEff;
	}

	public static string Judge(Reading r)
	{
		if (r == null || !r.HostagePresent)
		{
			return "FAIL: Hostage is not running (or has no grit bar). Nothing to read.";
		}
		if (!r.TunePresent)
		{
			return "FAIL: this Hostage has no [GritTune] (needs 0.6.106 or newer). Grid: " + Grid(r);
		}
		if (!r.TuneEnabled)
		{
			return "INFO: [GritTune] is OFF in Hostage.ini - thresholds are the 0.6.105 numbers. Grid: " + Grid(r) + ". Set Enabled=true (default) to test.";
		}
		if (r.Bonus <= 0)
		{
			return "INFO: [GritTune] ThresholdBonus is " + r.Bonus + " - same as 0.6.105. Grid: " + Grid(r);
		}
		if (r.GatesEff != Clamp(r.GatesBase + r.Bonus) || r.BraveEff != Clamp(r.BraveBase + r.Bonus) || r.NormalEff != Clamp(r.NormalBase + r.Bonus) || r.CowardEff != Clamp(r.CowardBase + r.Bonus))
		{
			return "FAIL: the effective thresholds are not base + " + r.Bonus + ". Grid: " + Grid(r);
		}
		return "PASS: grit grid shows +" + r.Bonus + ((r.Bonus == 5) ? "" : (" (ini bonus, default " + 5 + ")")) + ". " + Grid(r) + ". A man holding at grit 53-54 now gives up.";
	}
}
