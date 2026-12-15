using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

public static class KatTable
{
	public static readonly string[] AllBodies = new string[6] { "awake", "ground", "writhing", "unconscious", "lfd", "dead" };

	public static readonly string[] AllControls = new string[10] { "calm", "hostile", "handsup", "grabbed", "hogtied", "cuffed", "carried", "caged", "follower", "shop" };

	public const string Nobody = "-";

	public static readonly List<KCell> Cells = new List<KCell>
	{
		C("D01", "any", "any", "downed", "H", "hold", "Downed", "patch yourself up"),
		C("D02", "any", "any", "downed", "G", "hold", "Downed", "plead"),
		C("D03", "any", "any", "downed", "R", "hold", "Downed", "give up"),
		C("D04", "any", "any", "downed", "T", "tap", "Downed", "patch / ropes"),
		C("D05", "any", "any", "downed", "Tab", "any", "vanilla", "pickup / wheel"),
		C("P09", "any", "any", "mounted", "H", "hold", "Hostage", "mounted Hands Up"),
		C("C35", "dead", "any", "foot", "H", "hold", "Wounds", "dead card (cause of death)"),
		C("C45", "any", "carried", "foot", "H", "hold", "Wounds", "check the man on your shoulder"),
		C("C03", "awake,ground,writhing,unconscious,lfd", "any", "foot", "H", "hold", "Wounds", "check health / treat"),
		C("C04", "awake", "calm", "foot", "H", "tap", "vanilla", "whistle for your horse (quick tap; Phase 1, Mike 22 Nov). Another H option up (What's the word): tap = next option"),
		C("P02", "any", "any", "foot,mounted", "Tab", "tap", "vanilla", "gun pickup"),
		C("P03", "any", "any", "foot,mounted", "Tab", "hold", "vanilla", "weapon wheel"),
		C("C33", "unconscious,lfd,dead", "any", "foot", "Talk", "any", "-", "no talk to an out / dead man"),
		C("C33a", "awake,ground,writhing", "calm,hostile,handsup,cuffed,caged,follower,shop", "foot", "Talk", "any", "vanilla", "talk"),
		C("C01", "awake", "calm", "foot", "E", "tap", "Hostage", "Hands Up"),
		C("C02", "awake", "calm", "foot", "G", "any", "hub tap-cycle", "Outfit person list"),
		C("C05", "awake", "calm", "foot", "R", "any", "Outfit", "person act"),
		C("C06", "awake", "calm", "foot", "F", "tap", "vanilla", "antagonize"),
		C("C07", "awake", "calm", "foot", "SPACE", "hold", "Outfit", "recruit / shackle"),
		C("C08", "awake", "calm", "foot", "Q", "tap", "Outfit", "next page"),
		C("C09", "awake", "hostile", "foot", "E", "tap", "vanilla", "grapple"),
		C("C12", "awake", "handsup", "foot", "G", "any", "Hostage", "Hostage G list"),
		C("C13", "awake", "handsup", "foot", "E", "tap", "Hostage", "grab / let go"),
		C("C15", "awake", "handsup", "foot", "O", "any", "Hostage", "disarm / rob"),
		C("C16", "awake", "handsup", "foot", "R", "any", "Hostage", "cut rope / more / cuff"),
		C("C17", "awake", "handsup", "foot", "F", "tap", "vanilla", "hogtie"),
		C("C18", "awake", "handsup", "foot", "Q", "tap", "Hostage", "next page"),
		C("C20", "awake", "grabbed", "foot", "E", "tap", "Hostage", "let go"),
		C("C21", "awake", "grabbed", "foot", "F", "tap", "vanilla", "grapple strike"),
		C("C24", "writhing,ground", "calm,hostile", "foot", "E", "tap", "Hostage", "rob the body"),
		C("C25", "writhing,ground", "calm,hostile", "foot", "G", "any", "hub tap-cycle", "interrogate, then Outfit list"),
		C("C25b", "writhing,ground", "calm,hostile", "foot", "Pickup", "tap", "vanilla", "pick up"),
		C("C25c", "writhing,ground", "calm,hostile", "foot", "F", "tap", "vanilla", "hogtie"),
		C("C26", "writhing,ground", "calm,hostile", "foot", "R", "any", "Outfit", "person act"),
		C("C27", "writhing", "calm,hostile", "foot", "O", "tap", "Hostage", "hurt-alt"),
		C("C29", "unconscious,lfd", "calm,hostile,hogtied", "foot", "R", "tap", "vanilla", "pick up"),
		C("C29p", "unconscious,lfd", "calm,hostile,hogtied", "foot", "Pickup", "tap", "vanilla", "pick up"),
		C("C30", "unconscious,lfd", "calm,hostile,hogtied", "foot", "F", "tap", "vanilla", "hogtie"),
		C("C31", "unconscious,lfd", "calm,hostile,hogtied", "foot", "E", "tap", "vanilla", "loot"),
		C("C32", "unconscious,lfd", "calm,hostile,hogtied", "foot", "G", "any", "Hostage", "Hostage G list"),
		C("C36", "dead", "any", "foot", "E", "tap", "vanilla", "loot"),
		C("C37", "dead", "any", "foot", "R", "tap", "vanilla", "pick up body"),
		C("C38", "dead", "any", "foot", "G", "any", "-", "nothing"),
		C("C40", "awake,ground,writhing", "hogtied", "foot", "R", "tap", "vanilla", "pick up"),
		C("C41", "awake,ground,writhing", "hogtied", "foot", "G", "any", "Hostage", "Hostage G list"),
		C("C42", "awake,ground,writhing,unconscious,lfd", "cuffed", "foot", "G", "any", "Hostage / Outfit", "Hostage G list, then camp list"),
		C("C44", "any", "carried", "foot", "R", "tap", "vanilla", "put down"),
		C("C46", "awake,ground,writhing,unconscious,lfd", "caged", "foot", "G", "any", "Outfit", "camp captive list"),
		C("C48", "awake,ground,writhing,unconscious,lfd", "follower", "foot", "G", "any", "Outfit", "member orders"),
		C("C50", "awake,ground,writhing,unconscious,lfd", "shop", "foot", "G", "any", "vanilla", "shop browse"),
		C("P01", "none", "none", "foot", "E", "tap", "vanilla", "grapple (no target)"),
		C("P04", "none", "none", "foot", "T", "tap", "Wounds", "your own wound list"),
		C("P05", "none", "none", "foot", "Y", "tap", "Needs", "needs action"),
		C("P06", "none", "none", "foot", "K", "tap", "Hostage", "surrender (single tap)"),
		C("P07", "none", "none", "any", "F2", "tap", "Outfit", "gang panel"),
		C("P08", "none", "none", "foot", "H", "hold", "vanilla", "whistle (no ped in range)"),
		C("P08b", "none", "none", "foot", "H", "tap", "vanilla", "whistle (quick tap)")
	};

