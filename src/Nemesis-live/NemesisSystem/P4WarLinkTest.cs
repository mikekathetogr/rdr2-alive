using System.Text;

namespace NemesisSystem;

internal static class P4WarLinkTest
{
	private static readonly string[] Gangs = new string[11]
	{
		"odriscoll", "lemoyneraiders", "army", "murfree", "skinners", "laramie", "delobo", "bronte", "klan", "wapiti",
		"nightfolk"
	};

	internal static string Run(NemesisMod mod, string c)
	{
		P4ThreatCfg cfg = P4CrewThreat.get_Cfg();
		StringBuilder stringBuilder = new StringBuilder("Nemesis 2.56 warlink: ");
		string text = "WS|1|vdl|laramie|war|2|7|1.75|14\nWS|1|vdl|skinners|war-declared|1|9|1.75|14";
		float mult;
		string why;
		bool flag = P4WarLinkRules.WarFromText(text, "laramie", multFromGangWar2: true, out mult, out why) == 100 && mult == 1.75f && P4WarLinkRules.WarFromText(text, "skinners", multFromGangWar2: true, out mult, out why) == 100 && P4WarLinkRules.WarFromText(text, "delobo", multFromGangWar2: true, out mult, out why) == -1 && P4WarLinkRules.WarFromText("", "laramie", multFromGangWar2: true, out mult, out why) == -1;
		stringBuilder.Append(flag ? "PASS self-check (real WS lines parse). " : "FAIL self-check. ");
		stringBuilder.Append("[CrewThreat] UseWar=" + (cfg.UseWar ? "true" : "false") + " WarLinkFix=" + (cfg.WarLinkFix ? "true" : "false") + " WarLinkMirror=" + (cfg.WarLinkMirror ? "true" : "false") + " WarMultFrom=" + (cfg.WarMultFromGangWar2 ? "gangwar2" : "nemesis") + ". ");
		string source;
		object oldFormat;
		string text2 = P4WarLink.Text(cfg.WarLinkMirror, out source, out oldFormat);
		stringBuilder.Append("source " + source + ((oldFormat != null) ? (" (old 2.53 format object " + oldFormat.GetType().Name + ")") : "") + ", ");
		string[] array = (((text2 ?? "").Length == 0) ? new string[0] : text2.Replace("\r", "\n").Split('\n'));
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim().Length > 0)
			{
				num++;
			}
		}
		stringBuilder.Append(num + " war line(s)" + ((num > 0) ? (" [" + text2.Replace("\n", " ; ") + "]") : "") + ". At war (parsed): ");
		int num2 = 0;
		for (int j = 0; j < Gangs.Length; j++)
		{
			if (P4WarLinkRules.WarFromText(text2, Gangs[j], cfg.WarMultFromGangWar2, out mult, out why) >= 0)
			{
				num2++;
				float num3 = ((mult > 0f) ? mult : cfg.WarSquadMult);
				stringBuilder.Append(Gangs[j] + " x" + num3.ToString("0.##") + " (max squad " + cfg.MaxSquad + "); ");
			}
		}
		if (num2 == 0)
		{
			stringBuilder.Append("none");
		}
		if (num > 0 && num2 == 0)
		{
			stringBuilder.Append(" - INFO: lines present but no Nemesis gang matched, check GangWar2.ini Gangs ids");
		}
		if (!cfg.WarLinkFix)
		{
			stringBuilder.Append(" (WarLinkFix=false: the live squad size uses the old 2.55 reader, so war stays 'none')");
		}
		string text3 = stringBuilder.ToString();
		P4Log.Line("[WARLINK-TEST] " + text3);
		return text3;
	}
}
