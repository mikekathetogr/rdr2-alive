using System;
using System.Collections.Generic;

namespace Favors.Core;

internal static class MissionGen
{
	public static readonly MissionSite[] Sites = new MissionSite[10]
	{
		new MissionSite("hrt_roadcamp_south", "heartlands", "the roadside camp south of Valentine", -191.8f, 294.7f, 97.5f),
		new MissionSite("hrt_roadcamp_east", "heartlands", "the roadside camp east of Valentine", 182.8f, 344.3f, 121.4f),
		new MissionSite("hrt_oil_fields", "heartlands", "the Heartland Oil Fields", 515f, 645f, 115f),
		new MissionSite("hrt_flatneck", "heartlands", "Flatneck Station", -305f, -352f, 88f),
		new MissionSite("bgv_roadcamp", "big_valley", "the roadside camp east of Strawberry", -1118.4f, -220.2f, 91.2f),
		new MissionSite("bgv_wallace", "big_valley", "Wallace Station", -1275f, 418f, 95f),
		new MissionSite("bgv_riggs", "big_valley", "Riggs Station", -1070f, -560f, 83f),
		new MissionSite("roa_roadcamp", "roanoke", "the roadside camp in Roanoke Ridge", 2440f, 644f, 70.4f),
		new MissionSite("roa_vanhorn", "roanoke", "Van Horn Trading Post", 2990f, 610f, 46f),
		new MissionSite("scm_roadcamp", "scarlett_meadows", "the roadside camp north of Rhodes", 1334.9f, -594.7f, 76.2f)
	};

	public static readonly MissionTell[] Tells = new MissionTell[3]
	{
		new MissionTell
		{
			Id = "smoke",
			Brief = "He can't go ten minutes without a smoke. He's the one with the cigarette.",
			MarkScenario = "WORLD_HUMAN_SMOKE",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_GUARD_SCOUT", "WORLD_HUMAN_GUARD_LAZY", "WORLD_HUMAN_DRINKING" }
		},
		new MissionTell
		{
			Id = "drink",
			Brief = "He drinks on the job. Look for the man with the bottle.",
			MarkScenario = "WORLD_HUMAN_DRINKING",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_GUARD_LAZY", "WORLD_HUMAN_GUARD_SCOUT" }
		},
		new MissionTell
		{
			Id = "sit",
			Brief = "Bad leg. He's the one sitting on the ground while the others stand.",
			MarkScenario = "WORLD_HUMAN_SIT_GROUND",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_GUARD_SCOUT", "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_GUARD_LAZY" }
		}
	};

	public static readonly string GuardScenario = "WORLD_HUMAN_GUARD_SCOUT";

	private static readonly string[] First = new string[16]
	{
		"Silas", "Abner", "Jeb", "Cyrus", "Eli", "Wade", "Ezra", "Hollis", "Amos", "Virgil",
		"Otto", "Lem", "Rufus", "Clem", "Jasper", "Moses"
	};

	private static readonly string[] Last = new string[16]
	{
		"Crane", "Pruitt", "Dobbs", "Kettle", "Marsh", "Brannigan", "Tolliver", "Haskell", "Pike", "Grimes",
		"Sutter", "Vickers", "Lacey", "Rook", "Fenn", "Calloway"
	};

	public static string DistrictOf(string town)
	{
		return (town ?? "").Trim().ToLowerInvariant() switch
		{
			"valentine" => "heartlands", 
			"strawberry" => "big_valley", 
			"rhodes" => "scarlett_meadows", 
			"annesburg" => "roanoke", 
			"blackwater" => "great_plains", 
			"saint denis" => "bayou_nwa", 
			"armadillo" => "cholla_springs", 
			"tumbleweed" => "gaptooth_ridge", 
			_ => "heartlands", 
		};
	}

	public static float[] TownSpot(string town)
	{
		return (town ?? "").Trim().ToLowerInvariant() switch
		{
			"strawberry" => new float[3] { -1789.69f, -387.86f, 160.33f }, 
			"rhodes" => new float[3] { 1328.17f, -1293.22f, 77.02f }, 
			"annesburg" => new float[3] { 2932.45f, 1302.07f, 44.48f }, 
			"blackwater" => new float[3] { -785.28f, -1323.79f, 44.88f }, 
			"saint denis" => new float[3] { 2824.86f, -1319.7f, 46.75f }, 
			"armadillo" => new float[3] { -3687.33f, -2622.47f, -13.43f }, 
			"tumbleweed" => new float[3] { -5485.73f, -2938.13f, -0.39f }, 
			_ => new float[3] { -324.63f, 803.98f, 117.88f }, 
		};
	}

