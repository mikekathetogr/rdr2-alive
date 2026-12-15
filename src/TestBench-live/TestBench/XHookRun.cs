using System;

namespace TestBench;

internal static class XHookRun
{
	public static readonly string[] Mods = new string[5] { "Honor", "NemesisMod", "WoundsMod", "OutfitMod", "GangWar2" };

	public const string Dec10Off = "The later 10 Dec rows are off ([TestBench] Dec10Rows=false or TonightRows=false). Nothing was run.";

	public static string NeedType(string mod, string cmd, out string need)
	{
		need = null;
		string text = (cmd ?? "").ToLowerInvariant();
		if (mod == "NemesisMod")
		{
			switch (text)
			{
			case "crewlow":
			case "crewhigh":
			case "crewlive":
			case "crewforce":
			case "crewjudge":
				need = "Nemesis 2.53";
				return "NemesisSystem.P4CrewThreat";
			case "dangerprobe":
			case "dangerforce":
			case "dangerjudge":
				need = "Nemesis 2.54";
				return "NemesisSystem.P4Danger";
			case "ratcrew":
			case "ratenemy":
			case "ratletter":
			case "ratroll":
			case "ratjudge":
			case "ratclear":
			case "spotintel":
			case "ratintel":
			case "spotjudge":
				need = "Nemesis 2.55";
				return "NemesisSystem.P4Rats";
			case "warlink":
				need = "Nemesis 2.56";
				return "NemesisSystem.P4WarLink";
			case "crewratknow":
			case "crewratblip":
				need = "Nemesis 2.57";
				return "NemesisSystem.P4CrewRatBlips";
			case "cfbus":
				need = "Nemesis 2.58";
				return "NemesisSystem.P4ComingBus";
			}
		}
		if (mod == "OutfitMod")
		{
			switch (text)
			{
			case "holdfire":
				need = "Outfit 0.7.400";
				return "OutfitMod.HoldFire07396";
			case "campguard":
				need = "Outfit 0.7.399";
				return "OutfitMod.CampGuard07399";
			case "census":
				need = "Outfit 0.7.403";
				return "OutfitMod.Crowd07398";
			case "crewhandles":
				need = "Outfit 0.7.404";
				return "OutfitMod.CrewHandles07404";
			case "cfwarn":
				need = "Outfit 0.7.405";
				return "OutfitMod.ComingForYou07405";
			case "calltier":
				need = "Outfit 0.7.406";
				return "OutfitMod.CallTier";
			}
		}
		if (mod == "GangWar2")
		{
			switch (text)
			{
			case "autowar":
			case "campwar":
			case "warflag":
				need = "GangWar2 2.0.3";
				return "GangWar2.Core.AwProbe";
			}
		}
		return null;
	}

	public static bool IsDec10Cmd(string cmd)
	{
		string text = (cmd ?? "").ToLowerInvariant();
		switch (text)
		{
		default:
			return text == "cfwarn";
		case "warlink":
		case "crewratknow":
		case "crewratblip":
		case "cfbus":
		case "crewhandles":
			return true;
		}
	}

	public static bool ArgJoined(string cmd)
	{
		if (!string.Equals(cmd, "cfwarn", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(cmd, "calltier", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string ArgFor(string step, string cmd, string arg)
	{
		if (!ArgJoined(cmd) || step == null)
		{
			return arg;
		}
		string[] array = step.Split(':');
		if (array.Length <= 4)
		{
			return arg;
		}
		return string.Join(" ", array, 3, array.Length - 3);
	}

	public static bool ModOk(string mod)
	{
		string[] mods = Mods;
		for (int i = 0; i < mods.Length; i++)
		{
			if (mods[i] == mod)
			{
				return true;
			}
		}
		return false;
	}

	public static string Line(string mod, string cmd, string reply)
	{
		return "[XHOOK] " + mod + " " + cmd + ": " + (reply ?? "").Replace("\r", " ").Replace("\n", " ");
	}

	public static string Do(string mod, string cmd, string arg)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (!ModOk(mod))
			{
				return "xhook: unknown mod " + mod + " (Honor, NemesisMod, WoundsMod, OutfitMod or GangWar2).";
			}
			if (string.IsNullOrEmpty(cmd))
			{
				return "xhook: no command.";
			}
			string need;
			string text = NeedType(mod, cmd, out need);
			if (!PatchMenuCore.Tonight && (text != null || mod == "OutfitMod" || mod == "GangWar2"))
			{
				return "Tonight's rows are off ([TestBench] TonightRows=false).";
			}
			if (!PatchMenuCore.Dec10Shown && IsDec10Cmd(cmd))
			{
				Log.Info(Line(mod, cmd, "The later 10 Dec rows are off ([TestBench] Dec10Rows=false or TonightRows=false). Nothing was run."));
				return "The later 10 Dec rows are off ([TestBench] Dec10Rows=false or TonightRows=false). Nothing was run.";
			}
			if (!PatchMenuCore.CallTierShown && string.Equals(cmd, "calltier", StringComparison.OrdinalIgnoreCase))
			{
				Log.Info(Line(mod, cmd, "The Outfit 0.7.406 call-tier rows are off ([TestBench] CallTierRows=false). Nothing was run."));
				return "The Outfit 0.7.406 call-tier rows are off ([TestBench] CallTierRows=false). Nothing was run.";
			}
			if (text != null && Bridges.HostageType(text) == null)
			{
				string text2 = "INFO: needs " + need + " (the loaded " + mod.Replace("Mod", "") + " has no " + cmd + " test). Nothing was run, nothing spawned.";
				Log.Info(Line(mod, cmd, text2));
				return text2;
			}
			string text3 = Bridges.Hook(mod, cmd, arg ?? "");
			Log.Info(Line(mod, cmd, text3));
			return text3;
		}
		catch (Exception ex)
		{
			return "could not run " + mod + " test " + cmd + " (" + ex.Message + ")";
		}
	}
}
