using System.Collections.Generic;
using System.Text;

namespace NemesisSystem;

internal static class P4CrewRatStayTest
{
	internal static string Run(NemesisMod m, string c)
	{
		P4RatCfg cfg = P4Rats.get_Cfg();
		StringBuilder stringBuilder = new StringBuilder("Nemesis 2.59 crewratstay: ");
		stringBuilder.Append("[Rats] Enabled=" + cfg.Enabled + " CrewRats=" + cfg.CrewRats + " CrewIdFix=" + cfg.CrewIdFix + ". ");
		if (!cfg.Enabled || !cfg.CrewRats)
		{
			stringBuilder.Append("INFO: crew rats are switched off.");
			return Done(stringBuilder);
		}
		List<string[]> list = P4Rats.CrewRows();
		string text = null;
		string text2 = null;
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list[i];
			string text3 = (array[2] + " " + array[12] + " " + array[13]).ToLowerInvariant();
			if (!text3.Contains(" kid") && !text3.Contains("child"))
			{
				text = "crew:" + array[1];
				text2 = array[2];
				break;
			}
		}
		if (text == null)
		{
			stringBuilder.Append("INFO: no adult crew man in the Outfit YOUR GANG feed - recruit one first.");
			return Done(stringBuilder);
		}
		string text4 = P4RatsTest.Run(m, "ratcrew");
		P4Rat p4Rat = P4Rats.Find(text);
		if (p4Rat == null)
		{
			stringBuilder.Append("FAIL: ratcrew did not make " + text2 + " a crew rat (" + text4 + ").");
			return Done(stringBuilder);
		}
		string state = p4Rat.State;
		int num = P4Rats.GoneCheckNow(cfg);
		string state2 = p4Rat.State;
		stringBuilder.Append(text2 + " crew rat state before the gone check: " + state + ", after: " + state2 + "; crew rows in the feed " + list.Count + "; crew rats marked gone by this check " + num + ". ");
		if (state2 == "active")
		{
			stringBuilder.Append("PASS: the crew rat is still active after the background gone check.");
		}
		else
		{
			stringBuilder.Append("FAIL: the crew rat was marked '" + state2 + "' by the background gone check" + (cfg.CrewIdFix ? "." : " ([Rats] CrewIdFix=false = 2.58 behaviour)."));
		}
		return Done(stringBuilder);
	}

	private static string Done(StringBuilder sb)
	{
		string text = sb.ToString();
		P4Log.Line("[CREWRATSTAY-TEST] " + text);
		return text;
	}
}