	public static MissionTell Tell(string id)
	{
		MissionTell[] tells = Tells;
		foreach (MissionTell missionTell in tells)
		{
			if (missionTell.Id == id)
			{
				return missionTell;
			}
		}
		MissionTell missionTell2 = DailyLife.Tell(id);
		if (missionTell2 != null && missionTell2.Id == id)
		{
			return missionTell2;
		}
		return Tells[0];
	}

	public static string Name(int roll, int salt)
	{
		int num = Math.Abs(roll * 31 + salt * 7) % First.Length;
		int num2 = Math.Abs(roll * 17 + salt * 13 + 5) % Last.Length;
		return First[num] + " " + Last[num2];
	}

	public static string GiverRole(string defId)
	{
		switch (defId)
		{
		case "debt":
			return "storekeeper";
		case "witness":
			return "witness";
		case "deserter":
			return "deserter";
		default:
		{
			FavorDef favorDef = Catalog.Find(defId);
			if (favorDef == null || string.IsNullOrEmpty(favorDef.GiverRole))
			{
				return "local";
			}
			return favorDef.GiverRole;
		}
		}
	}

	public static string WinBranch(string defId)
	{
		return defId switch
		{
			"deserter" => "extract", 
			"witness" => "sheriff", 
			"debt" => "look", 
			_ => NewDef(defId)?.WinBranchId, 
		};
	}

	public static string AliveBranch(string defId)
	{
		FavorDef favorDef = NewDef(defId);
		if (favorDef != null && !string.IsNullOrEmpty(favorDef.AliveBranchId))
		{
			return favorDef.AliveBranchId;
		}
		return null;
	}

	private static FavorDef NewDef(string defId)
	{
		FavorDef favorDef = Catalog.Find(defId);
		if (favorDef == null || !favorDef.IsNew || string.IsNullOrEmpty(favorDef.WinBranchId))
		{
			return null;
		}
		return favorDef;
	}

	public static bool Supports(string defId)
	{
		return WinBranch(defId) != null;
	}

