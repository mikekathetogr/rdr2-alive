using System;

namespace TestBench;

// TestBench 0.1.96 (OWNERSHIP.md, Mike 13 Dec "WE KNEW IT A MONTH AGO"): one row that checks the three owners in game.
// Nothing spawns, nothing is written to the world except one pursuit clear (wanted only, bounty kept) through Downed.
//  names    - Nemesis Register keeps the FIRST name for a man and refuses a second; NewName gives a name.
//  captives - Hostage CaptiveState takes a test captive through captured -> released and keeps his first name.
//  law      - Downed ClearLaw is up (pursuit-only call answers true).
//  buses    - Outfit CrewAlive / HostileNear are up (Downed needs them for crew pickup and safe release).
// Log: TestBench.log "[OWNERS] ..." with PASS / FAIL per owner, then "[OWNERS] ALL PASS" or "[OWNERS] FAIL ...".
internal static class OwnersTestRun
{
	private static T Bus<T>(string key) where T : class
	{
		try
		{
			return AppDomain.CurrentDomain.GetData(key) as T;
		}
		catch
		{
			return null;
		}
	}

	public static string Do(string arg)
	{
		int fails = 0;
		string sum = "";
		// Names (Nemesis)
		try
		{
			Func<int, string, string, string> reg = Bus<Func<int, string, string, string>>("NemesisMod.v1.Register");
			Func<string, string> nn = Bus<Func<string, string>>("NemesisMod.v1.NewName");
			if (reg == null || nn == null)
			{
				fails++;
				Log.Info("[OWNERS] names FAIL: Nemesis 1.0.4.2 buses missing (Register " + (reg != null) + ", NewName " + (nn != null) + ")");
			}
			else
			{
				int fake = 0x7FFE0000 + (Environment.TickCount & 0xFFF);
				string a = nn("laramie");
				string first = reg(fake, "Testbench Alpha", "TestBench");
				string second = reg(fake, "Testbench Bravo", "TestBench");
				bool ok = !string.IsNullOrEmpty(a) && first == "Testbench Alpha" && second == "Testbench Alpha";
				if (!ok)
				{
					fails++;
				}
				Log.Info("[OWNERS] names " + (ok ? "PASS" : "FAIL") + ": NewName(laramie)='" + (a ?? "null") + "', first='" + first + "', second offer kept '" + second + "' (must stay Testbench Alpha)");
			}
		}
		catch (Exception ex)
		{
			fails++;
			Log.Info("[OWNERS] names FAIL: " + ex.Message);
		}
		// Captives (Hostage)
		try
		{
			Func<string, int, string, string, string, string> cs = Bus<Func<string, int, string, string, string, string>>("HostageMod.v1.CaptiveState");
			if (cs == null)
			{
				fails++;
				Log.Info("[OWNERS] captives FAIL: Hostage 0.6.159 CaptiveState bus missing");
			}
			else
			{
				string id = "tb:owners" + (Environment.TickCount & 0xFFFF);
				string r1 = cs(id, 0, "Testbench Captive", "captured", "TestBench check");
				string r2 = cs(id, 0, "Somebody Else", "bound", "TestBench check");
				string r3 = cs(id, 0, "Testbench Captive", "released", "TestBench check done");
				bool ok2 = r1 == "ok" && r2 != null && r2.StartsWith("name kept") && r3 == "ok";
				if (!ok2)
				{
					fails++;
				}
				Log.Info("[OWNERS] captives " + (ok2 ? "PASS" : "FAIL") + ": captured '" + r1 + "', renamed attempt '" + r2 + "' (must be 'name kept'), released '" + r3 + "'");
			}
		}
		catch (Exception ex2)
		{
			fails++;
			Log.Info("[OWNERS] captives FAIL: " + ex2.Message);
		}
		// Law (Downed)
		try
		{
			Func<string, bool> cl = Bus<Func<string, bool>>("DownedMod.v1.ClearLaw");
			bool ok3 = cl != null && cl("pursuit: TestBench owners check");
			if (!ok3)
			{
				fails++;
			}
			Log.Info("[OWNERS] law " + (ok3 ? "PASS" : "FAIL") + ": Downed 0.1.35 ClearLaw " + ((cl == null) ? "bus missing" : "answered") + " (pursuit only, bounty kept)");
		}
		catch (Exception ex3)
		{
			fails++;
			Log.Info("[OWNERS] law FAIL: " + ex3.Message);
		}
		// Buses Downed needs (Outfit)
		try
		{
			Func<int> ca = Bus<Func<int>>("OutfitMod.v1.CrewAlive");
			Func<float, float, float, float, string> hn = Bus<Func<float, float, float, float, string>>("OutfitMod.v1.HostileNear");
			bool ok4 = ca != null && hn != null;
			if (!ok4)
			{
				fails++;
			}
			Log.Info("[OWNERS] buses " + (ok4 ? "PASS" : "FAIL") + ": Outfit 0.7.537 CrewAlive " + ((ca != null) ? ca().ToString() : "missing") + ", HostileNear " + ((hn != null) ? "up" : "missing"));
		}
		catch (Exception ex4)
		{
			fails++;
			Log.Info("[OWNERS] buses FAIL: " + ex4.Message);
		}
		sum = (fails == 0) ? "[OWNERS] ALL PASS - names, captives, law and buses each go through their one owner" : ("[OWNERS] FAIL " + fails + " owner check(s) - see the lines above");
		Log.Info(sum);
		return (fails == 0) ? "Owners check: ALL PASS (names, captives, law, buses)." : ("Owners check: " + fails + " FAIL - see TestBench.log [OWNERS].");
	}
}
