using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

public static class OutfitPost
{
	public static string Bind(int ped, string gangId, string recId, string town)
	{
		try
		{
			NemesisMod mod = OutfitTurf.get_Mod();
			if (mod == null || ped == 0 || string.IsNullOrEmpty(gangId))
			{
				return null;
			}
			Gang gang = Gangs.ById(gangId);
			if (gang == null)
			{
				return null;
			}
			NemesisRecord nemesisRecord = null;
			List<NemesisRecord> roster = mod.Roster;
			if (!string.IsNullOrEmpty(recId))
			{
				for (int i = 0; i < roster.Count; i++)
				{
					NemesisRecord nemesisRecord2 = roster[i];
					if (nemesisRecord2 != null && nemesisRecord2.Id == recId && nemesisRecord2.IsAlive && !nemesisRecord2.PresumedDead && nemesisRecord2.Gang == gang.Id)
					{
						nemesisRecord = nemesisRecord2;
						break;
					}
				}
			}
			if (nemesisRecord == null)
			{
				uint modelHash = ENTITY.GET_ENTITY_MODEL(ped);
				nemesisRecord = mod.NewRecord(modelHash, town ?? "", gang);
				nemesisRecord.Gang = gang.Id;
				nemesisRecord.Rank = 1;
				nemesisRecord.Origin = GrudgeOrigin.GangMember;
				nemesisRecord.SeedMember = true;
				nemesisRecord.TimesKilledPlayer = 0;
				nemesisRecord.KilledPlayerAt = DateTime.Now;
				nemesisRecord.Hate = mod.SeedFootSoldierHate(gang, nemesisRecord);
				mod.GiveHomeTown(nemesisRecord, gang);
				roster.Add(nemesisRecord);
				mod.SaveRoster();
				mod.GrudgeLog("OUTFIT POST " + nemesisRecord.Name + " joins the " + gang.Name + " men posted in " + (town ?? "?"));
			}
			NemesisMod.Named named = new NemesisMod.Named();
			named.Name = nemesisRecord.Name;
			named.Title = nemesisRecord.Title ?? "";
			named.Importance = 3;
			named.SeenAt = Game.GameTime;
			named.NamedAt = Game.GameTime;
			named.Affil = gang.Id;
			mod._named[ped] = named;
			return nemesisRecord.Id + "|" + nemesisRecord.Name;
		}
		catch (Exception ex)
		{
			OutfitGang.Log("OutfitPost.Bind: " + ex.Message);
			return null;
		}
	}

	public static string Stranger(int ped, string town)
	{
		try
		{
			NemesisMod mod = OutfitTurf.get_Mod();
			if (mod == null || ped == 0)
			{
				return null;
			}
			uint modelHash = ENTITY.GET_ENTITY_MODEL(ped);
			NemesisRecord nemesisRecord = mod.NewRecord(modelHash, town ?? "");
			nemesisRecord.Rank = 1;
			nemesisRecord.Origin = GrudgeOrigin.Greeted;
			nemesisRecord.TimesKilledPlayer = 0;
			nemesisRecord.KilledPlayerAt = DateTime.Now;
			mod.Roster.Add(nemesisRecord);
			mod.SaveRoster();
			mod.GrudgeLog("OUTFIT RECRUIT " + nemesisRecord.Name + " (a stranger from " + (town ?? "?") + ") rides with you now");
			NemesisMod.Named named = new NemesisMod.Named();
			named.Name = nemesisRecord.Name;
			named.Title = nemesisRecord.Title ?? "";
			named.Importance = 3;
			named.SeenAt = Game.GameTime;
			named.NamedAt = Game.GameTime;
			named.Affil = nemesisRecord.Gang;
			mod._named[ped] = named;
			return nemesisRecord.Id + "|" + nemesisRecord.Name;
		}
		catch (Exception ex)
		{
			OutfitGang.Log("OutfitPost.Stranger: " + ex.Message);
			return null;
		}
	}

	public static void Dead(string recId)
	{
		try
		{
			NemesisMod mod = OutfitTurf.get_Mod();
			if (mod == null || string.IsNullOrEmpty(recId))
			{
				return;
			}
			List<NemesisRecord> roster = mod.Roster;
			for (int i = 0; i < roster.Count; i++)
			{
				NemesisRecord nemesisRecord = roster[i];
				if (nemesisRecord != null && !(nemesisRecord.Id != recId))
				{
					if (nemesisRecord.IsAlive)
					{
						nemesisRecord.IsAlive = false;
						nemesisRecord.PresumedDead = false;
						mod.SaveRoster();
						mod.GrudgeLog("OUTFIT POST " + nemesisRecord.Name + " died at his post");
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			OutfitGang.Log("OutfitPost.Dead: " + ex.Message);
		}
	}

	internal static string KatLife(string id)
	{
		string result = "unknown";
		try
		{
			NemesisMod mod = OutfitTurf.get_Mod();
			if (mod != null && id != null)
			{
				List<NemesisRecord> roster = mod.Roster;
				if (roster != null)
				{
					for (int i = 0; i < roster.Count; i++)
					{
						NemesisRecord nemesisRecord = roster[i];
						if (nemesisRecord != null && nemesisRecord.Id == id)
						{
							result = ((!nemesisRecord.IsAlive) ? "dead" : "alive");
							break;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}
}