	private static KCell C(string id, string bodies, string controls, string players, string key, string press, string owner, string action)
	{
		KCell kCell = new KCell();
		kCell.Id = id;
		kCell.Bodies = bodies.Split(',');
		kCell.Controls = controls.Split(',');
		kCell.Players = players.Split(',');
		kCell.Key = key;
		kCell.Press = press;
		kCell.Owner = owner;
		kCell.Action = action;
		return kCell;
	}

	public static KCell Find(string body, string control, string player, string key, string press)
	{
		foreach (KCell cell in Cells)
		{
			if (cell.Match(body, control, player, key, press))
			{
				return cell;
			}
		}
		return null;
	}

	public static bool May(string mod, string body, string control, string player, string key, string press, out string why)
	{
		KCell kCell = Find(body, control, player, key, press);
		if (kCell == null)
		{
			why = "no cell - nobody owns " + key + " " + press + " here";
			return false;
		}
		if (kCell.Owner == "-")
		{
			why = kCell.Id + ": nobody (" + kCell.Action + ")";
			return false;
		}
		bool result = kCell.Owner.Split(new string[1] { " / " }, StringSplitOptions.None).Any((string o) => o == mod) || (kCell.Owner == "hub tap-cycle" && (mod == "Hostage" || mod == "Outfit"));
		why = kCell.Id + ": " + kCell.Owner + " - " + kCell.Action;
		return result;
	}
}
