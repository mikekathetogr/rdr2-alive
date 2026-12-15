using System;
using System.Collections.Generic;

namespace Favors.Core;

internal static class Catalog
{
	private static readonly FavorDef[] _all = All3Plus();

	public static IReadOnlyList<FavorDef> All => _all;

	private static FavorDef[] All3Plus()
	{
		List<FavorDef> list = new List<FavorDef>();
		list.Add(Debt());
		list.Add(Witness());
		list.Add(Deserter());
		list.AddRange(NewFavors());
		return list.ToArray();
	}

	public static FavorDef Find(string id)
	{
		if (id == null)
		{
			return null;
		}
		FavorDef[] all = _all;
		foreach (FavorDef favorDef in all)
		{
			if (string.Equals(favorDef.Id, id, StringComparison.OrdinalIgnoreCase))
			{
				return favorDef;
			}
		}
		return null;
	}

	public static bool Matches(FavorDef def, WorldSnap snap)
	{
		if (def == null || snap == null)
		{
			return false;
		}
		switch (def.Trigger)
		{
		case TriggerKind.Contested:
			return snap.Contested;
		case TriggerKind.FactionControls:
			if (!string.IsNullOrEmpty(snap.Control))
			{
				return !WorldSnap.IsYou(snap.Control);
			}
			return false;
		case TriggerKind.RivalPresence:
			if (snap.Get(snap.TopRival()) < 20)
			{
				return !string.IsNullOrEmpty(snap.Control);
			}
			return true;
		case TriggerKind.PlayerPresence:
			if (snap.Get("vdl") <= 0 && snap.Get("you") <= 0)
			{
				return WorldSnap.IsYou(snap.Control);
			}
			return true;
		default:
			return true;
		}
	}

	public static FavorInstance Build(FavorDef def, WorldSnap snap, int roll)
	{
		string text = ((!string.IsNullOrEmpty(snap.Control) && !WorldSnap.IsYou(snap.Control)) ? snap.Control : snap.TopRival());
		if (string.IsNullOrEmpty(text))
		{
			text = "laramie";
		}
		string rival = Name(text);
		FavorInstance favorInstance = new FavorInstance
		{
			Id = "fv-" + snap.Day.ToString("000") + "-" + def.Id,
			DefId = def.Id,
			Title = def.Title,
			Town = snap.Town,
			Faction = text,
			State = FavorState.Offered,
			OfferedOnDay = snap.Day,
			Setup = Fill(def.Setup, snap.Town, rival)
		};
		foreach (Branch branch2 in def.Branches)
		{
			Branch branch = new Branch
			{
				Id = branch2.Id,
				Label = Fill(branch2.Label, snap.Town, rival),
				ResolveText = Fill(branch2.ResolveText, snap.Town, rival),
				Reward = branch2.Reward,
				RewardDetail = Fill(branch2.RewardDetail, snap.Town, rival),
				IsFail = branch2.IsFail,
				RevealsTwist = branch2.RevealsTwist,
				Order = branch2.Order,
				Risk = branch2.Risk
			};
			foreach (InfluenceDelta effect in branch2.Effects)
			{
				string faction = ((effect.Faction == "$rival") ? text : ((effect.Faction == "$you") ? "vdl" : effect.Faction));
				string town = ((string.IsNullOrEmpty(effect.Town) || effect.Town == "$town") ? snap.Town : effect.Town);
				branch.Effects.Add(new InfluenceDelta(town, faction, effect.Delta, Fill(effect.Reason, snap.Town, rival)));
			}
			favorInstance.Branches.Add(branch);
		}
		if (!string.IsNullOrEmpty(def.TwistText) && roll % 2 == 0)
		{
			favorInstance.Twist = Fill(def.TwistText, snap.Town, rival);
		}
		return favorInstance;
	}

