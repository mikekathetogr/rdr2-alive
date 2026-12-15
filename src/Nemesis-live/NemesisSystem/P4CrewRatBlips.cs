using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4CrewRatBlips
{
	internal static int Last = -1;

	internal static string LastLine = "";

	internal static bool KeyUp;

	internal static string Text()
	{
		object obj = null;
		try
		{
			obj = AppDomain.CurrentDomain.GetData("Outfit.v1.CrewHandles");
		}
		catch
		{
		}
		if (!(obj is Func<string> func))
		{
			return null;
		}
		try
		{
			return func() ?? "";
		}
		catch (Exception ex)
		{
			P4Log.Err("crew handles bus", ex);
			return null;
		}
	}

	internal static void Tick(NemesisMod mod, P4SpotCfg c, Vector3 at, HashSet<int> live, Dictionary<int, Blip> blips, HashSet<int> eyeSaid)
	{
		bool flag = false;
		for (int i = 0; i < P4Rats.Rats.Count; i++)
		{
			P4Rat p4Rat = P4Rats.Rats[i];
			if (P4CrewRatRules.Known(p4Rat.Side, p4Rat.State, p4Rat.Intel))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		string text = Text();
		KeyUp = text != null;
		if (text == null)
		{
			return;
		}
		int guards = ((!c.GuardGate) ? 1 : P4Spot.GuardsNow(mod));
		int num = 0;
		for (int j = 0; j < P4Rats.Rats.Count; j++)
		{
			P4Rat p4Rat2 = P4Rats.Rats[j];
			if (!P4CrewRatRules.Known(p4Rat2.Side, p4Rat2.State, p4Rat2.Intel))
			{
				continue;
			}
			int num2 = P4CrewRatRules.Handle(text, p4Rat2.Name);
			if (num2 == 0 || !ENTITY.DOES_ENTITY_EXIST(num2) || PED.IS_PED_DEAD_OR_DYING(num2, p1: true))
			{
				continue;
			}
			Ped ped = new Ped(num2);
			if (P4Rats.ChildPed(ped))
			{
				continue;
			}
			float num3 = (ped.Position - at).Length();
			float num4 = P4SpotRules.Radius(c, c.RatM, intel: true);
			bool flag2 = blips.ContainsKey(num2);
			if (num3 <= num4 || (flag2 && num3 <= num4 + c.RatHoldM))
			{
				if (P4CrewRatRules.Allowed(c, guards, num3 <= c.GuardM))
				{
					live.Add(num2);
					num++;
					if (flag2)
					{
						continue;
					}
					try
					{
						Blip blip = ped.AddBlip(BlipType.BLIP_STYLE_ENEMY);
						if (blip != null)
						{
							blips[num2] = blip;
							LastLine = "[SPOT] your men are watching " + p4Rat2.Name + " - the rat in your crew - " + num3.ToString("0") + " m off, blip on";
							P4Log.Line(LastLine);
						}
					}
					catch (Exception ex)
					{
						P4Log.Err("spot crew rat blip", ex);
					}
				}
				else if (eyeSaid.Add(num2))
				{
					P4Spot.EyeLog("the rat in your crew, " + p4Rat2.Name + ",", num3);
				}
			}
			else
			{
				eyeSaid.Remove(num2);
			}
		}
		Last = num;
	}
}
