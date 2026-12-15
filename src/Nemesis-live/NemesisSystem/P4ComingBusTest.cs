using System;

namespace NemesisSystem;

internal static class P4ComingBusTest
{
	internal static string Run(NemesisMod m, string c)
	{
		bool flag = P4ComingRules.Line("laramie", 87.4f, 5, "squad") == "CF|1|laramie|87|5|squad" && P4ComingRules.Line("a|b", -3f, -1, "nonsense") == "CF|1|a_b|-1|0|squad" && P4ComingRules.KindSource("Sniper", attack: false, forced: false) == "assassin" && P4ComingRules.KindSource("Idle", attack: false, forced: false) == null && P4ComingRules.KindSource("Idle", attack: false, forced: true) == "test";
		object obj = null;
		try
		{
			obj = AppDomain.CurrentDomain.GetData("Nemesis.v1.ComingForYou");
		}
		catch
		{
		}
		Func<string> func = obj as Func<string>;
		string text = func?.Invoke();
		string text2 = "";
		try
		{
			text2 = P4ComingBus.Build(m);
		}
		catch (Exception ex)
		{
			text2 = "build error: " + ex.Message;
		}
		string text3 = "Nemesis 2.58 cfbus: self-check " + (flag ? "PASS" : "FAIL") + ". Key Nemesis.v1.ComingForYou " + ((func != null) ? "UP" : ((obj == null) ? "ABSENT ([Bus] ComingForYou=false or not ticked yet)" : ("WRONG TYPE " + obj.GetType().Name))) + ". Lines via the bus: " + ((text == null) ? "-" : ((text.Length == 0) ? "(none - nothing coming)" : text.Replace("\n", " ; "))) + ". Fresh rebuild now: " + ((text2.Length == 0) ? "(none)" : text2.Replace("\n", " ; ")) + ".";
		P4Log.Line("[CFBUS-TEST] " + text3);
		return text3;
	}
}
