using System;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.481 (Mike 12 Dec 09:37, B: "sure. long as it doesnt break anything."): after "Loot the area", your men gather the
// loose non-gun pick-ups lying within LootAreaGunsM (ammo boxes / cartridges dropped by the dead) and set them down at
// your feet, so YOU pick them up the vanilla way and get the vanilla amount - no ammo number is written by the mod.
// Kill switch: Outfit.ini LootAreaAmmo=false.
public sealed partial class OutfitScript
{
	private int LooseAmmo07481()
	{
		if (!Cfg.LootArea || !Cfg.LootAreaAmmo)
		{
			return 0;
		}
		Vector3 me = PPos;
		int moved = 0;
		Prop[] objs;
		try
		{
			objs = World.GetAllObjects();
		}
		catch
		{
			return 0;
		}
		foreach (Prop pr in objs)
		{
			int h = 0;
			try
			{
				h = pr.Handle;
			}
			catch
			{
				continue;
			}
			if (h == 0)
			{
				continue;
			}
			try
			{
				Vector3 op = N.Coords(h);
				float d = Dist(op, me);
				if (d > Cfg.LootAreaGunsM || d < 1.5f)
				{
					continue;
				}
				bool pickup = false;
				try
				{
					pickup = OBJECT.IS_OBJECT_A_PORTABLE_PICKUP(h) || OBJECT.DOES_PICKUP_OBJECT_EXIST(h);
				}
				catch
				{
				}
				if (!pickup || ENTITY.IS_ENTITY_ATTACHED(h))
				{
					continue;
				}
				if (BagGunsResolve(h, out var _) != null)
				{
					continue;
				}
				float a = (float)(moved * 0.9);
				Vector3 to = new Vector3(me.X + (float)Math.Cos(a) * 0.8f, me.Y + (float)Math.Sin(a) * 0.8f, me.Z);
				ENTITY.SET_ENTITY_COORDS(h, to.X, to.Y, to.Z, xAxis: false, yAxis: false, zAxis: false, clearArea: false);
				try
				{
					OBJECT.PLACE_OBJECT_ON_GROUND_PROPERLY(h, p1: false);
				}
				catch
				{
				}
				moved++;
				Log.Info("[LOOTAMMO] moved loose pick-up model 0x" + N.Model(h).ToString("X8") + " from " + d.ToString("0") + " m to your feet (0.7.481)");
			}
			catch (Exception ex)
			{
				Log.Dbg("[LOOTAMMO] " + ex.Message);
			}
		}
		if (moved > 0)
		{
			Say("Your men pile " + moved + " loose " + ((moved == 1) ? "pick-up" : "pick-ups") + " (ammo and the like) at your feet.");
		}
		return moved;
	}
}