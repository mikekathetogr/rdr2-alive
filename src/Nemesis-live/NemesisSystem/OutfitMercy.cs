using System;
using System.Collections.Generic;

namespace NemesisSystem;

public static class OutfitMercy
{
	public const string Version = "nemesis-mercy 1.0";

	public static string Mercy(int handle, string recId, string gangId, string how, int joy, bool allowLeave)
	{
		try
		{
			NemesisMod mod = OutfitTurf.get_Mod();
			if (mod == null)
			{
				return "";
			}
			NemesisRecord nemesisRecord = null;
			List<NemesisRecord> roster = mod.Roster;
			if (!string.IsNullOrEmpty(recId) && roster != null)
			{
				for (int i = 0; i < roster.Count; i++)
				{
					NemesisRecord nemesisRecord2 = roster[i];
					if (nemesisRecord2 != null && nemesisRecord2.Id == recId)
					{
						nemesisRecord = nemesisRecord2;
						break;
					}
				}
			}
			if (nemesisRecord == null && handle != 0)
			{
				nemesisRecord = mod.RecordAt(handle);
			}
			if (joy < 0)
			{
				joy = 0;
			}
			if (joy > 100)
			{
				joy = 100;
			}
			if (how == "resent")
			{
				if (nemesisRecord == null)
				{
					return "";
				}
				if (joy > 0)
				{
					mod.Remember(nemesisRecord, "Anger", joy, "you let him go like a stray dog");
				}
				mod.SaveRoster();
				return "resent " + nemesisRecord.Name;
			}
			if (nemesisRecord != null)
			{
				nemesisRecord.TimesSpared++;
				if (joy > 0)
				{
					mod.Remember(nemesisRecord, "Joy", joy, "you let him go");
				}
				if (allowLeave)
				{
					mod.SparedHim(nemesisRecord, "Outfit release (" + how + ")");
				}
				else
				{
					mod.NoteMercy(Gangs.Of(nemesisRecord), nemesisRecord.Name, nemesisRecord.Id);
				}
				mod.SaveRoster();
				return "spared " + nemesisRecord.Name + " (times " + nemesisRecord.TimesSpared + ")";
			}
			Gang gang = (string.IsNullOrEmpty(gangId) ? null : Gangs.ById(gangId));
			if (gang == null)
			{
				return "";
			}
			mod.NoteMercy(gang, null, "h" + handle);
			return "mercy noted with the " + gang.Name;
		}
		catch (Exception ex)
		{
			OutfitGang.Log("OutfitMercy.Mercy: " + ex.Message);
			return "";
		}
	}
}
