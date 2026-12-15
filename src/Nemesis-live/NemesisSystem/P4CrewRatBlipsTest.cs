using System.Text;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4CrewRatBlipsTest
{
	internal static string Run(NemesisMod m, string c)
	{
		if (c == "crewratknow")
		{
			int num = 0;
			long intelAt = m.GameMinutesNow();
			for (int i = 0; i < P4Rats.Rats.Count; i++)
			{
				P4Rat p4Rat = P4Rats.Rats[i];
				if (p4Rat.Side == "crew" && p4Rat.State == "active")
				{
					p4Rat.Intel = true;
					p4Rat.IntelAt = intelAt;
					num++;
					P4Log.Line("[RATS] TESTBENCH you now know " + p4Rat.Name + " is a rat");
				}
			}
			if (num != 0)
			{
				return "Nemesis 2.57: you now know " + num + " crew rat(s). Stand within " + P4Spot.get_Cfg().RatM.ToString("0") + "x" + P4Spot.get_Cfg().IntelMult.ToString("0.#") + " m of him with ANOTHER crew man near you, then run crewratblip.";
			}
			return "Nemesis 2.57: no active crew rat - run ratcrew first.";
		}
		P4SpotCfg cfg = P4Spot.get_Cfg();
		StringBuilder stringBuilder = new StringBuilder("Nemesis 2.57 crewratblip: ");
		string text = "CH|1|Bill Smith|1234\nCH|1|Jo/Ann|77\nCH|2|Bill Smith|9\nbad";
		bool flag = P4CrewRatRules.Handle(text, "Bill Smith") == 1234 && P4CrewRatRules.Handle(text, "Jo|Ann") == 77 && P4CrewRatRules.Handle(text, "Nobody") == 0 && P4CrewRatRules.Handle(null, "Bill Smith") == 0 && !P4CrewRatRules.Allowed(cfg.GuardGate ? cfg : new P4SpotCfg(), 1, ratInGuardRange: true) && P4CrewRatRules.Allowed(cfg.GuardGate ? cfg : new P4SpotCfg(), 2, ratInGuardRange: true);
		stringBuilder.Append(flag ? "self-check PASS. " : "self-check FAIL. ");
		stringBuilder.Append("[Spotting] CrewRatBlips=" + cfg.CrewRatBlips + " RatBlips=" + cfg.RatBlips + " GuardGate=" + cfg.GuardGate + ". ");
		string text2 = P4CrewRatBlips.Text();
		if (text2 == null)
		{
			stringBuilder.Append("INFO: Outfit.v1.CrewHandles key absent (Outfit 0.7.404+ not loaded or [Bus] CrewHandles=false) - no crew-rat blips by design.");
			return Done(stringBuilder);
		}
		stringBuilder.Append("CrewHandles up, " + ((text2.Length != 0) ? text2.Split('\n').Length : 0) + " crew man/men published. ");
		Ped character = Game.Player.Character;
		Vector3 vector = ((character != null) ? character.Position : default(Vector3));
		int guards = P4Spot.GuardsNow(m);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < P4Rats.Rats.Count; j++)
		{
			P4Rat p4Rat2 = P4Rats.Rats[j];
			if (!P4CrewRatRules.Known(p4Rat2.Side, p4Rat2.State, p4Rat2.Intel))
			{
				continue;
			}
			num2++;
			int num5 = P4CrewRatRules.Handle(text2, p4Rat2.Name);
			if (num5 == 0)
			{
				stringBuilder.Append(p4Rat2.Name + ": not spawned / name not in CrewHandles; ");
				continue;
			}
			float num6 = -1f;
			try
			{
				num6 = (new Ped(num5).Position - vector).Length();
			}
			catch
			{
			}
			bool num7 = num6 >= 0f && num6 <= P4SpotRules.Radius(cfg, cfg.RatM, intel: true);
			bool flag2 = P4CrewRatRules.Allowed(cfg, guards, num6 >= 0f && num6 <= cfg.GuardM);
			bool flag3 = P4Spot.HasBlip(num5);
			if (num7 && flag2 && cfg.CrewRatBlips && cfg.RatBlips)
			{
				num3++;
				if (flag3)
				{
					num4++;
				}
			}
			stringBuilder.Append(p4Rat2.Name + " ped " + num5 + " " + num6.ToString("0") + " m, guards near you " + guards + (flag2 ? "" : " (none besides him)") + ", blip " + (flag3 ? "ON" : "off") + "; ");
		}
		if (num2 == 0)
		{
			stringBuilder.Append("INFO: no known crew rat (run ratcrew, then crewratknow).");
		}
		else if (num3 == 0)
		{
			stringBuilder.Append("INFO: no known crew rat is in range with another guard right now.");
		}
		else
		{
			stringBuilder.Append((num4 == num3) ? ("PASS: " + num4 + "/" + num3 + " blipped.") : ("WAIT/FAIL: " + num4 + "/" + num3 + " blipped (blips update every tick - run again in 2 s; still missing = FAIL)."));
		}
		return Done(stringBuilder);
	}

	private static string Done(StringBuilder sb)
	{
		string text = sb.ToString();
		P4Log.Line("[CREWRATBLIP-TEST] " + text);
		return text;
	}
}
