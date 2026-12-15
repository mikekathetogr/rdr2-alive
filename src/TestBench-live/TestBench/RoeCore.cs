namespace TestBench;

public static class RoeCore
{
	public static bool Enabled = true;

	public const string RowId = "roetest";

	public const string Step = "sim:roe";

	public static readonly int[] Order = new int[3] { 0, 3, 1 };

	private static int _run;

	public static string Label()
	{
		return "ROE: set up and run the test (next mode each Enter)";
	}

	public static string DoText()
	{
		return "Press Enter twice (open country or a quiet street). Each press runs the shoot-and-give-up scene under the NEXT rules of engagement: " + RoeRowsCore.ModeName(0) + ", then " + RoeRowsCore.ModeName(1) + ", then " + RoeRowsCore.ModeName(2) + ", then round again. A crew man and one enemy spawn in front of you with a Cattleman. Stand back and watch; the status line says which ROE is on and what to expect. F3 row 9 is set for the test only and your choice is put back.";
	}

	public static string SeeText()
	{
		return "Run 1 (" + RoeRowsCore.ModeName(0) + "): he gives up, your man covers him and ties him after. Run 2 (" + RoeRowsCore.ModeName(1) + "): your man walks straight to him and hogtie-ties him with the game's own clip. Run 3 (" + RoeRowsCore.ModeName(2) + "): your man leaves him alone, no tie. In every run nobody shoots or punches him once his hands are up, and the toast / TestBench.log [ROE-TEST] + Outfit.log [ROE] lines give the reason.";
	}

	public static int Peek()
	{
		return Order[_run % Order.Length];
	}

	public static int Take()
	{
		int result = Order[_run % Order.Length];
		_run++;
		return result;
	}

	public static int RunNo()
	{
		return _run;
	}

	public static void Reset()
	{
		_run = 0;
	}

	public static string ModeName(int prio)
	{
		return RoeRowsCore.NameOfPrio(prio);
	}

	public static string Expect(int prio)
	{
		return prio switch
		{
			3 => "ROE " + RoeRowsCore.Phrase(1) + ": your man walks straight to him and hogtie-ties him (game's own clip); nobody shoots or punches him once his hands are up.", 
			1 => "ROE " + RoeRowsCore.Phrase(2) + ": your man leaves him alone and keeps fighting; nobody shoots or punches him, nobody covers or ties him.", 
			_ => "ROE " + RoeRowsCore.Phrase(0) + ": your man keeps his gun on him, ties him after the fight; nobody shoots or punches him once his hands are up.", 
		};
	}

	public static string StartLine(int run, int prio, int was, bool set, string wasName)
	{
		return "[ROE-TEST] run " + (run + 1) + ": " + ModeName(prio) + (set ? (" (F3 row 9 was " + wasName + ", put back when the scene ends)") : " (could not set F3 row 9 - Outfit not ready)") + " | " + Expect(prio);
	}

	public static string Toast(int prio, bool set)
	{
		if (!set)
		{
			return "ROE test: could not set F3 row 9 (Outfit is not running or too old: needs Outfit 0.7.358).";
		}
		return "ROE test: " + ModeName(prio) + ". " + Expect(prio);
	}

	public static string OffText()
	{
		return "The ROE test row is off ([TestBench] RoeRow=false).";
	}
}