	public static MissionPlan Plan(FavorInstance f, int roll, MissionsConfig cfg, RosterSnap roster = null, int hour = -1)
	{
		if (f == null || !Supports(f.DefId))
		{
			return null;
		}
		cfg = cfg ?? new MissionsConfig();
		string text = DistrictOf(f.Town);
		List<MissionSite> list = new List<MissionSite>();
		MissionSite[] sites = Sites;
		foreach (MissionSite missionSite in sites)
		{
			if (missionSite.District == text)
			{
				list.Add(missionSite);
			}
		}
		if (list.Count == 0)
		{
			sites = Sites;
			foreach (MissionSite missionSite2 in sites)
			{
				if (missionSite2.District == "heartlands")
				{
					list.Add(missionSite2);
				}
			}
		}
		MissionSite missionSite3 = list[Math.Abs(roll) % list.Count];
		MissionTell missionTell = Tells[Math.Abs(roll / 3 + f.DefId.Length) % Tells.Length];
		float[] array = TownSpot(f.Town);
		MissionPlan missionPlan = new MissionPlan
		{
			FavorId = f.Id,
			DefId = f.DefId,
			Town = f.Town,
			District = text,
			Faction = f.Faction,
			FactionName = Catalog.Name(f.Faction),
			GiverRole = GiverRole(f.DefId),
			Giver = Name(roll, 1),
			Mark = Name(roll, 2),
			SiteId = missionSite3.Id,
			SiteName = missionSite3.Name,
			SX = missionSite3.X,
			SY = missionSite3.Y,
			SZ = missionSite3.Z,
			TellId = missionTell.Id,
			GX = array[0],
			GY = array[1],
			GZ = array[2],
			Decoys = Math.Max(1, Math.Min(5, cfg.Decoys)),
			Guards = Math.Max(0, Math.Min(4, cfg.Guards)),
			PayCents = 100 * Math.Max(0, (f.DefId == "debt") ? cfg.PayDebt : ((f.DefId == "witness") ? cfg.PayWitness : ((f.DefId == "deserter") ? cfg.PayDeserter : (NewDef(f.DefId)?.PayDollars ?? cfg.PayDeserter)))),
			QuietBonusCents = 100 * Math.Max(0, cfg.QuietBonus)
		};
		if (missionPlan.Mark == missionPlan.Giver)
		{
			missionPlan.Mark = Name(roll + 1, 2);
		}
		if (roster != null)
		{
			ApplyRoster(missionPlan, roll, roster);
		}
		if (cfg.TargetsDailyLife)
		{
			LifeSite lifeSite = DailyLife.Pick(f.Town, roll, hour);
			if (lifeSite != null)
			{
				missionPlan.SiteId = lifeSite.Id;
				missionPlan.SiteName = lifeSite.Name;
				missionPlan.SX = lifeSite.X;
				missionPlan.SY = lifeSite.Y;
				missionPlan.SZ = lifeSite.Z;
				missionPlan.LifeKind = lifeSite.Kind;
				missionPlan.TellId = DailyLife.TellId(lifeSite.Kind);
				if (!string.IsNullOrEmpty(missionPlan.RosterWhy))
				{
					missionPlan.RosterWhy = missionPlan.RosterWhy + ", daily life at " + lifeSite.Name;
				}
			}
		}
		if (cfg.RotateFavors)
		{
			float num = ((cfg.MaxTargetM > 0f) ? cfg.MaxTargetM : 1500f);
			bool flag = !Rotation.WithinCap(missionPlan.GX, missionPlan.GY, missionPlan.SX, missionPlan.SY, num);
			bool flag2 = !string.IsNullOrEmpty(cfg.AvoidSiteId) && string.Equals(missionPlan.SiteId, cfg.AvoidSiteId, StringComparison.OrdinalIgnoreCase);
			if (flag || flag2)
			{
				LifeSite lifeSite2 = (cfg.TargetsDailyLife ? Rotation.PickNear(f.Town, missionPlan.GX, missionPlan.GY, roll, hour, num, cfg.AvoidSiteId) : null);
				if (lifeSite2 != null)
				{
					missionPlan.SiteId = lifeSite2.Id;
					missionPlan.SiteName = lifeSite2.Name;
					missionPlan.SX = lifeSite2.X;
					missionPlan.SY = lifeSite2.Y;
					missionPlan.SZ = lifeSite2.Z;
					missionPlan.LifeKind = lifeSite2.Kind;
					missionPlan.TellId = DailyLife.TellId(lifeSite2.Kind);
				}
				else
				{
					MissionSite missionSite4 = Rotation.PickSiteNear(text, missionPlan.GX, missionPlan.GY, roll, num, cfg.AvoidSiteId);
					if (missionSite4 != null)
					{
						missionPlan.SiteId = missionSite4.Id;
						missionPlan.SiteName = missionSite4.Name;
						missionPlan.SX = missionSite4.X;
						missionPlan.SY = missionSite4.Y;
						missionPlan.SZ = missionSite4.Z;
						missionPlan.LifeKind = "";
					}
					else if (flag)
					{
						missionPlan.SiteId = "town_" + (f.Town ?? "").Trim().ToLowerInvariant().Replace(' ', '_');
						missionPlan.SiteName = "the street in " + (f.Town ?? "town");
						missionPlan.SX = missionPlan.GX;
						missionPlan.SY = missionPlan.GY;
						missionPlan.SZ = missionPlan.GZ;
						missionPlan.LifeKind = "";
					}
				}
				missionPlan.RosterWhy = (string.IsNullOrEmpty(missionPlan.RosterWhy) ? "" : (missionPlan.RosterWhy + "; ")) + (flag ? ("target moved within " + (int)num + " m of the giver") : "target spot rotated (not the last one)") + ": " + missionPlan.SiteName;
			}
		}
		return missionPlan;
	}