	public static string Name(string faction)
	{
		if (string.IsNullOrEmpty(faction))
		{
			return "nobody";
		}
		switch (faction.Trim().ToLowerInvariant())
		{
		case "vdl":
		case "you":
		case "player":
			return "You";
		case "laramie":
			return "the Laramie";
		case "odriscoll":
			return "the O'Driscolls";
		case "army":
			return "the Army";
		case "lemoyneraiders":
			return "the Lemoyne Raiders";
		default:
			return faction;
		}
	}

	public static string ChoiceLine(int index, Branch b)
	{
		return "  " + (index + 1) + ") " + ((b == null || b.Label == null) ? "" : b.Label);
	}

	private static string Fill(string s, string town, string rival)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		return s.Replace("$town", town ?? "town").Replace("$rival", rival ?? "the gang");
	}

	private static FavorDef Debt()
	{
		return new FavorDef
		{
			Id = "debt",
			Title = "The Debt",
			Trigger = TriggerKind.Contested,
			Setup = "A storekeeper in $town says a sick child's father owes $rival money. The paper looks official. You can collect, pay it yourself, or look closer.",
			TwistText = "The note was forged by a lieutenant from $rival. The family never owed a dollar.",
			Branches = 
			{
				new Branch
				{
					Id = "collect",
					Label = "Collect the debt (fear)",
					ResolveText = "You take the money for $rival. $town is quieter, and more afraid.",
					Reward = RewardKind.None,
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", 8, "collected a disputed debt")
					}
				},
				new Branch
				{
					Id = "pay",
					Label = "Pay it yourself (respect)",
					ResolveText = "You pay the debt out of your own pocket. $town notices.",
					Reward = RewardKind.CrewOffer,
					RewardDetail = "A $town hand offers to ride with you later.",
					Effects = 
					{
						new InfluenceDelta("$town", "$you", 6, "paid a family's debt")
					}
				},
				new Branch
				{
					Id = "look",
					Label = "Look closer (the paper)",
					ResolveText = "You sit with the paper and the names don't add up.",
					Reward = RewardKind.Intel,
					RewardDetail = "A lieutenant from $rival has been forging debt notes in $town.",
					RevealsTwist = true,
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", -4, "exposed a forged debt")
					}
				}
			}
		};
	}

	private static FavorDef Witness()
	{
		return new FavorDef
		{
			Id = "witness",
			Title = "The Witness",
			Trigger = TriggerKind.FactionControls,
			Setup = "A frightened man in $town saw a lieutenant from $rival shoot a lawman. He will talk to the sheriff, or he will talk to $rival if you sell him.",
			TwistText = "The sheriff already made a quiet deal with $rival. Walking the witness in may be walking him into a grave.",
			Branches = 
			{
				new Branch
				{
					Id = "sheriff",
					Label = "Walk him to the sheriff",
					ResolveText = "You get the witness to the sheriff alive. That costs $rival their hold, and the law looks the other way for you — for a while.",
					Reward = RewardKind.LawLooksAway,
					RewardDetail = "The $town sheriff looks away for a few days.",
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", -8, "a witness reached the sheriff")
					}
				},
				new Branch
				{
					Id = "sell",
					Label = "Sell him to the gang",
					ResolveText = "You hand the witness to $rival. They pay in room to move. $town will not forget it.",
					Reward = RewardKind.Intel,
					RewardDetail = "In thanks, $rival let slip where their next collection runs.",
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", 10, "sold a witness")
					}
				},
				new Branch
				{
					Id = "kill",
					Label = "Silence him yourself",
					ResolveText = "The witness does not talk to anyone. The town goes colder.",
					Reward = RewardKind.None,
					IsFail = true,
					Effects = 
					{
						new InfluenceDelta("$town", "$you", -6, "silenced a witness")
					}
				}
			}
		};
	}

	private static FavorDef Deserter()
	{
		return new FavorDef
		{
			Id = "deserter",
			Title = "The Deserter",
			Trigger = TriggerKind.RivalPresence,
			Setup = "In $town, a man from $rival wants out. He will give you a name if you get him away alive. His old friends would rather you didn't.",
			TwistText = "The name he gives is real, but so is the ambush waiting on the south road if you ride out with him in daylight.",
			Branches = 
			{
				new Branch
				{
					Id = "extract",
					Label = "Get him out alive",
					ResolveText = "You get the deserter clear of $town. He talks.",
					Reward = RewardKind.Intel,
					RewardDetail = "The boss of $rival in this county is not the man people toast in the saloon.",
					RevealsTwist = true,
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", -5, "extracted a deserter"),
						new InfluenceDelta("$town", "$you", 4, "sheltered a deserter")
					}
				},
				new Branch
				{
					Id = "turnin",
					Label = "Turn him back in",
					ResolveText = "You send him back to $rival. They owe you a little, and hate him more.",
					Reward = RewardKind.None,
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", 5, "returned a deserter")
					}
				},
				new Branch
				{
					Id = "kill",
					Label = "Kill him",
					ResolveText = "The deserter does not leave $town. Neither side thanks you for it.",
					Reward = RewardKind.None,
					IsFail = true,
					Effects = 
					{
						new InfluenceDelta("$town", "$rival", -2, "killed a deserter"),
						new InfluenceDelta("$town", "$you", -3, "killed a man who asked for help")
					}
				}
			}
		};
	}

	public static string IniKey(string id)
	{
		return id switch
		{
			"horsethief" => "HorseThief", 
			"cardgame" => "RiggedTable", 
			"payroll" => "PayrollBox", 
			"deed" => "WidowsDeed", 
			"still" => "MoonshineStill", 
			"doctor" => "KidnappedDoctor", 
			"ledger" => "DeputysLedger", 
			"hunted" => "HuntedMan", 
			"mailcoach" => "MailCoach", 
			"letters" => "CourtshipLetters", 
			"rustlers" => "RustledHerd", 
			"preacher" => "PreachersGuest", 
			"jailbreak" => "Jailbreak", 
			"well" => "PoisonedWell", 
			"feud" => "TheFeud", 
			_ => id, 
		};
	}

	public static List<FavorDef> Active(FavorsConfig cfg)
	{
		List<FavorDef> list = new List<FavorDef>();
		FavorDef[] all = _all;
		foreach (FavorDef favorDef in all)
		{
			if (!favorDef.IsNew || cfg == null || (cfg.NewFavorsEnabled && cfg.NewFavorOn(favorDef.Id)))
			{
				list.Add(favorDef);
			}
		}
		return list;
	}

	private static Branch B(string id, string label, string order, string risk, string resolve, RewardKind reward, string detail, bool twist, bool fail, params InfluenceDelta[] fx)
	{
		Branch branch = new Branch
		{
			Id = id,
			Label = label,
			Order = order,
			Risk = risk,
			ResolveText = resolve,
			Reward = reward,
			RewardDetail = detail,
			RevealsTwist = twist,
			IsFail = fail
		};
		foreach (InfluenceDelta item in fx)
		{
			branch.Effects.Add(item);
		}
		return branch;
	}

	private static InfluenceDelta Rv(int d, string why)
	{
		return new InfluenceDelta("$town", "$rival", d, why);
	}

	private static InfluenceDelta Yu(int d, string why)
	{
		return new InfluenceDelta("$town", "$you", d, why);
	}

	private static FavorDef N(string id, string title, TriggerKind trig, string giver, int pay, bool lt, string setup, string twist, string opener, string markWho, string objective, string win, string alive, params Branch[] branches)
	{
		FavorDef favorDef = new FavorDef
		{
			Id = id,
			Title = title,
			Trigger = trig,
			GiverRole = giver,
			PayDollars = pay,
			MarkLieutenant = lt,
			Setup = setup,
			TwistText = twist,
			Opener = opener,
			MarkWho = markWho,
			Objective = objective,
			WinBranchId = win,
			AliveBranchId = alive,
			IsNew = true
		};
		foreach (Branch item in branches)
		{
			favorDef.Branches.Add(item);
		}
		return favorDef;
	}

	private static FavorDef[] NewFavors()
	{
		return new FavorDef[15]
		{
			N("horsethief", "The Stolen Stud", TriggerKind.RivalPresence, "rancher", 35, false, "A rancher outside $town woke to a cut rope and an empty stall. His Missouri Fox Trotter is riding with a man who runs with $rival. He wants the horse back and the thief to remember it.", "The stud was never his. He won it off the thief's brother with a marked deck, and the brother hanged for squealing.", "Eight hundred dollars of horse, gone in the night. Find the son of a bitch riding him.", "the $role from $rival who took the stud", "Kill him and the horse comes home. Take him alive and he'll tell you whose horse it really was.", "return", "hear", B("return", "Bring the horse back (respect)", "bring the horse back to the rancher", "violence", "The stud is back in his stall. The rancher shakes your hand in front of half of $town.", RewardKind.CrewOffer, "One of the rancher's hands asks to ride with you.", false, false, Rv(-5, "lost a stolen horse"), Yu(4, "brought a stolen horse home")), B("hear", "Hear the thief out (the truth)", "make the thief talk", "talk", "The thief talks fast. The horse has a longer story than the rancher told.", RewardKind.Intel, "The rancher cheats at cards, and owes $rival more than a horse.", true, false, Rv(-3, "a horse thief talked")), B("sell", "Sell the horse yourself", "sell the horse at the stable", "coin", "You sell the stud two towns over. The rancher curses your name on the porch.", RewardKind.None, "", false, true, Yu(-5, "sold a stolen horse"))),
			N("cardgame", "The Rigged Table", TriggerKind.FactionControls, "gambler", 35, false, "A gambler in $town lost his stake to a dealer who palms aces. Every crooked pot goes to buy rifles for $rival.", "The dealer is not cheating for $rival. He is skimming them, and the money goes to a doctor in Saint Denis for his girl.", "He deals off the bottom and smiles while he does it. Make him stop smiling.", "the $role from $rival who deals the crooked table", "Kill him and the table goes honest. Take him alive and see where the skim goes.", "expose", "follow", B("expose", "Call the cheat out in front of the room", "call the cheat out in front of the room", "violence", "The aces fall out of his cuff in front of everyone. Nobody plays at the table run by $rival this week.", RewardKind.Intel, "Where the table money for $rival is counted each night.", false, false, Rv(-6, "a rigged table exposed"), Yu(3, "exposed a crooked dealer")), B("follow", "Follow the money (the truth)", "follow the skim money", "talk", "You follow the skim to a sickroom, not a strongbox.", RewardKind.Intel, "The dealer is stealing from $rival. They don't know yet.", true, false, Rv(-3, "skimmed by their own dealer")), B("cut", "Take a cut to keep quiet", "take a cut and keep quiet", "coin", "You take your cut and the gambler's stake stays gone. He tells the saloon what you are.", RewardKind.None, "", false, true, Rv(4, "kept a rigged table running"), Yu(-4, "took a cut of a crooked table"))),
			N("payroll", "The Payroll Box", TriggerKind.Contested, "mill clerk", 45, true, "The mill payroll never reached $town. Men riding for $rival took the strongbox on the river road, and forty families eat nothing come Friday.", "The foreman sold the route to $rival for a tenth of the box. He's been drinking it ever since.", "Forty families. Friday. I don't care how you get it back.", "the $role from $rival sitting on the payroll box", "Kill him and the box is yours to carry home. Take him alive and he names who sold the route.", "returnbox", "foreman", B("returnbox", "Carry the box back to the mill (respect)", "carry the box back to the mill", "violence", "The men line up for their pay. Every one of them knows who brought it.", RewardKind.CrewOffer, "Two mill hands say they owe you, and mean it.", false, false, Rv(-6, "lost a stolen payroll"), Yu(6, "returned the mill payroll")), B("foreman", "Find who sold the route", "find who sold the route", "talk", "The road guard was told which day. Only one man knew.", RewardKind.Intel, "The mill foreman sold the payroll route to $rival.", true, false, Rv(-4, "their inside man exposed")), B("keepbox", "Keep the box", "keep the box", "coin", "You keep the payroll. The mill closes for a week and $town goes hungry.", RewardKind.None, "", false, true, Yu(-7, "kept a stolen payroll"))),
			N("deed", "The Widow's Deed", TriggerKind.FactionControls, "widow", 40, true, "A widow outside $town signed her land over with a pistol at her head. The deed now rides in the coat of a lieutenant from $rival.", "The land holds the only creek for six miles. Somebody from $rival needs it to water the cattle they rustle.", "Forty years my husband broke that ground. They had me sign it at my own table.", "the $role from $rival carrying the forced deed", "Kill him and burn the paper. Take him alive and ask why they wanted her creek.", "burn", "creek", B("burn", "Burn the forced deed (mercy)", "burn the forced deed", "violence", "The deed goes up in the widow's stove. She keeps her land, and her barn door stays open to you.", RewardKind.Safehouse, "The widow's barn is yours whenever you need to lie low.", false, false, Rv(-6, "lost a stolen claim"), Yu(5, "gave a widow her land back")), B("creek", "Ask why they want her creek", "find out why they want the land", "talk", "It was never the land. It was the water.", RewardKind.Intel, "There is a rustled herd watering at the widow's creek by night.", true, false, Rv(-3, "their water exposed")), B("keepdeed", "Keep the deed yourself", "keep the deed", "coin", "You keep the paper. Now you're the man with the pistol at her table.", RewardKind.None, "", false, true, Yu(-7, "took a widow's land"))),
			N("still", "The Still in the Hollow", TriggerKind.RivalPresence, "moonshiner", 30, false, "A moonshiner near $town says men from $rival mean to burn his still unless he pays them half. He'd rather pay you.", "His mash is cut with wood alcohol. Two men in $town went blind on it last month.", "Twenty years I been cooking. Nobody burns me out.", "the $role from $rival sent to burn the still", "Kill the man with the torch and the still stays. Take him alive and he tells you why they really want it gone.", "guard", "taste", B("guard", "Guard the still", "stand guard over the still", "violence", "The torch never touches the copper. The moonshiner pours you a jar and points to his hollow.", RewardKind.Safehouse, "The moonshiner's hollow is yours if you need to disappear.", false, false, Rv(-5, "a protection racket broken")), B("taste", "Taste the mash first", "taste the mash", "talk", "The jar smells wrong. Paint thinner wrong.", RewardKind.Intel, "The moonshiner blinded two men in $town. That's why they wanted the still gone.", true, false, Rv(-2, "a burning gone wrong"), Yu(2, "found the blinding mash")), B("sellout", "Sell him out", "sell the moonshiner out", "coin", "You tell them where the still is. By morning the hollow is smoke.", RewardKind.None, "", false, true, Rv(6, "a still burned with help"), Yu(-4, "sold out a moonshiner"))),
			N("doctor", "The Kidnapped Doctor", TriggerKind.FactionControls, "doctor's wife", 45, false, "Men from $rival dragged the $town doctor off to stitch their wounded. His wife says they shoot him the day the bleeding stops.", "The doctor went willing. They pay him triple what $town ever did.", "He's all this town has. Please bring him home before they're done with him.", "the $role from $rival holding the doctor", "Kill his keeper and the doctor walks home. Take the keeper alive and hear the doctor's side.", "rescue", "ask", B("rescue", "Bring the doctor home (mercy)", "bring the doctor home", "violence", "The doctor is home by supper. He patches your men and doesn't ask how they got shot.", RewardKind.CrewOffer, "A young man from $town who owes the doctor his life asks to ride with you.", false, false, Rv(-6, "lost their doctor"), Yu(5, "brought the doctor home")), B("ask", "Ask the doctor what he wants", "ask the doctor what he wants", "talk", "He doesn't want rescuing. He wants paying.", RewardKind.Intel, "Where the wounded of $rival are laid up, and how many.", true, false, Rv(-3, "their hospital found")), B("leave", "Leave him to them", "leave the doctor where he is", "talk", "You ride on. The next child with a fever in $town waits three days for a doctor from Strawberry.", RewardKind.None, "", false, true, Yu(-4, "left the doctor to the gang"))),
			N("ledger", "The Deputy's Ledger", TriggerKind.FactionControls, "sheriff's clerk", 40, true, "The sheriff's clerk in $town says a deputy keeps a ledger of every bribe from $rival. The ledger rides with the man who pays him.", "The ledger names the circuit judge too. Whoever holds it owns the law in $town.", "I copy every line he writes. Except the ones in that little book.", "the $role from $rival who carries the bribe ledger", "Kill the bagman and the ledger is yours. Take him alive and he'll read you the pages they'd burn.", "sheriff", "read", B("sheriff", "Hand it to the sheriff (law)", "hand the ledger to the sheriff", "talk", "The deputy hands in his star. The sheriff owes you a blind eye.", RewardKind.LawLooksAway, "The $town sheriff looks the other way for a few days.", false, false, Rv(-8, "their bought deputy exposed")), B("read", "Read it first", "read the ledger", "talk", "Page nine. The judge's name, in the deputy's tidy hand.", RewardKind.Intel, "The circuit judge takes money from $rival.", true, false, Rv(-3, "their ledger read")), B("sellback", "Sell it back to them", "sell the ledger back", "coin", "They pay you and burn the book. The deputy keeps his star, and the clerk keeps his head down.", RewardKind.None, "", false, true, Rv(8, "bought back their ledger"), Yu(-3, "sold out a clerk"))),
			N("hunted", "The Hunted Man", TriggerKind.PlayerPresence, "drifter", 35, false, "A drifter in $town begs you for cover. A bounty hunter paid by $rival is a day behind him and closing.", "The paper on him is real. He shot a homesteader's family on the Heartland road.", "I ain't asking you to like me. Just stand between me and him one time.", "the bounty hunter riding for $rival", "Kill the hunter and the drifter lives. Take the hunter alive and read the paper he carries.", "stand", "paper", B("stand", "Stand between them (mercy)", "stand between the drifter and the hunter", "violence", "The hunter does not ride out of $town. The drifter shakes and swears he'll ride for you.", RewardKind.CrewOffer, "The drifter offers to ride with you. He's quick with a gun.", false, false, Rv(-4, "lost their hired hunter"), Yu(3, "sheltered a hunted man")), B("paper", "Read the bounty paper", "read the bounty paper", "talk", "The paper says murder. The drawing is a good likeness.", RewardKind.Intel, "The drifter killed a family. The hunter was telling the truth.", true, false, Rv(-2, "a bounty paper read")), B("both", "Shoot them both", "shoot them both", "violence", "Two bodies on the boardwalk and no reason $town will ever understand.", RewardKind.None, "", false, true, Yu(-6, "shot a man asking for help"))),
			N("mailcoach", "The Mail Coach Letter", TriggerKind.RivalPresence, "postmaster", 35, false, "The postmaster in $town says a rider for $rival means to lift a letter off the noon coach. A marshal's report on where they bury their money.", "The report is false. The marshal wrote it to flush $rival out into the open.", "Twenty-two years the mail has come through. It comes through on my watch.", "the rider from $rival waiting for the coach", "Kill the rider and the letter goes through. Take him alive and open it yourself.", "deliver", "open", B("deliver", "Get the letter through (law)", "get the letter through", "violence", "The coach rolls in on time with the letter sealed. The marshal hears who kept it that way.", RewardKind.LawLooksAway, "The marshal's men look away from you for a few days.", false, false, Rv(-6, "the mail got through")), B("open", "Open it first", "open the letter", "talk", "Steam, a knife, and the marshal's handwriting. None of it is true.", RewardKind.Intel, "The marshal wants $rival chasing buried money that isn't there.", true, false, Rv(-3, "a trap exposed")), B("sellletter", "Sell it to them yourself", "sell the letter to the gang", "coin", "You lift the letter and sell it. The postmaster loses his job.", RewardKind.None, "", false, true, Rv(7, "bought a marshal's letter"), Yu(-3, "robbed the mail"))),
			N("letters", "The Courtship Letters", TriggerKind.FactionControls, "hotel maid", 40, true, "A hotel maid in $town found love letters from a lieutenant of $rival to a married woman. He wants them back, and he has sent men to take them.", "The married woman is the sheriff's wife. The letters burn two houses, not one.", "I only wanted a little money for them. Now there's a man outside my room at night.", "the $role from $rival who wrote the letters", "Kill him and the letters are yours. Take him alive and squeeze him.", "read", "squeeze", B("squeeze", "Squeeze the lieutenant", "squeeze the lieutenant", "talk", "He reads your terms with a grey face. From now on he tells you things.", RewardKind.Intel, "A lieutenant of $rival now feeds you their movements.", false, false, Rv(-5, "a lieutenant turned")), B("read", "Read every letter", "read the letters", "talk", "Every one is signed. Every one is to the sheriff's wife.", RewardKind.Intel, "The sheriff's wife and a lieutenant of $rival. The sheriff does not know.", true, false, Rv(-3, "a scandal found")), B("toboss", "Hand them to his boss", "hand the letters to his boss", "coin", "His boss reads them by lamplight. The lieutenant is found in the river by Sunday.", RewardKind.None, "", false, true, Rv(5, "a traitor purged"), Yu(-3, "got a man killed for letters"))),
			N("rustlers", "The Rustled Herd", TriggerKind.Contested, "cattleman", 40, false, "A cattleman out of $town lost forty head to rustlers riding with $rival. The brands are being burned over tonight.", "The rustlers are his own drovers, paid by $rival to bleed him dry.", "Forty head. They'll have new brands by sunup. Get there first.", "the $role from $rival burning the brands", "Kill the man with the iron and drive the herd home. Take him alive and look at those brands.", "drive", "brands", B("drive", "Drive the herd home", "drive the herd home", "violence", "Forty head come down the trail at dawn. The cattleman counts every one.", RewardKind.CrewOffer, "Two of the cattleman's drovers want to ride for you.", false, false, Rv(-6, "lost a rustled herd"), Yu(4, "drove a herd home")), B("brands", "Look at the brands", "look at the brands", "talk", "The old brands were burned careful. A drover's careful.", RewardKind.Intel, "The cattleman's own drovers rustle for $rival.", true, false, Rv(-3, "their rustling ring exposed")), B("stockyard", "Sell the herd at the stockyard", "sell the herd at the stockyard", "coin", "You sell the herd under a new brand. The cattleman lets his hands go.", RewardKind.None, "", false, true, Yu(-5, "sold a rustled herd"))),
			N("preacher", "The Preacher's Guest", TriggerKind.RivalPresence, "preacher", 35, false, "The $town preacher is hiding a wounded man in the church cellar. His old friends in $rival are asking door to door.", "He isn't hiding from them for running. He robbed them, and the money is under the altar.", "Sanctuary is sanctuary, son. Even for his kind. Especially for his kind.", "the $role from $rival leading the search", "Kill the man leading the search and the church stays safe. Take him alive and ask what they're really after.", "shelter", "altar", B("shelter", "Keep the church safe (mercy)", "keep the church safe", "violence", "The search moves on. The preacher hands you the key to the cellar.", RewardKind.Safehouse, "The church cellar is yours if you need to hide.", false, false, Rv(-5, "a church search turned back"), Yu(4, "kept a church safe")), B("altar", "Lift the altar cloth", "look under the altar", "talk", "A saddlebag of banknotes, still wrapped.", RewardKind.Intel, "The man in the cellar robbed $rival. They want the money more than the man.", true, false, Rv(-3, "their stolen money found")), B("giveup", "Give the man up", "give the man up", "talk", "They drag him out of the cellar past the pews. The preacher locks the church after.", RewardKind.None, "", false, true, Rv(5, "got their man back"), Yu(-5, "dragged a man out of a church"))),
			N("jailbreak", "The Jailbreak", TriggerKind.FactionControls, "older brother", 45, true, "A man's kid brother sits in the $town cell on a lie sworn by $rival. They hang him Saturday.", "The kid did pull the trigger. Somebody from $rival just made sure he would hang alone.", "He's nineteen. Saturday they hang him for what another man did.", "the $role from $rival who swore the lie", "Kill the liar and the cell door opens easier. Take him alive and make him tell the truth.", "break", "truth", B("break", "Break the kid out", "break the kid out", "violence", "The cell is empty by morning. Two brothers ride out owing you everything.", RewardKind.CrewOffer, "The brothers ride for you now.", false, false, Rv(-4, "lost a hanging"), Yu(4, "broke a boy out of a cell")), B("truth", "Make the liar talk", "make the liar talk", "talk", "The liar talks. So does the truth: the kid did shoot him.", RewardKind.Intel, "The kid fired the shot. Others from $rival rode with him and walked.", true, false, Rv(-3, "a false oath broken")), B("hang", "Let him hang", "let the kid hang", "talk", "Saturday comes. The brother does not look at you again.", RewardKind.None, "", false, true, Yu(-3, "let a boy hang"))),
			N("well", "The Poisoned Well", TriggerKind.Contested, "homesteader", 35, false, "Stock is dying on a homestead outside $town. Somebody is dropping lye down the well, and a rider for $rival was seen at the pump.", "The rider was only paid to do it. A railroad surveyor is buying every dead homestead around $town for a dollar an acre.", "Three cows and the dog. Next it's my children drinking that water.", "the rider from $rival poisoning the well", "Kill the rider and the well stays clean. Take him alive and find who pays him.", "catch", "who", B("catch", "Stop the poisoner", "stop the poisoner", "violence", "No more lye in the well. The homesteader's wife gives you bread and a place in the loft.", RewardKind.Safehouse, "The homestead loft is yours if you need it.", false, false, Rv(-5, "a poisoning stopped"), Yu(4, "saved a homestead")), B("who", "Find who pays him", "find who pays the poisoner", "talk", "The money did not come from a gang. It came in a railroad envelope.", RewardKind.Intel, "A railroad surveyor buys every poisoned homestead around $town.", true, false, Rv(-2, "a hired poisoner named")), B("look", "Take their money to look away", "take the money and look away", "coin", "You pocket the money. The homestead is for sale by the end of the month.", RewardKind.None, "", false, true, Rv(6, "paid off a gunman"), Yu(-4, "let a well be poisoned"))),
			N("feud", "The Feud", TriggerKind.Contested, "patriarch", 45, true, "Two families outside $town have buried four sons between them. One side hired guns from $rival. The other side came to you.", "Somebody from $rival sold rifles to both families. They want the feud to run forever.", "Four boys in the ground. I want it finished, one way or the other.", "the $role from $rival leading the hired guns", "Kill the hired gun and the feud loses its teeth. Take him alive and find out who armed both sides.", "end", "truce", B("end", "End it with the hired guns (fear)", "break the hired guns", "violence", "The hired guns leave. The families bury their dead and stay home.", RewardKind.None, "", false, false, Rv(-6, "their hired guns run off")), B("truce", "Broker a truce", "broker a truce", "talk", "Both old men read the same bill of sale. Same rifles. Same seller.", RewardKind.Intel, "Somebody from $rival armed both families. The feud is a business.", true, false, Rv(-4, "a feud's seller exposed"), Yu(4, "ended a blood feud")), B("bothsides", "Hire out to both sides", "take money from both families", "coin", "You take money from both houses. A fifth son goes in the ground.", RewardKind.None, "", false, true, Yu(-6, "took blood money from both sides")))
		};
	}
}
