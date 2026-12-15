using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.475 (Mike 12 Dec 01:29-01:33, Q10 "guns on the ground ... loot bodies doesnt work ... loot nearby around 25 meters?",
// Q11 "and loot everything?", Q14 "wheres my trauma pack"): F3 "Loot bodies" only searched bodies, so loose guns (e.g. the
// ones a frisk drops at a man's feet) stayed on the ground, and crew looting never gave medical supplies. Now the row is
// "Loot the area": your men search the bodies (as before), then pick up every loose gun lying within LootAreaGunsM (25 m)
// of you into the arms stockpile (their carry limit still applies), and every body they search rolls Wounds' medical loot
// for you (Wounds 0.9.9.104+). With no bodies around, they still sweep the loose guns. Cash on bodies unchanged; ammo is
// not touched. Kill switch: Outfit.ini LootArea=false (back to bodies only).
public sealed partial class OutfitScript
{
	private void CrewMedLoot07475(int body)
	{
		if (!Cfg.LootArea || body == 0)
		{
			return;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.CrewLootedBody") is Action<int> a)
			{
				a(body);
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[LOOTAREA] med loot: " + ex.Message);
		}
	}

	private int LooseGuns07475(Follower f)
	{
		if (!Cfg.LootArea || !Cfg.ArmsStockEnabled)
		{
			return 0;
		}
		SaveData d = Store.Data;
		if (d.ArmsStock == null)
		{
			d.ArmsStock = new List<string>();
		}
		Vector3 me = PPos;
		int got = 0;
		int seen = 0;
		bool full = false;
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
				if (Dist(op, me) > Cfg.LootAreaGunsM)
				{
					continue;
				}
				bool pickup;
				string w = BagGunsResolve(h, out pickup);
				if (w == null || !pickup)
				{
					continue;
				}
				bool att = true;
				try
				{
					att = ENTITY.IS_ENTITY_ATTACHED(h);
				}
				catch
				{
				}
				if (att)
				{
					continue;
				}
				seen++;
				if (d.ArmsStock.Count >= Cfg.ArmsStockMax)
				{
					full = true;
					continue;
				}
				if (f != null && CrewCarryLeft07461(f) <= 0)
				{
					full = true;
					continue;
				}
				N.DeleteObject(h);
				if (f != null && CrewKeepGun07452(f, w))
				{
					got++;
					continue;
				}
				d.ArmsStock.Add(w);
				if (f != null)
				{
					CrewCarryAdd07461(f);
				}
				got++;
				Log.Info("[LOOTAREA] " + (f?.M?.Name ?? "your men") + " picked up loose " + w + " " + Dist(op, me).ToString("0") + " m from you - stockpile " + d.ArmsStock.Count);
			}
			catch (Exception ex)
			{
				Log.Dbg("[LOOTAREA] " + ex.Message);
			}
		}
		got += DeadGunsNear07539(f, me);
		if (got > 0)
		{
			Store.Dirty();
			Say((f?.M?.Name ?? "Your men") + " pick up " + got + " gun" + ((got == 1) ? "" : "s") + " for the stockpile.");
		}
		if (full)
		{
			Say("Some guns stay on the ground - " + ((d.ArmsStock.Count >= Cfg.ArmsStockMax) ? "the stockpile is full." : "your man can't carry more."));
		}
		Log.Info("[LOOTAREA] loose-gun sweep: " + seen + " loose gun(s) within " + Cfg.LootAreaGunsM.ToString("0") + " m, " + got + " taken" + (full ? " (some left: full)" : ""));
		return got;
	}

	// No bodies near: still sweep loose guns with the nearest free rider. Returns true when it handled the order.
	private bool LooseGunsOnly07475()
	{
		if (!Cfg.LootArea)
		{
			return false;
		}
		Follower f = (from x in Riders()
			where !HubHeld(x.Ped)
			orderby Dist(N.Coords(x.Ped), PPos)
			select x).FirstOrDefault();
		if (f == null)
		{
			return false;
		}
		int got = LooseGuns07475(f) + LooseAmmo07481();
		if (got == 0)
		{
			Say("No bodies or loose guns within reach.");
		}
		return true;
	}
}