	private static void ApplyRoster(MissionPlan p, int roll, RosterSnap roster)
	{
		string why;
		RosterMan rosterMan = NemesisRoster.PickTarget(roster, p.Faction, p.DefId, roll, out why);
		if (rosterMan == null)
		{
			p.MarkSource = "pool";
			p.RosterWhy = "roster fallback mark: " + (why ?? "no roster entry") + " — used pool name " + p.Mark;
		}
		else
		{
			p.Mark = rosterMan.Name;
			p.MarkId = rosterMan.Id;
			p.MarkRole = rosterMan.Role;
			p.MarkCampId = rosterMan.CampId;
			p.MarkSource = "roster";
			p.RosterWhy = why ?? ("roster " + rosterMan.Name);
			if (NemesisRoster.TryCamp(rosterMan.CampId, out var camp))
			{
				p.SiteId = camp.Id;
				p.SiteName = camp.Name;
				p.SX = camp.X;
				p.SY = camp.Y;
				p.SZ = camp.Z;
				p.RosterWhy = p.RosterWhy + ", at " + camp.Name;
			}
			else if (!string.IsNullOrEmpty(rosterMan.CampId))
			{
				p.RosterWhy = p.RosterWhy + "; camp " + rosterMan.CampId + " has no known site, kept " + p.SiteName;
			}
		}
		HashSet<string> blocked = NemesisRoster.RivalSurnames(roster, p.Faction);
		p.Giver = NemesisRoster.TownsmanName(roll, 1, blocked, p.Mark, out var why2);
		if (string.Equals(p.Mark, p.Giver, StringComparison.OrdinalIgnoreCase))
		{
			p.Giver = NemesisRoster.TownsmanName(roll + 11, 3, blocked, p.Mark, out why2);
		}
		if (!string.IsNullOrEmpty(why2))
		{
			p.RosterWhy = (string.IsNullOrEmpty(p.RosterWhy) ? "" : (p.RosterWhy + "; ")) + why2;
		}
	}

	public static string MarkWho(MissionPlan p)
	{
		string text = (string.IsNullOrEmpty(p.MarkRole) ? null : p.MarkRole);
		switch (p.DefId)
		{
		case "debt":
			return "the " + (text ?? "lieutenant") + " from " + p.FactionName + " who forged the note";
		case "witness":
			return "the " + (text ?? "lieutenant") + " from " + p.FactionName + " who shot the lawman";
		case "deserter":
			return "the " + (text ?? "man") + " " + p.FactionName + " sent to drag the deserter back";
		default:
		{
			FavorDef favorDef = NewDef(p.DefId);
			if (favorDef != null && !string.IsNullOrEmpty(favorDef.MarkWho))
			{
				return favorDef.MarkWho.Replace("$role", text ?? (favorDef.MarkLieutenant ? "lieutenant" : "man")).Replace("$rival", p.FactionName ?? "the gang");
			}
			return "a " + (text ?? "man") + " from " + p.FactionName;
		}
		}
	}

	public static List<string> Brief(MissionPlan p)
	{
		List<string> list = new List<string>();
		if (p == null)
		{
			return list;
		}
		MissionTell missionTell = Tell(p.TellId);
		string text = ((p.DefId == "debt") ? "That note is forged. I can prove it, but not while the man who wrote it is breathing." : ((p.DefId == "witness") ? "I saw what I saw. He knows it. If he finds me before the sheriff does, I'm dead." : ((p.DefId == "deserter") ? "I want out, and they sent a man to bring me back in a box. Get to him first." : ((!string.IsNullOrEmpty(NewDef(p.DefId)?.Opener)) ? NewDef(p.DefId).Opener : "I need a man dealt with."))));
		list.Add(p.Giver + " (" + p.GiverRole + "): \"" + text + "\"");
		list.Add("Target: " + p.Mark + ", " + MarkWho(p) + ".");
		list.Add("Where: " + p.SiteName + " (marked on your map). " + (p.Decoys + 1) + " men from " + p.FactionName + " look alike there, " + p.Guards + " on watch.");
		list.Add("How to know him: " + missionTell.Brief + " Aim at a man or walk up close to get a look.");
		list.Add("Now and then he walks off on his own. That's your moment.");
		list.Add("Quiet (bow, knife, throwing knives, no one sees) pays $" + (p.PayCents + p.QuietBonusCents) / 100 + ". Loud pays $" + p.PayCents / 100 + ". Kill the wrong man and they scatter.");
		FavorDef favorDef = NewDef(p.DefId);
		if (favorDef != null && !string.IsNullOrEmpty(favorDef.Objective))
		{
			list.Add(favorDef.Objective + ((AliveBranch(p.DefId) != null) ? " (Alive: hands up, kneeling, hogtied or cuffed. Unseen pays like quiet.)" : ""));
		}
		return list;
	}
}
