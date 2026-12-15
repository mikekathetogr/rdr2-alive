using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TestBench;

public static class PatchCheckCore
{
	public sealed class Spec
	{
		public string RowId;

		public string Patch;

		public string Label;

		public string TypeName;

		public string SwitchField;

		public string Section;

		public string LogFile;

		public string Do;

		public string Must;

		public int RecentSec;

		public string Step;

		public int WaitSec;

		public bool SwitchOptional;

		public string Tail;

		public string MinVersion;

		public string Asm;

		public string[] Markers;

		public string[] Fails;

		public string Extract;
	}

	public sealed class Reading
	{
		public bool ModPresent;

		public bool TypePresent;

		public string Version = "";

		public bool SwitchOn;

		public int[] MarkerLines = new int[0];

		public string LastLine = "";

		public List<string> Extracts = new List<string>();

		public string Error;

		public int FailSeen;

		public string FailLast = "";
	}

	public const string Step = "patchcheck";

	public static bool Enabled = true;

	public static readonly Spec[] Specs = new Spec[131]
	{
		new Spec
		{
			RowId = "owners",
			Patch = "TestBench 0.1.96",
			Label = "ONE OWNER PER JOB: names, captives, law",
			TypeName = "TestBench.OwnersTestRun",
			SwitchField = "None",
			SwitchOptional = true,
			Section = "(none - read-only check)",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[OWNERS]",
			RecentSec = 60,
			Step = "owners",
			WaitSec = 2,
			Markers = new string[1] { "[OWNERS] ALL PASS" },
			Fails = new string[1] { "[OWNERS] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Checks that Nemesis keeps a man's FIRST name and refuses a second one, that Hostage tracks a test captive and won't rename him, that Downed's law bus answers (clears pursuit only, bounty kept), and that Outfit's crew/hostile buses are up. PASS = '[OWNERS] ALL PASS' in TestBench.log."
		},
		new Spec
		{
			RowId = "ownnames",
			Patch = "Outfit 0.7.537",
			Label = "Names only from Nemesis (no drift)",
			TypeName = "OutfitMod.OutfitScript",
			SwitchField = "OwnerFallbackNames07537",
			SwitchOptional = true,
			Section = "Outfit.ini OwnerNames",
			LogFile = "Outfit.log",
			MinVersion = "0.7.537.0",
			Must = "[OWNERCHECK] buses OutfitMod.v1.CrewAlive",
			RecentSec = 7200,
			Markers = new string[1] { "[OWNERCHECK]" },
			Fails = new string[2] { "[ONENAME] WARN", "[NAMEMISMATCH]" },
			Do = "Read-only: press Enter after playing a while (capture, escort, cage a man). FAIL = Outfit had to make up a name ([ONENAME] WARN) or saw one man with two names ([NAMEMISMATCH]). PASS = no such line since the game started."
		},
		new Spec
		{
			RowId = "owncaptives",
			Patch = "Hostage 0.6.159",
			Label = "No captive silently dropped",
			TypeName = "HostageMod.CaptiveLedger0159",
			SwitchField = "On",
			Section = "Hostage.ini [Captives] Ledger",
			LogFile = "Hostage.log",
			MinVersion = "0.6.159.0",
			Must = "[OWNERCHECK] captive ledger up",
			RecentSec = 7200,
			Markers = new string[1] { "[CAPTIVE]" },
			Fails = new string[2] { "[CAPTIVELOST]", "[NAMEMISMATCH] captive" },
			Do = "Read-only: press Enter after playing a while. FAIL = a captive vanished without being released, freed or killed ([CAPTIVELOST]) or a captive was renamed. Every captive change shows as a [CAPTIVE] line."
		},
		new Spec
		{
			RowId = "ownlaw",
			Patch = "Downed 0.1.35",
			Label = "Law cleared only by Downed, verified",
			TypeName = "DownedMod.DownedScript",
			SwitchField = "LawBusCalls0135",
			SwitchOptional = true,
			Section = "Downed.ini [Law] ClearLawBus",
			LogFile = "Downed.log",
			MinVersion = "0.1.35.0",
			Must = "[OWNERCHECK] law bus DownedMod.v1.ClearLaw published",
			RecentSec = 7200,
			Markers = new string[2] { "[LAWCLEAR]", "verified clear" },
			Fails = new string[1] { "after re-clear: wanted 1" },
			Do = "Read-only: press Enter after a jail, arrest or wake. PASS = Downed published its law bus and every clear was re-checked ('verified clear'). FAIL = wanted still on after the re-clear."
		},		new Spec
		{
			RowId = "pfgate",
			Patch = "Outfit 0.7.367",
			Label = "Post-fight: self-patch, then heal",
			TypeName = "OutfitMod.PostFightGate",
			SwitchField = "Enabled",
			Section = "[PostFightGate] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.367.0",
			Markers = new string[2] { "[POSTFIGHT] phase 1", "[POSTFIGHT] phase 2" },
			Step = "ridersquad:2+squad:2:30+after:15:woundtest:Flesh@LUpperArm",
			WaitSec = 80,
			RecentSec = 150,
			Do = "Press Enter twice. 2 test riders join you, 2 armed men attack from 30 m, and after 15 s ONE TEST RIDER gets a light wound (the only body write; a test rider only). Win the fight; 80 s after Enter the row reads Outfit.log. If INFO: finish the fight with the riders close, then press Enter again to re-read (it re-spawns)."
		},
		new Spec
		{
			RowId = "crewlabel",
			Patch = "Outfit 0.7.368",
			Label = "'A rider patched up' label",
			TypeName = "OutfitMod.CrewLabel",
			SwitchField = "Enabled",
			Section = "[CrewLabel] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.368.0",
			Markers = new string[1] { "A rider patched up" },
			Step = "ridersquad:2+after:12:woundtest:Flesh@LUpperArm",
			WaitSec = 60,
			RecentSec = 150,
			Do = "Press Enter twice. 2 test riders join you; after 12 s ONE TEST RIDER gets a light wound (the only body write; a test rider only). 60 s after Enter the row reads Outfit.log for 'A rider patched up'. If INFO: the wounded rider may have healed himself (that prints another line) - best effort, unproven."
		},
		new Spec
		{
			RowId = "limbhit",
			Patch = "Wounds 0.9.9.47",
			Label = "Leg shot drops a man ~20 s",
			TypeName = "WoundsMod.LimbHitRule",
			SwitchField = "Enabled",
			Section = "[LimbHit] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.47",
			Markers = new string[1] { "[LIMBHIT]" },
			Step = "gunman:15",
			WaitSec = 35,
			RecentSec = 90,
			Do = "Press Enter twice. An armed man attacks from 15 m. Shoot him in the thigh or calf with your own gun (the row never shoots or writes): he should drop awake for ~20 s. 35 s after Enter the row reads Wounds.log for [LIMBHIT]. If INFO: no leg hit was logged - aim lower and press Enter again."
		},
		new Spec
		{
			RowId = "shooterid",
			Patch = "Wounds 0.9.9.48",
			Label = "Shooter ID when held man shot",
			TypeName = "WoundsMod.ShooterIdLog",
			SwitchField = "Enabled",
			Section = "[ShooterId] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.48",
			Markers = new string[1] { "[SHOOTERID]" },
			Step = "stranger",
			WaitSec = 40,
			RecentSec = 90,
			Do = "Press Enter twice. A man stands in front of you. Hold him up (hands up) or tie him, then shoot him once with your own gun (the row never shoots). 40 s after Enter the row reads Wounds.log for [SHOOTERID]. If INFO: he was not held when hit - try again."
		},
		new Spec
		{
			RowId = "events",
			Patch = "Hostage 0.6.108",
			Label = "Forced gang ambush (default OFF)",
			TypeName = "HostageMod.EventsCore",
			SwitchField = "Enabled",
			Section = "[Events] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.108.0",
			Must = "[EVENT]",
			RecentSec = 120,
			Step = "events:force",
			WaitSec = 30,
			Tail = "after:60:events:clear",
			SwitchOptional = true,
			Markers = new string[2] { "START ambush_gang", "men created, in combat" },
			Do = "Press Enter twice. ONE gang ambush is forced about 70 m ahead of you even though [Events] is OFF: 3-5 armed men attack. 30 s later the row reads Hostage.log; 60 s after Enter the event is cleared (far leftovers removed). If INFO: a blocker applied (story mission, camp, law fighting you, crowd/town) - the log says which; go somewhere open and press Enter again."
		},
		new Spec
		{
			RowId = "farpressure",
			Patch = "Hostage 0.6.110",
			Label = "Crew pressure counted to 50 m",
			TypeName = "HostageMod.PersonalityCore",
			SwitchField = "Enabled",
			Section = "[Resistance] FarPressure",
			LogFile = "Hostage.log",
			MinVersion = "0.6.110.0",
			Must = "SURROUND",
			RecentSec = 90,
			Step = "ridersquad:3+gunman:25",
			WaitSec = 40,
			SwitchOptional = true,
			Markers = new string[1] { "within 50 m" },
			Do = "Press Enter twice. 3 test riders join you and 1 armed enemy attacks from 25 m. AIM at him with your own gun (the row never aims or shoots). 40 s after Enter the row reads Hostage.log for the SURROUND line: PASS when it says 'crew N within 50 m' (was 20 m). Test riders are not counted as crew ([Resistance] ExcludeTestRiders), they print as excluded - this proves the range value only. If INFO: you did not aim at him - press Enter again and aim."
		},
		new Spec
		{
			RowId = "personality",
			Patch = "Hostage 0.6.110",
			Label = "Cowards run, stubborn men hold",
			TypeName = "HostageMod.PersonalityCore",
			SwitchField = "Enabled",
			Section = "[Personality] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.110.0",
			Must = null,
			RecentSec = 120,
			Step = "personality:cycle+ridersquad:6+squad:3:40",
			WaitSec = 45,
			Tail = "after:90:personality:clear",
			Markers = new string[4] { "-> coward (TESTBENCH forced)", "-> stubborn (TESTBENCH forced)", "-> normal (TESTBENCH forced)", "coward runs from" },
			Do = "Press Enter twice, then stay with your riders. 6 test riders join you and 3 armed men attack from 40 m; the row forces their rolls coward, stubborn, normal (the only write is one flag in Hostage). The coward is outnumbered (your 7 armed vs his 3) and should run from you for ~20 s; a stubborn man never surrenders (aim at him: [GRIT] says 'stubborn - holds out'). 45 s after Enter the row reads Hostage.log; 90 s after Enter the force is cleared. If INFO: they may not have been rolled yet - stay in view and press Enter again."
		},
		new Spec
		{
			RowId = "flee",
			Patch = "Hostage 0.6.111",
			Label = "Far, outnumbered men run",
			TypeName = "HostageMod.FleeCore",
			SwitchField = "Enabled",
			Section = "[Flee] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.111.0",
			Must = null,
			RecentSec = 120,
			Step = "flee:test+ridersquad:8+squad:4:45",
			WaitSec = 50,
			Tail = "after:90:flee:clear",
			Markers = new string[2] { "range runs from", "stays: stubborn" },
			Do = "Press Enter twice, then stay with your riders and do NOT walk toward the men. 8 test riders join you and 4 armed men attack from 45 m; the row forces their rolls coward, stubborn, normal ... (the only writes are two flags in Hostage). A normal man 35 m+ away with none of yours within 15 m, outnumbered 2:1, should run from you for ~25 s ([FLEE] ... range runs from); the stubborn one stays ([FLEE] ... stays: stubborn). 50 s after Enter the row reads Hostage.log; 90 s after Enter the test flags are cleared. If INFO: they closed in under 35 m before the first look, or came within 15 m of a rider - press Enter again and move AWAY from them to keep the range."
		},
		new Spec
		{
			RowId = "stayput",
			Patch = "Hostage 0.6.112",
			Label = "Hands-up man stays put",
			TypeName = "HostageMod.StayPutCore",
			SwitchField = "Enabled",
			Section = "[HoldWalk] StayPut",
			LogFile = "Hostage.log",
			MinVersion = "0.6.112.0",
			Must = null,
			RecentSec = 120,
			Step = "stayput:test+stranger",
			WaitSec = 45,
			Tail = "after:90:stayput:clear",
			Markers = new string[2] { "[STAYPUT-TEST] kicked", "[STAYPUT-TEST] PASS" },
			Do = "Press Enter twice. A man stands in front of you. AIM at him with your gun and press E (Hands Up) so his hands go up, then keep aiming at him. 3 s after his hands are up the row gives him ONE flee task (the only write is one flag in Hostage); Hostage must plant him again and 6 s later logs [STAYPUT-TEST] PASS (he is within 2.5 m of where he started). 45 s after Enter the row reads Hostage.log; 90 s after Enter the flag is cleared. If INFO: you did not hold him up in time - press Enter again and aim at him at once."
		},
		new Spec
		{
			RowId = "leftrider",
			Patch = "TestBench 0.1.48",
			Label = "Old rider removed on next row",
			TypeName = "HostageMod.StayPutCore",
			SwitchField = "Enabled",
			Section = "[HoldWalk] StayPut",
			LogFile = "TestBench.log",
			MinVersion = "0.6.112.0",
			Must = "[CLEAR]",
			RecentSec = 120,
			Step = "sim:tie+after:25:sim:tie",
			WaitSec = 50,
			SwitchOptional = true,
			Markers = new string[1] { "[CLEAR] deleted leftover test rider" },
			Do = "Press Enter twice and do nothing. Scene 1 (a crew test rider and an enemy) starts; 25 s later scene 2 starts, which clears scene 1. The old rider must be REMOVED (log '[CLEAR] deleted leftover test rider'), not left standing armed (the Miles Collier case). 50 s after Enter the row reads TestBench.log. If INFO: scene 1 was already over (rider gone) - press Enter again. [TestBench] DeleteLeftoverRiders=false = old behaviour."
		},
		new Spec
		{
			RowId = "arrestsnap",
			Patch = "Hostage 0.6.113",
			Label = "Crew tie clip: no snap onto him",
			TypeName = "HostageMod.ArrestSnapCore",
			SwitchField = "Enabled",
			Section = "[ArrestSnap] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.113.0",
			Must = "[ARRESTSNAP]",
			RecentSec = 120,
			Step = "sim:tie25",
			WaitSec = 75,
			Markers = new string[1] { "[ARRESTSNAP] crew ped=" },
			Do = "Press Enter twice and watch. A crew test rider shoots an enemy 25 m away; he gives up and your man walks over and ties him. 75 s after Enter the row reads Hostage.log: PASS when the arrest clip logged '[ARRESTSNAP] crew ped=.. was N m from victim' (N small = no snap; 'too far' = the clip was played where he stands). If INFO: the tie did not happen in time - press Enter again. [ArrestSnap] Enabled=false = old behaviour."
		},
		new Spec
		{
			RowId = "pfcheck",
			Patch = "Outfit 0.7.369",
			Label = "Crew medic checks after a fight",
			TypeName = "OutfitMod.PostFightCheck",
			SwitchField = "Enabled",
			Section = "[PostFightCheck] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.369.0",
			Must = "[POSTFIGHTCHECK]",
			RecentSec = 120,
			Step = "ridersquad:2+after:12:woundtest:Flesh@LUpperArm+after:15:pfcheck:fight",
			WaitSec = 55,
			Markers = new string[3] { "medic checks start", "check #1 (", "check #2 (" },
			Do = "Press Enter twice and stay with your riders; no real fight is needed. 2 test riders join you; after 12 s ONE TEST RIDER gets a light wound (the only body write; a test rider only); after 15 s Outfit pretends a fight is on for 3 s (one flag in Outfit's own post-fight clock). 5 s after it ends the crew do their first medic check (themselves, then each other, the best medic first), 10 s later the second. 55 s after Enter the row reads Outfit.log: PASS = 'medic checks start' + 'check #1' + 'check #2'. Each check line shows who is hurt, who started to patch up, and its own ms. If INFO: the riders had not joined yet - press Enter again. [PostFightCheck] Enabled=false = old behaviour."
		},
		new Spec
		{
			RowId = "tieclip",
			Patch = "Outfit 0.7.370",
			Label = "Tie-all waits for the arrest clip",
			TypeName = "OutfitMod.TieAllClipWait",
			SwitchField = "Enabled",
			Section = "[CrewHostages] TieAllClipWait",
			LogFile = "Outfit.log",
			MinVersion = "0.7.370.0",
			Must = "[TIECLIP]",
			RecentSec = 150,
			Step = "tieall",
			WaitSec = 95,
			Markers = new string[1] { "arrest clip done" },
			Do = "Press Enter twice and stand back. Two armed test riders and two armed enemies spawn; when an enemy gives up or goes down the row fires Outfit's F3 Tie them all up order (the same scene as the Tie them all row; nothing is written to anyone). A crew man walks to a hands-up man and ties him standing. 95 s after Enter the row reads Outfit.log: PASS = a '[TIECLIP] ... arrest clip done, waited N ms, playing=..' line (the crew man stayed on the tie until the arrest clip finished; the job end then reads 'tied' and [TIESTAT] counts it ok). 'still busy at the 4500 ms cap' = the clip never reported done (not a PASS). If INFO: the men were downed (hogtie path) or nobody gave up in time - press Enter again. [CrewHostages] TieAllClipWait=false = old behaviour."
		},
		new Spec
		{
			RowId = "range45",
			Patch = "Outfit 0.7.373",
			Label = "Crew reach 45 m: heal + tie",
			TypeName = "OutfitMod.RangeRaise",
			SwitchField = "Enabled",
			Section = "[RangeRaise] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.7.373.0",
			Must = "[RANGETEST]",
			RecentSec = 150,
			Step = "ridersquad:3+after:12:rangetest:45",
			WaitSec = 120,
			Markers = new string[1] { "[RANGETEST] PASS 45 m" },
			Do = "Press Enter twice and stay near your riders; no fight is needed. 3 test riders join you; 12 s later a WOUNDED man (one light wound on a test man) and a SURRENDERED man (hands up) are placed about 45 m ahead of you. The row sets Outfit's heal choice to 'take hostages' for the run (put back afterwards), starts the post-fight medic check and fires the F3 'Tie them all up' order. At the 50 m default the crew must reach both: the wounded captive gets a medic and is treated, the surrendered man is tied. Screen text shows who is reached; 120 s after Enter the row reads TestBench.log: PASS = '[RANGETEST] PASS 45 m'. If the range is set under 45 m the PASS is the opposite (nobody comes). If INFO: the men did not spawn or a rider died - press Enter again. [TestBench] RangeRows=false hides this."
		},
		new Spec
		{
			RowId = "range65",
			Patch = "Outfit 0.7.373",
			Label = "Crew stop at 65 m (control)",
			TypeName = "OutfitMod.RangeRaise",
			SwitchField = "Enabled",
			Section = "[RangeRaise] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.7.373.0",
			Must = "[RANGETEST]",
			RecentSec = 150,
			Step = "ridersquad:3+after:12:rangetest:65",
			WaitSec = 120,
			Markers = new string[1] { "[RANGETEST] PASS 65 m" },
			Do = "Press Enter twice and stay near your riders; no fight is needed. Same scene as the 45 m row but the wounded man and the surrendered man are about 65 m ahead. At the 50 m default this is the CONTROL: PASS = '[RANGETEST] PASS 65 m' means nobody walked out to them (no medic, no tie) because they are out of range. If you set Heal.Radius / PostFightCheck.Radius / F3.TieAllRangeM to 70 the PASS flips: the crew must reach both. 120 s after Enter the row reads TestBench.log. If INFO: the men did not spawn - press Enter again. [TestBench] RangeRows=false hides this."
		},
		new Spec
		{
			RowId = "letgo",
			Patch = "Hostage 0.6.116",
			Label = "E lets go of an escorted man",
			TypeName = "HostageMod.EscortLetGoCore",
			SwitchField = "Enabled",
			Section = "[EscortLetGo] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.116.0",
			Must = null,
			RecentSec = 120,
			Step = "letgo:test+stranger",
			WaitSec = 40,
			Tail = "after:90:letgo:clear",
			Markers = new string[2] { "[LETGO-TEST] grabbed", "[LETGO-TEST] PASS" },
			Do = "Press Enter twice. A man stands in front of you. AIM at him with your gun and press E (Hands Up) so his hands go up, then keep aiming at him. 1.5 s later Hostage grabs him itself (the same Grab and lead as G), 3 s after the grab it runs the same release a real tap of E runs, and 1.5 s later logs [LETGO-TEST] PASS (he is no longer grabbed). 40 s after Enter the row reads Hostage.log; 90 s after Enter the test flag is cleared. For the REAL key: grab a tied man with E, wait 2 s, tap E again - Hostage.log shows '[LETGO] E pressed ...'. If INFO: you did not hold him up in time - press Enter again and aim at him at once."
		},
		new Spec
		{
			RowId = "lightheal",
			Patch = "Outfit 0.7.371",
			Label = "Light wound still gets a medic",
			TypeName = "OutfitMod.LightWounds",
			SwitchField = "Enabled",
			Section = "[Heal] TreatLightWounds",
			LogFile = "Outfit.log",
			MinVersion = "0.7.371.0",
			Must = "[LIGHTHEAL]",
			RecentSec = 120,
			Step = "ridersquad:2+after:12:woundtest:Flesh@LUpperArm",
			WaitSec = 60,
			Markers = new string[1] { "[LIGHTHEAL] ped" },
			Do = "Press Enter twice and stay with your riders; no fight is needed. 2 test riders join you; after 12 s ONE TEST RIDER gets one light wound (Flesh, left upper arm; the only body write, a test rider only). Before this patch Heal skipped him silently because his Wounds severity is under 0.15. 60 s after Enter the row reads Outfit.log: PASS = a '[LIGHTHEAL] ... Severity() 0.xx is under the threshold 0.15 but a rider can ... light pass 1/2' line (the other rider was sent to him). '[HEALSKIP]' lines show why anyone was skipped, with the real Severity() value. If INFO: the wounded rider healed himself first or the riders had not joined - press Enter again. [Heal] TreatLightWounds=false = old behaviour."
		},
		new Spec
		{
			RowId = "deadname",
			Patch = "Wounds 0.9.9.50",
			Label = "Dead card shows his name",
			TypeName = "WoundsMod.DeadNameCore",
			SwitchField = "Enabled",
			Section = "[DeadName] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.50",
			Must = "[DEADNAME]",
			RecentSec = 120,
			Step = "squad:3:25+after:60:deadname:probe",
			WaitSec = 62,
			Markers = new string[1] { "header name '" },
			Do = "Press Enter twice. 3 armed men attack from 25 m: kill at least one and stay within 40 m of his body. 60 s after Enter the row (read only) asks Wounds which name the dead-card header would show for each dead man near you; 62 s after Enter it reads Wounds.log: PASS = a '[DEADNAME] ped N header name ...' line (from Wounds when Outfit / Nemesis gave none). INFO = nobody dead near you, or the men carry no name anywhere ('no name anywhere' = header unchanged, as designed). Then hold H on the body: the header should read NAME - DEAD. [DeadName] Enabled=false = old header."
		},
		new Spec
		{
			RowId = "eventsvis",
			Patch = "Hostage 0.6.114",
			Label = "Ambush men drawn (outfit set)",
			TypeName = "HostageMod.EventsCore",
			SwitchField = "OutfitVariation",
			Section = "[Events] OutfitVariation",
			LogFile = "Hostage.log",
			MinVersion = "0.6.114.0",
			Must = "[EVENT]",
			RecentSec = 120,
			Step = "events:force",
			WaitSec = 25,
			Tail = "after:60:events:clear",
			SwitchOptional = true,
			Markers = new string[2] { "VISCHECK spawn", "VISCHECK +2s" },
			Do = "Press Enter twice. ONE gang ambush is forced about 70 m ahead of you (even though [Events] is OFF); 3-5 armed men attack. LOOK at them: is every man drawn (a body, clothes, a gun in his hand), or is there a name label / gun with no man? 25 s after Enter the row reads Hostage.log: PASS only means the [EVENT] VISCHECK lines were written (one per man at spawn and 2 s later). The lines hold the game's own answers (visible, alpha, outfit before / now, model) - they do not prove a man is drawn, your eyes do. Tell me which men you could not see. At 60 s the event is cleared. [Events] OutfitVariation=false = the old spawn (no outfit call), the lines are still written, so you can compare. If INFO: a blocker applied (mission, camp, law, crowd) - go somewhere open and press Enter again."
		},
		new Spec
		{
			RowId = "animlog",
			Patch = "Hostage 0.6.115",
			Label = "Which clip a surrendered man plays",
			TypeName = "HostageMod.AnimLogCore",
			SwitchField = "Enabled",
			Section = "[AnimLog] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.115.0",
			Must = "[ANIMLOG]",
			RecentSec = 150,
			Step = "sim:tie25",
			WaitSec = 75,
			Markers = new string[1] { "[ANIMLOG] ped=" },
			Extract = "PLAYING: (.*?) \\| tasks",
			Do = "Press Enter twice (open country). A test rider stands 4 m ahead and ONE enemy 29 m ahead; the rider shoots and pressures him until his hands go up. 75 s after Enter the row reads Hostage.log and shows the clip name(s) the logger saw ('none of 48 candidates' = a pose that is not on the list). It sets nothing and plays nothing. If INFO: he did not surrender yet - press Enter again."
		},
		new Spec
		{
			RowId = "kopunch",
			Patch = "Wounds 0.9.9.54",
			Label = "Punched captive goes down and stays",
			TypeName = "WoundsMod.KoPunchRule0951",
			SwitchField = "Enabled",
			Section = "[TestBenchHook] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.54",
			Must = "[KOPUNCH-TEST]",
			RecentSec = 120,
			Step = "captive+after:8:kopunch:bound",
			WaitSec = 32,
			Tail = "after:70:kopunch:clear",
			Markers = new string[1] { "[KOPUNCH-TEST] PASS bound" },
			Fails = new string[1] { "[KOPUNCH-TEST] FAIL bound" },
			Do = "Press Enter twice. A man appears 8 m in front of you and Hostage ties him. 8 s later Wounds' own test hook sends 7 head hits at 400 ms spacing, NO flinch (0.9.9.54 default; real punches give a hostage none) to the nearest tied captive within 20 m. Wounds watches him: PASS = down (ragdolling or NOT standing upright; the game's KO-task status is not used) 3 s after the last hit, stays down for the next 10 s, fewer than 5 'ragdoll again' orders, no [KOFAIL]. FAIL = not down at 3 s / got up / 5+ orders (that is BUG-69; expected on Wounds 0.9.9.51). 32 s after Enter the row reads Wounds.log. If INFO: no knock-out was recorded after 12 hits, or no tied man was found - press Enter again. [Realism] HostageKoClip=false = 0.9.9.51 (expected FAIL)."
		},
		new Spec
		{
			RowId = "kopunchfree",
			Patch = "Wounds 0.9.9.54",
			Label = "Punched free man goes down (control)",
			TypeName = "WoundsMod.KoPunchRule0951",
			SwitchField = "Enabled",
			Section = "[TestBenchHook] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.54",
			Must = "[KOPUNCH-TEST]",
			RecentSec = 120,
			Step = "stranger+after:6:kopunch:free",
			WaitSec = 30,
			Tail = "after:70:kopunch:clear",
			Markers = new string[1] { "[KOPUNCH-TEST] PASS free" },
			Fails = new string[1] { "[KOPUNCH-TEST] FAIL free" },
			Do = "Press Enter twice. A free (untied) man stands 4 m in front of you. 6 s later Wounds' own test hook sends the same 7 head hits at 400 ms to the nearest free man within 20 m. CONTROL: it shows whether Wounds' own ragdoll drop works on an unbound man (never seen working in any log). Same verdict as the kopunch row. 30 s after Enter the row reads Wounds.log. FAIL here with PASS on the captive row would mean the captive fix works and the unbound path does not; FAIL on both: the hook's flinch simulation or the drop itself. If INFO: no knock-out recorded, or the man walked off - press Enter again."
		},
		new Spec
		{
			RowId = "kopunchcuff",
			Patch = "Wounds 0.9.9.54",
			Label = "Punched cuffed man goes down",
			TypeName = "WoundsMod.KoPunchRule0951",
			SwitchField = "Enabled",
			Section = "[TestBenchHook] Enabled",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.54",
			Must = "[KOPUNCH-TEST]",
			RecentSec = 150,
			Step = "sim:tie25+after:80:kopunch:cuffed",
			WaitSec = 108,
			Tail = "after:140:kopunch:clear",
			Markers = new string[1] { "[KOPUNCH-TEST] PASS cuffed" },
			Fails = new string[1] { "[KOPUNCH-TEST] FAIL cuffed" },
			Do = "Press Enter twice (open country). A test rider stands 4 m ahead and one enemy 29 m ahead; the rider pressures him until he gives up and the rider arrests him (cuffed, standing - the state of BUG-76). 80 s later Wounds' own hook sends 7 head hits at 400 ms, no flinch, to the nearest cuffed man standing upright within 45 m. PASS = down (ragdolling or not upright) 3 s after the last hit, stays down 10 s, fewer than 5 'ragdoll again' orders, no [KOFAIL]. The game's KO-task status is NOT used. 108 s after Enter the row reads Wounds.log. Wounds.log also shows the raw [KOCLIP] line. If INFO: no cuffed standing man yet (he did not surrender in time) - press Enter again."
		},
		new Spec
		{
			RowId = "assess",
			Patch = "Hostage 0.6.107",
			Label = "Outnumbered men step back, look",
			TypeName = "HostageMod.AssessCore",
			SwitchField = "Enabled",
			Section = "[Assess] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.107.0",
			Must = "[ASSESS]",
			RecentSec = 90,
			Step = "squad:5:30",
			WaitSec = 25,
			Markers = new string[2] { "outnumbered", "back in the fight" },
			Do = "Press Enter twice, then stand still: 5 armed men attack from 30 m. After 25 s the row prints PASS if at least one man stepped back / took cover and then returned to the fight. If INFO: they may have been under 3:1 or within 6 m of you - move away and press Enter again."
		},
		new Spec
		{
			RowId = "witrescan",
			Patch = "Outfit 0.7.374",
			Label = "Late witness is found by the re-scan",
			TypeName = "OutfitMod.WitnessRescan",
			SwitchField = "Enabled",
			Section = "[Word] WordRescanMs",
			LogFile = "Outfit.log",
			MinVersion = "0.7.374.0",
			Must = "[WORDRESCAN-TEST]",
			RecentSec = 150,
			Step = "stranger+after:4:ohook:witrescan:start+after:8:stranger+after:10:ohook:witrescan:punch+after:30:ohook:witrescan:judge",
			WaitSec = 40,
			Markers = new string[1] { "[WORDRESCAN-TEST] PASS" },
			Fails = new string[1] { "[WORDRESCAN-TEST] FAIL" },
			Do = "Press Enter twice and stand still. A man stands in front of you; at 4 s Outfit starts ONE synthetic beating of him as a Laramie crime (one test word event, never stored, no word is sent); at 8 s a SECOND man is spawned, who arrives after the first witness scan; from 10 s Outfit simulates 8 punches one a second; at 30 s it judges. PASS = the re-scan found the late man as a witness. FAIL = it found nobody (the log line says why: how far the second man is and whether he can be a witness at all). The only write is the test event Outfit creates and removes again. 40 s after Enter the row reads Outfit.log. If INFO: Outfit older than 0.7.374, or [Word] WordRescanMs=0."
		},
		new Spec
		{
			RowId = "witreact",
			Patch = "Outfit 0.7.375",
			Label = "Witness turns to face you",
			TypeName = "OutfitMod.WitnessReact",
			SwitchField = "Enabled",
			Section = "[WitnessReact] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.375.0",
			Must = "[WITREACT-TEST]",
			RecentSec = 150,
			Step = "stranger+after:6:ohook:witreact:go",
			WaitSec = 12,
			SwitchOptional = true,
			Markers = new string[1] { "[WITREACT-TEST] PASS" },
			Fails = new string[1] { "[WITREACT-TEST] FAIL" },
			Do = "Press Enter twice and watch the man in front of you. At 6 s Outfit forces ONE reaction on him even though [WitnessReact] is off by default: he turns to face you for 4 s and a gang man would shout once (the test man is a stranger, so expect the turn). PASS = the order was given and logged; whether he visibly turns is for YOU to watch (the row cannot see it). Writes only a turn task to that one man. 12 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "healroe",
			Patch = "Outfit 0.7.376",
			Label = "Heal follows the F3 ROE order",
			TypeName = "OutfitMod.HealRoe",
			SwitchField = "Enabled",
			Section = "[Heal] FollowRoe",
			LogFile = "Outfit.log",
			MinVersion = "0.7.376.0",
			Must = "[HEALROE-TEST]",
			RecentSec = 150,
			Step = "ohook:healroe:go",
			WaitSec = 4,
			Markers = new string[1] { "[HEALROE-TEST] PASS" },
			Fails = new string[1] { "[HEALROE-TEST] FAIL" },
			Do = "Press Enter twice. The row sets F3 row 9 to TAKE THEM ALIVE for ONE call, asks Outfit what a heal row on \"my gang\" would really use, and puts row 9 back at once. PASS = Outfit raises it to take hostages. Nothing spawns; no heal runs (the range rows do that). 4 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "bleedfirst",
			Patch = "Outfit 0.7.377",
			Label = "Bleeding captive healed first",
			TypeName = "OutfitMod.BleedFirst",
			SwitchField = "Enabled",
			Section = "[BleedFirst] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.377.0",
			Must = "[BLEEDFIRST-TEST]",
			RecentSec = 150,
			Step = "captive+after:8:ohook:bleedfirst:go",
			WaitSec = 14,
			Markers = new string[1] { "[BLEEDFIRST-TEST] PASS" },
			Fails = new string[1] { "[BLEEDFIRST-TEST] FAIL" },
			Do = "Press Enter twice. A man in front of you is made your hostage; at 8 s Outfit reads him (Wounds pulse and severity) and logs whether the rule would call him bleeding (heal before tie). PASS = a captive was found and the rule gave an answer; it does NOT prove the heal order (that needs a real wounded captive in a fight). Read only. 14 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "tiediag",
			Patch = "Outfit 0.7.378",
			Label = "Failed tie logs the captive state",
			TypeName = "OutfitMod.TieDiag",
			SwitchField = "Enabled",
			Section = "[TieDiag] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.378.0",
			Must = "[TIEDIAG-TEST]",
			RecentSec = 150,
			Step = "captive+after:8:ohook:tiediag:go",
			WaitSec = 14,
			Markers = new string[1] { "[TIEDIAG-TEST] PASS" },
			Fails = new string[1] { "[TIEDIAG-TEST] FAIL" },
			Do = "Press Enter twice. A man in front of you is made your hostage; at 8 s Outfit writes the [TIEDIAG] state line for him exactly as a failed tie would. PASS = the line was written (look for it in Outfit.log: ragdoll, pulse, body, hogtied, distance, rider state). It does NOT prove the 3 s settle wait helps a real hogtie. Read only. 14 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "spareunarmed",
			Patch = "Outfit 0.7.379",
			Label = "Crew spares an unarmed man",
			TypeName = "OutfitMod.SpareUnarmed",
			SwitchField = "Enabled",
			Section = "[Posse] SpareUnarmed",
			LogFile = "Outfit.log",
			MinVersion = "0.7.379.0",
			Must = "[SPAREUNARMED-TEST]",
			RecentSec = 150,
			Step = "stranger+after:6:ohook:spareunarmed:go+after:9:ohook:spareunarmed:go",
			WaitSec = 14,
			Markers = new string[1] { "[SPAREUNARMED-TEST] PASS" },
			Fails = new string[1] { "[SPAREUNARMED-TEST] FAIL" },
			Do = "Press Enter twice and do NOT draw on the man. An unarmed man stands in front of you. At 6 s Outfit reads whether he holds a weapon and whether he is fighting you or the posse; at 9 s (after the 1 s grace) it asks the real rule again. PASS = the rule says SPARED for an unarmed calm man (or correctly says not spared because he is armed / fighting). It does not make any shot happen; real sparing is only seen in a fight. Read only. 14 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "anymeansthreat",
			Patch = "Outfit 0.7.380",
			Label = "Any-means rider covers vs armed man",
			TypeName = "OutfitMod.AnyMeansThreat",
			SwitchField = "ThreatM",
			Section = "[CrewHostages] AnyMeansThreatM",
			LogFile = "Outfit.log",
			MinVersion = "0.7.380.0",
			Must = "[ANYMEANS-TEST]",
			RecentSec = 150,
			Step = "ohook:anymeansthreat:go",
			WaitSec = 4,
			Markers = new string[1] { "[ANYMEANS-TEST] PASS" },
			Fails = new string[1] { "[ANYMEANS-TEST] FAIL" },
			Do = "Press Enter twice. The row sets F3 row 9 to CAPTURE BY ANY MEANS for ONE call, reads the nearest armed man in the crew's enemy list (distance from you) and asks the real rule whether it would hold the walk-in (limit [CrewHostages] AnyMeansThreatM, default 6 m); row 9 is put back at once. PASS = the rule's answer matches the distance (hold within the limit, walk beyond it or with nobody armed near). The switch shown is the limit itself (0 = off = 0.7.379). Nothing spawns. 4 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "surrenderguard",
			Patch = "Outfit 0.7.381",
			Label = "Surrender guard fast + shot log",
			TypeName = "OutfitMod.SurrenderGuard",
			SwitchField = "Enabled",
			Section = "[SurrenderGuard] Enabled",
			LogFile = "Outfit.log",
			MinVersion = "0.7.381.0",
			Must = "[SURRENDERGUARD-TEST]",
			RecentSec = 150,
			Step = "ohook:surrenderguard:go",
			WaitSec = 4,
			Markers = new string[1] { "[SURRENDERGUARD-TEST] PASS" },
			Fails = new string[1] { "[SURRENDERGUARD-TEST] FAIL" },
			Do = "Press Enter twice. Outfit reports whether any man surrendered in the last 15 s (the shooting guard then runs every 100 ms instead of 200 ms) and prints one sample [SHOTDIAG] line from the real rule. PASS = the interval matches the state and the line format is right. A real [SHOTDIAG] line only appears after a real [SURRENDER-SHOT] in a fight. Read only. 4 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "unarmed",
			Patch = "Hostage 0.6.117",
			Label = "Unarmed man runs or gives up",
			TypeName = "HostageMod.UnarmedCore",
			SwitchField = "Enabled",
			Section = "[Unarmed] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.117.0",
			Must = "[UNARMED] ",
			RecentSec = 150,
			Step = "hrows:gate:unarmed+hrows:force:normal+hrows:legacy:go+ridersquad:3+brawler",
			WaitSec = 30,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { "[UNARMED] ped=" },
			Extract = "\\[UNARMED\\] ped=\\d+ (\\w+ [a-z ]+[^:]*)",
			Do = "Press Enter twice and keep your gun in hand. 3 test riders join you and a man comes at you with his FISTS (hostile, nothing in his hand). The row forces his roll to normal and, on Hostage 0.6.121, switches the weighted model off for this test so the 0.6.117 rule logs. After the 2 s grace he should run for 20 s (a normal man always runs; only a rare brave charger stays): [UNARMED] ped=N normal runs for 20 s. 30 s after Enter the row reads Hostage.log; 90 s after Enter the force and the switch are put back. INFO = Hostage older than 0.6.117, or he was not hostile / had no gun on him long enough: press Enter again. Before 0.6.117 he fought on (Bud Cutler 13:37)."
		},
		new Spec
		{
			RowId = "stayfast",
			Patch = "Hostage 0.6.118",
			Label = "Hands-up man planted at 300 ms",
			TypeName = "HostageMod.StayPutCore",
			SwitchField = "Fast",
			Section = "[HoldWalk] StayPutFast",
			LogFile = "Hostage.log",
			MinVersion = "0.6.118.0",
			Must = null,
			RecentSec = 150,
			Step = "hrows:gate:stayfast+stayput:test+stranger",
			WaitSec = 45,
			Tail = "after:90:stayput:clear",
			Markers = new string[2] { "[STAYPUT-TEST] kicked", "[STAYPUT-TEST] PASS" },
			Fails = new string[1] { "[STAYPUT-TEST] FAIL" },
			Do = "Press Enter twice. A man stands in front of you. AIM at him with your gun and press E (Hands Up) so his hands go up, then keep aiming. 3 s later the row gives him ONE flee task (the existing 0.1.47 hook, one flag in Hostage); Hostage 0.6.118 plants him again after 300 ms (was 1000 ms) and 6 s later logs [STAYPUT-TEST] PASS (he is within 2.5 m of where he started). The row cannot measure the 300 ms itself: PASS proves he is planted, the speed is for you to watch (he should barely take a step). 45 s after Enter the row reads Hostage.log; 90 s after Enter the test flag is cleared."
		},
		new Spec
		{
			RowId = "gritodds",
			Patch = "Hostage 0.6.119",
			Label = "Grit: personality + numbers",
			TypeName = "HostageMod.GritOddsCore",
			SwitchField = "Enabled",
			Section = "[GritOdds] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.119.0",
			Must = "[GRIT]",
			RecentSec = 150,
			Step = "hrows:gate:gritodds+sim:grit",
			WaitSec = 75,
			Markers = new string[1] { "numbers " },
			Extract = "(personality [^,]+, numbers [^,;\\]]+)",
			Do = "Press Enter twice. The existing layered-grit scene: an armed man is spawned for you to hold up. AIM at him; Hostage evaluates his grit and writes a [GRIT] line. On 0.6.119+ the line carries \"personality +-N, numbers M v H +-X\": the personality weight and the numbers bonus. 75 s after Enter the row reads Hostage.log for a [GRIT] line with \"numbers \". INFO = you did not aim at him in time, or [GritOdds] is off."
		},
		new Spec
		{
			RowId = "hogretry",
			Patch = "Hostage 0.6.120",
			Label = "Failed hogtie is retried",
			TypeName = "HostageMod.HogRetryCore",
			SwitchField = "Enabled",
			Section = "[HogRetry] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.120.0",
			Must = "[CREWHOSTAGE]",
			RecentSec = 150,
			Step = "hrows:gate:hogretry+sim:hogonly",
			WaitSec = 70,
			Markers = new string[1] { "vanilla hogtie started" },
			Extract = "(vanilla hogtie started[^\\r\\n]{0,60})",
			Do = "Press Enter twice. The existing hogtie-only crew arrest scene runs (a surrendered man, a crew rider orders the vanilla hogtie). PASS = Hostage logged \"[CREWHOSTAGE] vanilla hogtie started\". Whether the hogtie then FAILS is luck (42 % did live): when it does, Hostage.log gets [HOGDIAG] and [HOGRETRY] lines (look for them yourself; this row cannot make a hogtie fail). 70 s after Enter the row reads Hostage.log. INFO = the crew did not start a Hostage-side hogtie in this run (an Outfit-started tie is not covered by 0.6.120)."
		},
		new Spec
		{
			RowId = "unarmedbeh",
			Patch = "Hostage 0.6.121",
			Label = "Unarmed: one weighted choice",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:unarmedbeh+hrows:force:normal+hrows:count:go+ridersquad:3+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { "[UNARMED-BEH] ped=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Press Enter twice and keep your gun in hand. 3 test riders join you and a man comes at you with his FISTS; his roll is forced to normal. After the 2 s grace Hostage logs ONE [UNARMED-BEH] line per 8 s phase. Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim1",
			Patch = "Hostage 0.6.121",
			Label = "Limit 1: coward v 10",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:lim1+hrows:force:coward+hrows:count:go+ridersquad:10+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { " coward grit=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Press Enter twice. 10 test riders join you (ridersquad 10) and ONE unarmed man with fists comes at you; his roll is forced to COWARD. He is alone against 11 (you and 10): expect a coward to run or give up (FLEE / SURRENDER, never CHARGE). Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). Keep your gun in hand (the man only reacts to a gun on him). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim2",
			Patch = "Hostage 0.6.121",
			Label = "Limit 2: stubborn v 10",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:lim2+hrows:force:stubborn+hrows:count:go+ridersquad:10+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { " stubborn(brave) grit=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Press Enter twice. 10 test riders join you and ONE unarmed man with fists comes at you; his roll is forced to STUBBORN (so he counts as brave). He is alone against 11: the numbers push him toward FLEE / SURRENDER but personality is the bigger weight, so STAY or the rare CHARGE is still possible. Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). Keep your gun in hand (the man only reacts to a gun on him). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim3",
			Patch = "Hostage 0.6.121",
			Label = "Limit 3: normal v 3 borderline",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:lim3+hrows:force:normal+hrows:count:go+ridersquad:2+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { " normal grit=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Press Enter twice. 2 test riders join you (3 of yours with you) and ONE unarmed normal man with fists comes at you. This is the borderline case: the numbers bonus is small (about 5 of 12 points) so the weights stay close to the 1:1 table; any of FLEE / SURRENDER / STAY can come up. Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). Keep your gun in hand (the man only reacts to a gun on him). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim4",
			Patch = "Hostage 0.6.121",
			Label = "Limit 4: brave unarmed, pick/draw",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:lim4+hrows:force:stubborn+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { " stubborn(brave) grit=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Hostage has no pick-up or draw-from-holster behaviour (NOT built in 0.6.121: no vanilla ped-picks-up-a-weapon native is wired, and a draw could arm an unarmed man), so this row can only show what he DECIDES; no weapon appears and nothing is given. Press Enter twice. No riders: ONE unarmed man with fists comes at you; his roll is forced to STUBBORN (the bravest type). The row only logs his decision; he may STAY or CHARGE with his fists, but he will NOT pick up or draw anything. UNPROVEN that a holstered or ground weapon is ignored in game: if you SEE him pick up or draw a weapon, tell me - that would be the game, not Hostage.  Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). Keep your gun in hand (the man only reacts to a gun on him). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim5",
			Patch = "Hostage 0.6.121",
			Label = "Limit 5: timid unarmed, pick/draw",
			TypeName = "HostageMod.UnarmedWeightsCore",
			SwitchField = "Enabled",
			Section = "[UnarmedWeights] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.121.0",
			Must = "[UNARMED-BEH]",
			RecentSec = 150,
			Step = "hrows:gate:lim5+hrows:force:coward+brawler",
			WaitSec = 35,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[1] { " coward grit=" },
			Extract = "(grit=\\d+ personality=\\d+ numbers=\\S+ \\([^)]*\\) phase=\\d+ .*-> [A-Z]+)",
			Do = "Hostage has no pick-up or draw-from-holster behaviour (NOT built in 0.6.121: no vanilla ped-picks-up-a-weapon native is wired, and a draw could arm an unarmed man), so this row can only show what he DECIDES; no weapon appears and nothing is given. Press Enter twice. No riders: ONE unarmed man with fists comes at you; his roll is forced to COWARD (lowest bravery). The row only logs his decision: expect FLEE or SURRENDER, never CHARGE; no pick-up, no draw. Each [UNARMED-BEH] line in Hostage.log carries grit, personality (weight points), numbers (bonus) with the counts (mine v his), the phase, the weights in percent, the roll and the decision (FLEE / SURRENDER / STAY / CHARGE). Keep your gun in hand (the man only reacts to a gun on him). 35 s after Enter the row reads Hostage.log; 90 s after Enter the force is put back."
		},
		new Spec
		{
			RowId = "lim6",
			Patch = "Hostage 0.6.119",
			Label = "Limit 6: adrenaline fade (table)",
			TypeName = "HostageMod.GritOddsCore",
			SwitchField = "Enabled",
			Section = "[GritOdds] Enabled",
			LogFile = "Hostage.log",
			MinVersion = "0.6.119.0",
			Must = "[GRIT]",
			RecentSec = 150,
			Step = "hrows:gate:lim6+sim:grit",
			WaitSec = 75,
			Markers = new string[1] { "adrenaline fade x" },
			Extract = "(adrenaline fade x[0-9.]+)",
			Do = "THIS ONE IS A TABLE TEST, NOT PROVEN IN GAME. Landing exactly on the give-up line with adrenaline cannot be forced in the game; the proof is the Hostage GritOdds table tests (the old flat +35 no-fade is gone by default: with [GritOdds] on it fades over 25 s to a 40 % floor; AdrenalineFade=false or Enabled=false restores the flat +35; the brave/hothead =100 gate is unchanged). The in-game part: the existing layered-grit scene spawns an armed man to hold up; get him HIT and aim at him. The [GRIT] line then contains adrenaline +35 ... adrenaline fade xN (N under 1 later in the fight). 75 s after Enter the row reads Hostage.log. INFO = he was not on adrenaline (no hit) when you aimed: the fade text only prints while adrenaline runs."
		},
		new Spec
		{
			RowId = "lim7",
			Patch = "Hostage 0.6.122",
			Label = "Limit 7: armed coward v 10",
			TypeName = "HostageMod.AssessCore",
			SwitchField = "ArmedOutnumbered",
			Section = "[Assess] ArmedOutnumbered",
			LogFile = "Hostage.log",
			MinVersion = "0.6.122.0",
			Must = "[ASSESS] ped=",
			RecentSec = 150,
			Step = "hrows:gate:lim7+hrows:force:coward+hrows:count:go+ridersquad:10+gunman:18",
			WaitSec = 40,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[2] { "[ASSESS] ped=", "ARMED" },
			Extract = "(ARMED and badly outnumbered: he \\d+ v \\d+ yours|ARMED, surrounded: he \\d+ v \\d+ yours|no room to step back|looks for cover \\(15 m|no cover took hold - steps back|\\((?:took cover|stepped back|paused)[;)]|GAVE UP to crew ped=\\d+|weighted choice [A-Z]+(?: but no crew man in range: runs instead)?: (?:fights on|runs \\d+ s))",
			Do = " Press Enter twice. TEN of your test riders (they count for this row: the row switches the Hostage test hook that lets TestBench riders count in the odds) stand around and ONE ARMED enemy comes at you from 18 m, his personality forced to COWARD. EXPECTED (Mike's rule): he is badly outnumbered (he 1 v 10 yours, at least 3 to 1), so he does not freeze or fire on: he steps back and looks for cover within 15 m, else backs 3.5 m away, then ONE weighted choice - FLEE, or GIVE UP to a crew man (weapon dropped), a coward NEVER fights at 1 v 10 (a fights-on line for him would be a BUG). If a rider or you stand within 6 m of him he has no room to step back and the choice comes at once. He is skipped when held / down / surrendered / hit. The row prints the GRID of what happened (took cover / stepped back / fled / gave up / fights on) from [ASSESS] lines in Hostage.log, 40 s after Enter; 90 s after Enter the test settings are put back. GRIT / ADRENALINE: this row does NOT hold him up, so no [GRIT] line is written for him unless YOU aim at him (hold-up): then the [GRIT] line shows adrenaline and 'numbers 1 v 10' (the odds are the same count as [UNARMED-BEH]); the fade itself is the lim6 table test. INFO = no [ASSESS] line: he was hit, held, or a rider/you stood within 6 m and he was not badly outnumbered by the count - move away and press Enter again. UNPROVEN until played in game."
		},
		new Spec
		{
			RowId = "lim8",
			Patch = "Hostage 0.6.122",
			Label = "Limit 8: armed stubborn v 10",
			TypeName = "HostageMod.AssessCore",
			SwitchField = "ArmedOutnumbered",
			Section = "[Assess] ArmedOutnumbered",
			LogFile = "Hostage.log",
			MinVersion = "0.6.122.0",
			Must = "[ASSESS] ped=",
			RecentSec = 150,
			Step = "hrows:gate:lim8+hrows:force:stubborn+hrows:count:go+ridersquad:10+gunman:18",
			WaitSec = 40,
			Tail = "after:90:hrows:clear:go",
			Markers = new string[2] { "[ASSESS] ped=", "ARMED" },
			Extract = "(ARMED and badly outnumbered: he \\d+ v \\d+ yours|ARMED, surrounded: he \\d+ v \\d+ yours|no room to step back|looks for cover \\(15 m|no cover took hold - steps back|\\((?:took cover|stepped back|paused)[;)]|GAVE UP to crew ped=\\d+|weighted choice [A-Z]+(?: but no crew man in range: runs instead)?: (?:fights on|runs \\d+ s))",
			Do = " Press Enter twice. TEN of your test riders (they count for this row: the row switches the Hostage test hook that lets TestBench riders count in the odds) stand around and ONE ARMED enemy comes at you from 18 m, his personality forced to STUBBORN. EXPECTED (Mike's rule): he is badly outnumbered (he 1 v 10 yours, at least 3 to 1), so he does not freeze or fire on: he steps back and looks for cover within 15 m, else backs 3.5 m away, then ONE weighted choice - FLEE, or GIVE UP to a crew man (weapon dropped), a stubborn man may still fight on (STAY or CHARGE) - that is allowed, but he must have stepped back first and the weights must show it. If a rider or you stand within 6 m of him he has no room to step back and the choice comes at once. He is skipped when held / down / surrendered / hit. The row prints the GRID of what happened (took cover / stepped back / fled / gave up / fights on) from [ASSESS] lines in Hostage.log, 40 s after Enter; 90 s after Enter the test settings are put back. GRIT / ADRENALINE: this row does NOT hold him up, so no [GRIT] line is written for him unless YOU aim at him (hold-up): then the [GRIT] line shows adrenaline and 'numbers 1 v 10' (the odds are the same count as [UNARMED-BEH]); the fade itself is the lim6 table test. INFO = no [ASSESS] line: he was hit, held, or a rider/you stood within 6 m and he was not badly outnumbered by the count - move away and press Enter again. UNPROVEN until played in game."
		},
		new Spec
		{
			RowId = "hostage30",
			Patch = "Hostage 0.6.123",
			Label = "STRESS: 30 tied hostages at once",
			TypeName = "HostageMod.MaxHostagesRules",
			SwitchField = "RaiseCeiling",
			Section = "[Hostage] RaiseCeiling",
			LogFile = "Hostage.log",
			MinVersion = "0.6.123.0",
			Must = "[CAP] active hostages",
			RecentSec = 240,
			Step = "hrows:gate:hostage30+h30:30",
			WaitSec = 100,
			Tail = "after:160:h30:clean",
			Markers = new string[1] { "[CAP] active hostages up to" },
			Extract = "(\\[CAP\\] active hostages up to \\d+ of \\d+ \\(band >= \\d+\\): Hostage tick avg [0-9.]+ ms, worst [0-9.]+ ms)",
			Do = "*** STRESS TEST - do not run it in a mission, a fight or a busy town. *** Press Enter twice. 30 town men are spawned in batches of 5 (6 s apart, about 36 s) and every one is tied to your Hostage by Hostage's own capture command, to see what the raised cap (Hostage 0.6.123: default 24, ceiling 40; set [Hostage] MaxHostages=30 or more to reach 30) does to the frame time. With the default 24 the last six are refused - that is expected and is reported. 100 s after Enter the row reads Hostage.log and prints the [CAP] line(s): active hostages, the cap, Hostage tick avg / worst ms. TestBench.log gets [HOSTAGE30] with: how many spawned, how many Hostage really holds, how many were not tied (refused over the cap) and the world ped count. 160 s after Enter the men are released through Hostage and sent away. UNPROVEN: the game's own ped limit (fewer spawn than asked = the engine said no; the report says so), the frame cost on this PC, and that tying 30 men in a row does not drop any. INFO = fewer than 12 hostages were active, so no [CAP] line exists."
		},
		new Spec
		{
			RowId = "subdueprobe",
			Patch = "Outfit 0.7.382",
			Label = "Subdue probe (read only)",
			TypeName = "OutfitMod.Subdue",
			SwitchField = "Enabled",
			Section = "[Posse] SubdueAttackers",
			LogFile = "Outfit.log",
			MinVersion = "0.7.382.0",
			Must = "[SUBDUEPROBE-TEST]",
			RecentSec = 150,
			Step = "ohook:subdueprobe:go",
			WaitSec = 4,
			Markers = new string[1] { "[SUBDUEPROBE-TEST] PASS" },
			Fails = new string[1] { "[SUBDUEPROBE-TEST] FAIL" },
			Do = "Press Enter twice. READ ONLY: nothing spawns and nothing is written. Stand within 30 m of any man who is not in your gang (a man who is fighting you gives the interesting answer). Outfit takes the nearest one, reads exactly what the real Subdue rule reads (weapon in hand, fighting you, hit you / in melee, distance, body hands-off reason, already given up, blow budget, hostage room) and prints one [SUBDUEPROBE-TEST] line with the verdict: 'a beating WOULD start' or 'no beating: <reason>'. PASS = the probe ran and printed a verdict (it does not mean a beating happens). INFO = nobody within 30 m, or the Subdue switch is off. 4 s after Enter the row reads Outfit.log."
		},
		new Spec
		{
			RowId = "subdue",
			Patch = "Outfit 0.7.382",
			Label = "Crew fists vs an unarmed attacker",
			TypeName = "OutfitMod.Subdue",
			SwitchField = "Enabled",
			Section = "[Posse] SubdueAttackers",
			LogFile = "TestBench.log",
			MinVersion = "0.7.382.0",
			Must = "[SUBDUE-TEST]",
			RecentSec = 75,
			Step = "sd:go",
			WaitSec = 60,
			Markers = new string[1] { "[SUBDUE-TEST] PASS" },
			Fails = new string[1] { "[SUBDUE-TEST] FAIL" },
			Do = "Press Enter twice. ONE test rider with a gun joins your gang and ONE unarmed man comes at you with his fists. Do NOT shoot him, do NOT tie him, do NOT hold him up: let the crew man deal with him. For 52 s TestBench only WATCHES and writes one [SUBDUE-TEST] line to TestBench.log: whether Outfit started the fist beating (from the [SUBDUE] lines in Outfit.log), his fist-hit count (health drops while your rider's hand is empty), the end reason (hands up / hogtied / blow budget / time up / he drew / ...), whether he was TIED before he gave up (needs: tied during the beating with no hands-up first = FAIL), and whether he lost health after he gave up with your rider next to him (punched or shot a man who surrendered = FAIL). A rider whose gun is in hand for 1.5 s while beating an unarmed man is also FAIL. PASS = the beating started AND ended in the window with no violation. INFO = it did not start (he did not attack, the rider shot him first, hold fire / fists-only / hostage room, no free rider) - the line says why - or it was still running. On Outfit older than 0.7.382 (or SubdueAttackers=false) it says INFO and spawns nothing. UNPROVEN: whether the rider throws real punches, whether the man gives up in 52 s, and that bleeding is told apart from a punch after he gave up. 60 s after Enter the row reads TestBench.log."
		},
		new Spec
		{
			RowId = "gw2chest",
			Patch = "Outfit 0.7.383",
			Label = "GangWar2 tribute chest bus ($1 test)",
			TypeName = "OutfitMod.Gw2Hooks",
			SwitchField = "AddCampCash",
			Section = "[GangWar2Hooks] AddCampCash",
			LogFile = "Outfit.log",
			MinVersion = "0.7.383.0",
			Must = "[GW2CHEST-TEST]",
			RecentSec = 150,
			Step = "ohook:gw2chest:go",
			WaitSec = 4,
			Markers = new string[1] { "[GW2CHEST-TEST] PASS" },
			Fails = new string[1] { "[GW2CHEST-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Outfit calls its OWN published bus OutfitMod.v1.AddCampCash (the one GangWar2 uses for tribute) with $1.00, checks the camp chest went up by exactly $1.00, checks that offers of 0, -$5 and over $10,000 are refused, then puts the $1.00 back (TakeCampCash + a -$1.00 books line). The camp chest ends exactly where it began. PASS = all three checks held. FAIL = a wrong amount or a refused good offer (the line says which). INFO = Outfit older than 0.7.383, [GangWar2Hooks] AddCampCash=false, or [Gang] CampCashBus=false. 4 s after Enter the row reads Outfit.log. UNPROVEN: that a real GangWar2 war pays through it (needs GangWar2 installed)."
		},
		new Spec
		{
			RowId = "gw2notask",
			Patch = "Outfit 0.7.383",
			Label = "No re-task in assault (1 rider)",
			TypeName = "OutfitMod.Gw2Hooks",
			SwitchField = "NoRetask",
			Section = "[GangWar2Hooks] NoRetask",
			LogFile = "Outfit.log",
			MinVersion = "0.7.383.0",
			Must = "[GW2NOTASK-TEST]",
			RecentSec = 150,
			Step = "ridersquad:1+after:6:ohook:gw2notask:start+after:20:ohook:gw2notask:judge",
			WaitSec = 24,
			Markers = new string[1] { "[GW2NOTASK-TEST] PASS" },
			Fails = new string[1] { "[GW2NOTASK-TEST] FAIL" },
			Do = "Press Enter twice. ONE test rider joins your gang. At 6 s Outfit pretends GangWar2 reported that rider as 'assaulting' for 8 s and at 20 s judges: PASS = Outfit's follow/post loop skipped him at least once during the 8 s and let him go again afterwards. It tasks nobody and writes nothing to the rider; walk about so he would normally be re-tasked to follow you. 24 s after Enter the row reads Outfit.log. INFO = no rider in the posse, Outfit older than 0.7.383, or [GangWar2Hooks] NoRetask=false. UNPROVEN: a REAL GangWar2 assault (needs GangWar2 installed; this row only proves Outfit's side: the guard reads the bus and skips)."
		},
		new Spec
		{
			RowId = "gw2probe",
			Patch = "GangWar2 2.0.0",
			Label = "GangWar2 hooks probe (read only)",
			TypeName = "GangWar2.Core.W2Hooks",
			SwitchField = "NoRetask",
			Section = "[Assault] NoRetask",
			LogFile = "GangWar2.log",
			MinVersion = "2.0.0.0",
			Must = "[GW2-TEST]",
			RecentSec = 150,
			Step = "gw2:probe",
			WaitSec = 4,
			Markers = new string[1] { "[GW2-TEST] PASS" },
			Fails = new string[1] { "[GW2-TEST] FAIL" },
			Do = "Press Enter twice. READ ONLY: nothing spawns, nothing is paid, nobody is tasked. TestBench asks GangWar2's own test hook for a probe; GangWar2 writes one [GW2-TEST] line to GangWar2.log: whether its IsAssaulting bus answers (false for unknown men and for you while no assault runs), the two switches, whether Outfit's AddCampCash bus is present, and where the next tribute payment would go (camp chest / your wallet / owed). PASS = the bus answers correctly. INFO = GangWar2 is not installed. 4 s after Enter the row reads GangWar2.log. The real war test is GangWar2's own TEST-IN-GAME list."
		},
		new Spec
		{
			RowId = "chronicle",
			Patch = "Outfit 0.7.384",
			Label = "Chronicle F2 tab + feed",
			TypeName = "OutfitMod.ChronTab07384",
			SwitchField = "Tab",
			Section = "[Chronicle] Tab",
			LogFile = "Outfit.log",
			MinVersion = "0.7.384.0",
			Must = "[CHRONICLE-TEST]",
			RecentSec = 150,
			Step = "ohook:chronicle:go+after:5:ohook:chronicle:judge",
			WaitSec = 9,
			Markers = new string[1] { "[CHRONICLE-TEST] PASS" },
			Fails = new string[1] { "[CHRONICLE-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Outfit checks that the F2 'Chronicle' tab is in its section list, builds the tab rows without an error, asks Chronicle.dll for its journal (count + the latest lines) and checks every returned line reads back, then hands ONE tagged TEST line to the Chronicle through Outfit's own feed. 5 s later it checks the TEST line arrived and asks Chronicle to remove it again (your real journal lines are untouched). PASS = tab listed, rows built, lines parse, the test line arrived. INFO = Chronicle.dll is not installed or switched off, Outfit older than 0.7.384, or [Chronicle] Tab=false. 9 s after Enter the row reads Outfit.log. Then open F2 and go to the last tabs (Right arrow) to SEE the Chronicle tab. UNPROVEN: that real events (a tie, a wound, a war) write the lines you expect - play them."
		},
		new Spec
		{
			RowId = "chronself",
			Patch = "Chronicle 0.1.0",
			Label = "Self-test (journal rules)",
			TypeName = "Chronicle.Core.ChronState",
			SwitchField = "Enabled",
			Section = "[Chronicle] Enabled",
			LogFile = "Chronicle.log",
			MinVersion = "0.1.0.0",
			Must = "selftest",
			RecentSec = 150,
			Step = "chron:selftest",
			WaitSec = 4,
			Markers = new string[1] { "[CHRON-TEST] PASS" },
			Fails = new string[1] { "[CHRON-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Chronicle adds ONE tagged TEST line through its real intake rules, checks it is returned by its bus, checks that sending the same line again is dropped (dedupe), checks an in-memory save round-trip (write the journal to its save text and read it back), then removes its TEST line again. PASS = all four held. FAIL = one did not (the line says which). INFO = Chronicle.dll is not installed or switched off, the game clock is not readable yet, or the intake was at its rate limit. 4 s after Enter the row reads Chronicle.log. UNPROVEN: the real file write on disk (it is written about every 20 s while something new happened: look for Chronicle.save.json next to the dll)."
		},
		new Spec
		{
			RowId = "chronhostage",
			Patch = "Chronicle 0.1.0",
			Label = "Hostage line (spawns a captive)",
			TypeName = "Chronicle.Core.ChronState",
			SwitchField = "Enabled",
			Section = "[Chronicle] Enabled",
			LogFile = "Chronicle.log",
			MinVersion = "0.1.0.0",
			Must = "hostagecheck",
			RecentSec = 150,
			Step = "captive+after:8:chron:hostagecheck",
			WaitSec = 12,
			Markers = new string[1] { "[CHRON-TEST] PASS" },
			Fails = new string[1] { "[CHRON-TEST] FAIL" },
			Do = "Press Enter twice. TestBench spawns its usual tied captive (the existing 'captive' step). 8 s later Chronicle is asked, read-only, whether a HOSTAGE line was written in the last 90 s. PASS = yes (the Hostage event reached the journal; open F2 > Chronicle to read it). INFO = no line: the spawned captive may not go through Hostage's event bus, or Hostage is not installed - that is not a failure, tie a man yourself and look at F2 > Chronicle. 12 s after Enter the row reads Chronicle.log. UNPROVEN until you tie a man by hand."
		},
		new Spec
		{
			RowId = "chronnew",
			Patch = "Chronicle 0.1.1",
			Label = "New events self-test",
			TypeName = "Chronicle.Core.ChronState",
			SwitchField = "Enabled",
			Section = "[Chronicle] Enabled",
			LogFile = "Chronicle.log",
			MinVersion = "0.1.1.0",
			Must = "newtest",
			RecentSec = 150,
			Step = "chron:newtest",
			WaitSec = 4,
			Markers = new string[1] { "[CHRON-TEST] PASS" },
			Fails = new string[1] { "[CHRON-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns, nobody is hurt or tied. Chronicle feeds sample GangWar2.log lines (assault started / won, tribute into the chest, ground given up) through its real reader and checks the sentences, checks the four Hostage release details (api, lost from sight, hogtie failed / ended, freed when you died), checks a burst of three unnamed stranger deaths becomes ONE line ('3 men were killed in the fighting'), adds the sentences as TEST lines, reads them back and removes them again. PASS = all held. INFO = Chronicle older than 0.1.1 or switched off, clock not readable, or intake at its rate limit. 4 s after Enter the row reads Chronicle.log (the line also says whether GangWar2.log was found and which new sources are on). UNPROVEN: that real fights and a real GangWar2 war produce these lines in game - play them and read F2 > Chronicle."
		},
		new Spec
		{
			RowId = "distlife",
			Patch = "DistrictLife 0.1.0",
			Label = "Demo: people under the cap",
			TypeName = "DistrictLife.Core.DlState",
			SwitchField = "Enabled",
			Section = "[DistrictLife] Enabled",
			LogFile = "DistrictLife.log",
			MinVersion = "0.1.0.0",
			Must = "cap held, nobody",
			RecentSec = 150,
			Step = "dlife:force+after:16:dlife:judge",
			WaitSec = 19,
			Tail = "dlife:clear",
			Markers = new string[1] { "[DLIFE-TEST] PASS" },
			Fails = new string[1] { "[DLIFE-TEST] FAIL" },
			Do = "Press Enter twice, stand somewhere open with the game running at your normal fps. Nothing is tied, hurt or paid. DistrictLife acts as if you stood in a calm town of yours: for 16 s it spawns lookouts, a campfire with men, townsfolk and a mother with a child, one per second at most, 35 m or more from you and out of sight, never above its cap (12). You may see them walking or standing at the edge of view. At 16 s it checks the cap held and nobody appeared closer than 35 m, then removes everyone again (a second line says the cleanup left 0). PASS = cap held and nobody too close. INFO = nobody spawned (the fps guard needs 63+ fps for 5 s first, or no walkable spot was found: the line says which). FAIL = the cap was exceeded or someone appeared too close. 19 s after Enter the row reads DistrictLife.log. UNPROVEN: that the models, scenarios and the campfire look right in game - look at them."
		},
		new Spec
		{
			RowId = "distlifecap",
			Patch = "DistrictLife 0.1.0",
			Label = "Demo: cap forced to 3",
			TypeName = "DistrictLife.Core.DlState",
			SwitchField = "Enabled",
			Section = "[DistrictLife] Enabled",
			LogFile = "DistrictLife.log",
			MinVersion = "0.1.0.0",
			Must = "forced 3",
			RecentSec = 150,
			Step = "dlife:capforce+after:16:dlife:judge",
			WaitSec = 19,
			Tail = "dlife:clear",
			Markers = new string[1] { "[DLIFE-TEST] PASS" },
			Fails = new string[1] { "[DLIFE-TEST] FAIL" },
			Do = "Press Enter twice. Same demo as the 'Demo: people under the cap' row but the cap is forced down to 3 for the test (the ini value is not touched). At 16 s it checks the peak number of people never went above 3, then removes everyone. PASS = peak at most 3. FAIL = more than 3 were ever out at once. INFO = nobody spawned (fps guard or no spot). 19 s after Enter the row reads DistrictLife.log."
		},
		new Spec
		{
			RowId = "distlifeoff",
			Patch = "DistrictLife 0.1.0",
			Label = "Demo: kill switch off",
			TypeName = "DistrictLife.Core.DlState",
			SwitchField = "Enabled",
			Section = "[DistrictLife] Enabled",
			LogFile = "DistrictLife.log",
			MinVersion = "0.1.0.0",
			Must = "with the switch off",
			RecentSec = 150,
			Step = "dlife:force+after:9:dlife:off+after:16:dlife:judgeoff",
			WaitSec = 19,
			Tail = "dlife:on",
			Markers = new string[1] { "[DLIFE-TEST] PASS" },
			Fails = new string[1] { "[DLIFE-TEST] FAIL" },
			Do = "Press Enter twice. Runs the demo for 9 s so some people are out, then simulates the kill switch ([DistrictLife] Enabled=false): everyone must vanish at once and nobody may spawn for the next 7 s. At 16 s it checks 0 people, 0 props and no new spawns, then the switch is put back. PASS = all held. INFO = nobody had spawned before the switch (fps guard / no spot) - the check still runs. 19 s after Enter the row reads DistrictLife.log. The real ini switch gives the old game exactly: with Enabled=false nothing is hooked at all (restart needed)."
		},
		new Spec
		{
			RowId = "smallentry",
			Patch = "Wounds 0.9.9.53",
			Label = "Small entry wounds (spawns a man)",
			TypeName = "WoundsMod.SmallEntryRules0953",
			SwitchField = "Enabled",
			Section = "[Decals] SmallEntryWounds",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.53",
			Must = "[SMALLENTRY-TEST]",
			RecentSec = 120,
			Step = "smallentry:gate+stranger+after:6:smallentry:paint",
			WaitSec = 14,
			Tail = "after:70:smallentry:clear",
			Markers = new string[1] { "[SMALLENTRY-TEST] PASS" },
			Fails = new string[1] { "[SMALLENTRY-TEST] FAIL" },
			Do = "Press Enter twice. A man stands 4 m in front of you. 6 s later Wounds' own test hook paints ONE pretend chest shot on him through Wounds' real small-entry code (no bullet, no damage, no weapon): a SMALL entry mark on his chest (front), the normal exit hole on his back, and a full-size reference mark (x1.00) on his left thigh to compare against. LOOK at the chest mark: it should be a subtle dot, barely visible, much smaller than the thigh mark. 14 s after Enter the row reads Wounds.log: PASS = the entry mark was wiped and repainted at the ini scale (default 0.20), the first soak mark uses the same scale, and the exit hole scale / name are exactly the old ones (0.90 BulletLarge). FAIL = a step did not run or an error was logged. At 70 s the marks are cleared. INFO = no man within 20 m / HoleMode=Repaint / [Decals] SmallEntryWounds=false (= the 0.9.9.52 look) - press Enter again. Wounds older than 0.9.9.53 = INFO and nothing spawns. Real shots are the real test: shoot a man yourself and compare, and tell me if the entry still looks too big or too small."
		},
		new Spec
		{
			RowId = "lfdrevive",
			Patch = "Wounds 0.9.9.55",
			Label = "Left-for-dead revive (spawns a man)",
			TypeName = "WoundsMod.LfdReviveRules0955",
			SwitchField = "Enabled",
			Section = "[LeftForDead] KillMoveReviveFix",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.55",
			Must = "[LFDREVIVE-TEST]",
			RecentSec = 120,
			Step = "lfdrevive:gate+stranger+after:3:lfdrevive:run",
			WaitSec = 14,
			Tail = "after:70:lfdrevive:clear",
			Markers = new string[1] { "[LFDREVIVE-TEST] PASS" },
			Fails = new string[1] { "[LFDREVIVE-TEST] FAIL" },
			Do = "Press Enter twice. A man stands 4 m in front of you. 3 s later Wounds' own test hook kills him the way a butt-stroke / knife kill that rolled LEFT FOR DEAD is killed (no bullet, no weapon), and Wounds' real revive runs: the game must bring him back and he must lie there UNCONSCIOUS, not dead. LOOK at him about 5 s after Enter: he lies on the ground, is not a corpse; hold H on him: the card must NOT say DEAD, it should say unconscious (looks dead) with a faint pulse, and 'Pick up / loot / hogtie' options like any knocked-out man. 14 s after Enter the row reads Wounds.log: PASS = the game has him alive (health above 0), Wounds tracks him alive and left for dead, 2.2 s after the revive. FAIL = the game still reports him dead, or Wounds holds him as dead (the Barrett Gatlin card). He wakes up or dies quietly on Wounds' normal left-for-dead timer (about 1 to 2 minutes). INFO = no man within 20 m / [LeftForDead] KillMoveReviveFix=false (= 0.9.9.54, the revive is skipped). Wounds older than 0.9.9.55 = INFO and nothing spawns."
		},
		new Spec
		{
			RowId = "honorcounts",
			Patch = "Honor 0.1.1",
			Label = "Four counters (spawns 3 men)",
			TypeName = "Honor.Core.CountsRules011",
			SwitchField = "Enabled",
			Section = "[Counts] SplitKillCategories",
			LogFile = "Honor.log",
			MinVersion = "0.1.1.0",
			Must = "[SPLITCOUNTS-TEST]",
			RecentSec = 120,
			Step = "honorcounts:gate+stranger+after:2:stranger+after:4:stranger+after:7:honorcounts:run",
			WaitSec = 16,
			Tail = "after:70:honorcounts:clear",
			Markers = new string[1] { "[SPLITCOUNTS-TEST] PASS" },
			Fails = new string[1] { "[SPLITCOUNTS-TEST] FAIL" },
			Do = "Press Enter twice. Three men appear in front of you (one every 2-3 s). 7 s after Enter Honor's own test hook runs the four events through Honor's real counting code on them: man 1 = three hit signals (must count ONE hit) then a knock-out (ONE subdued); man 2 = two 'captured' events (ONE hostage); man 3 = killed (health 0 on that test man only; ONE killed, not credited to crew). Honor.log gets [COUNT] HIT / SUBDUED / HOSTAGE / KILLED lines and [SPLITCOUNTS-TEST] PASS or FAIL with the four numbers. Run it away from crowds: it acts on the 3 nearest free men within 12 m. This row proves the counting rules, not that a real punch / real knock-out / real shot is detected - that needs you to play it (punch a man, knock him out, hogtie one, kill one) and read the [COUNT] lines."
		},
		new Spec
		{
			RowId = "dlbelly",
			Patch = "Wounds 0.9.9.58",
			Label = "Belly+thigh, plain man",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=belly variant=plain",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:belly:plain",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS belly/plain" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL belly/plain" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at belly, then 0.8 s later his LEFT THIGH of the nearest man within 20 m: a plain man (released from every script). Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. He must GO DOWN and STAY ALIVE: Wounds decides, the game kill is undone. 3.5 s after the last bullet the row judges: PASS = alive and down. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlmission",
			Patch = "Wounds 0.9.9.58",
			Label = "Belly+thigh, mission man",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=belly variant=mission",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:belly:mission",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS belly/mission" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL belly/mission" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at belly, then 0.8 s later his LEFT THIGH of the nearest man within 20 m: a man the spawner flagged as a mission entity. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. He must GO DOWN and STAY ALIVE: Wounds decides, the game kill is undone. 3.5 s after the last bullet the row judges: PASS = alive and down. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlgang",
			Patch = "Wounds 0.9.9.58",
			Label = "Belly+thigh, gang man",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=belly variant=gang",
			RecentSec = 120,
			Step = "dlethal:gate+ob:postpair:laramie+after:5:dlethal:run:belly:gang",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS belly/gang" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL belly/gang" },
			Do = "Press Enter twice. Outfit posts two Laramie men in the street (do it in a town); 5 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at belly, then 0.8 s later his LEFT THIGH of the nearest man within 20 m: an Outfit posted gang man (Laramie, posted in the street by Outfit; stand in a town). Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. He must GO DOWN and STAY ALIVE: Wounds decides, the game kill is undone. 3.5 s after the last bullet the row judges: PASS = alive and down. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlunpinned",
			Patch = "Wounds 0.9.9.58",
			Label = "Belly+thigh, 75 hp man",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=belly variant=unpinned",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:belly:unpinned",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS belly/unpinned" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL belly/unpinned" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at belly, then 0.8 s later his LEFT THIGH of the nearest man within 20 m: a man whose Wounds health pin is released and whose health is set to 75, the 9 Dec 20:53 state, so the GAME can kill him. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. He must GO DOWN and STAY ALIVE: Wounds decides, the game kill is undone. 3.5 s after the last bullet the row judges: PASS = alive and down. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlbrain",
			Patch = "Wounds 0.9.9.58",
			Label = "Brain = instant death",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=brain variant=plain",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:brain:plain",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS brain/plain" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL brain/plain" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at the brain centre of the nearest man within 20 m: a plain man. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. The ONLY instant death: PASS = he is dead. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dljaw",
			Patch = "Wounds 0.9.9.58",
			Label = "Jaw = not instant",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=jaw variant=plain",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:jaw:plain",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS jaw/plain" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL jaw/plain" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at the jaw (head, off the brain) of the nearest man within 20 m: a plain man. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. A head hit that misses the brain must not kill at once: PASS = alive. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlheart",
			Patch = "Wounds 0.9.9.58",
			Label = "Heart = bleeds out",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=heart variant=plain",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:heart:plain",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS heart/plain" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL heart/plain" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at the heart of the nearest man within 20 m: a plain man. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. He drops and bleeds at the real rate, he is NOT dead before he hits the ground: PASS = alive and down 3.5 s later (he may bleed out afterwards: that is the realistic fast bleed). 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "dlspine",
			Patch = "Wounds 0.9.9.58",
			Label = "Spine = down, alive",
			TypeName = "WoundsMod.DelayedLethalRule0958",
			SwitchField = "Enabled",
			Section = "[Guard] DelayedLethalIsNotInstant",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.58",
			Must = "case=spine variant=plain",
			RecentSec = 120,
			Step = "dlethal:gate+stranger+after:3:dlethal:run:spine:plain",
			WaitSec = 14,
			Tail = "after:70:dlethal:clear",
			Markers = new string[1] { "[DELAYEDLETHAL] PASS spine/plain" },
			Fails = new string[1] { "[DELAYEDLETHAL] FAIL spine/plain" },
			Do = "Press Enter twice. A man stands 4 m in front of you; 3 s later Wounds' own test hook fires REAL bullets (owner = you, your held gun or a Cattleman, a test damage parameter of 40 that exists only on these test bullets; no weapon, ammo or price value is changed) at the spine of the nearest man within 20 m: a plain man. Wounds.log gets one [DLFRAME] line per frame and [DELAYEDLETHAL] PASS / FAIL / INFO. Disabled and wriggling, not killed: PASS = alive and down. 14 s after Enter the row reads Wounds.log. INFO = no man within 20 m, the bullet missed its organ (aim off, run again), no hit registered at all (the bullet native or its damage parameter did nothing: unproven), or [Guard] DelayedLethalIsNotInstant=false. Wounds older than 0.9.9.58 = INFO and nothing spawns. Run it away from crowds."
		},
		new Spec
		{
			RowId = "leftfordead",
			Patch = "Nemesis 2.40",
			Label = "LEFT FOR DEAD wording (no spawn)",
			TypeName = "NemesisSystem.P4LeftForDeadRules",
			SwitchField = "Enabled",
			Section = "[History] LeftForDeadWording",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Must = "[XHOOK] NemesisMod leftfordead",
			RecentSec = 150,
			Step = "xhook:NemesisMod:leftfordead",
			WaitSec = 3,
			Markers = new string[1] { "[XHOOK] NemesisMod leftfordead: Nemesis 2.40: PASS" },
			Fails = new string[1] { "[XHOOK] NemesisMod leftfordead: Nemesis 2.40: FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis checks a test cheat-death man (reads LEFT FOR DEAD BY YOU) and a really dead man (keeps KILLED BY YOU). By hand later: open X-ray on a man who cheated death."
		},
		new Spec
		{
			RowId = "identity",
			Patch = "Nemesis 2.43",
			Label = "One man, one identity (no spawn)",
			TypeName = "NemesisSystem.P4IdentityRules",
			SwitchField = "Enabled",
			Section = "[NameCards] OneIdentity",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Must = "[XHOOK] NemesisMod identity",
			RecentSec = 150,
			Step = "xhook:NemesisMod:identity",
			WaitSec = 3,
			Markers = new string[1] { "[XHOOK] NemesisMod identity: Nemesis 2.43: PASS" },
			Fails = new string[1] { "[XHOOK] NemesisMod identity: Nemesis 2.43: FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis runs test data through the real sweep: one record on two men keeps only the nearer man, and a record man loses his old stranger name. By hand later: walk round Valentine, no man should ever carry two name tags (the Royal Fisk / Zenas Finch double)."
		},
		new Spec
		{
			RowId = "witnesstension",
			Patch = "Nemesis 2.44",
			Label = "Gang anger only if seen (no spawn)",
			TypeName = "NemesisSystem.P4WitnessTensionRules",
			SwitchField = "Enabled",
			Section = "[World] WitnessOnlyTension",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Must = "[XHOOK] NemesisMod witnesstension",
			RecentSec = 150,
			Step = "xhook:NemesisMod:witnesstension",
			WaitSec = 3,
			Markers = new string[1] { "[XHOOK] NemesisMod witnesstension: Nemesis 2.44: PASS" },
			Fails = new string[1] { "[XHOOK] NemesisMod witnesstension: Nemesis 2.44: FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. Nemesis checks its rules and counts who can see you right now. By hand later: kill a gang man with nobody around - the log reads [WITNESSTENSION] nobody saw it and the gang gets no angrier; do it in front of people and it does."
		},
		new Spec
		{
			RowId = "kocount",
			Patch = "Nemesis 2.42",
			Label = "Knock-outs counted everywhere (no spawn)",
			TypeName = "NemesisSystem.P4KoRules",
			SwitchField = "Enabled",
			Section = "[Counts] KnockOutsEverywhere",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Must = "[XHOOK] NemesisMod kocount",
			RecentSec = 150,
			Step = "xhook:NemesisMod:kocount",
			WaitSec = 3,
			Markers = new string[1] { "[XHOOK] NemesisMod kocount: Nemesis 2.42: PASS" },
			Fails = new string[1] { "[XHOOK] NemesisMod kocount: Nemesis 2.42: FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis counts a test knock-out once (two sweeps) and skips one the world path already counted. By hand later: punch a man out cold in town, X-ray shows KO'D 1. Nothing shows on screen."
		},
		new Spec
		{
			RowId = "woundfilter",
			Patch = "Honor 0.1.2",
			Label = "Wounds events count as yours (1 man)",
			TypeName = "Honor.Core.WoundFilter",
			SwitchField = "Enabled",
			Section = "[Honor] WoundEventFix",
			LogFile = "TestBench.log",
			MinVersion = "0.1.2.0",
			SwitchOptional = true,
			Must = "[XHOOK] Honor woundfilter",
			RecentSec = 150,
			Step = "stranger+after:3:xhook:Honor:woundfilter",
			WaitSec = 6,
			Markers = new string[1] { "[XHOOK] Honor woundfilter: PASS" },
			Fails = new string[1] { "[XHOOK] Honor woundfilter: FAIL" },
			Do = "Press Enter twice. A man stands in front of you; Honor sends a Wounds 'wounded' and 'died' event for him through its real filter. You have not hurt him, so PASS = 0/2 accepted. Then shoot him in the leg and press Enter again: PASS = 2/2. Nothing on screen; Honor.log only."
		},
		new Spec
		{
			RowId = "scoretoast",
			Patch = "Outfit 0.7.386",
			Label = "No kill count on toast (no spawn)",
			TypeName = "OutfitMod.KillToast07386",
			SwitchField = "Enabled",
			Section = "[Notify] ScoreToasts",
			LogFile = "Outfit.log",
			MinVersion = "0.7.386.0",
			SwitchOptional = true,
			Must = "[SCORETOAST",
			RecentSec = 150,
			Step = "ohook:scoretoast:go",
			WaitSec = 4,
			Markers = new string[2] { "[SCORETOAST-TEST] PASS", "[SCORETOAST] trimmed: " },
			Fails = new string[1] { "[SCORETOAST-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Outfit builds one test heads-up card with 'you killed 163 of theirs' and checks the count is cut before it is drawn; the warning itself stays."
		},
		new Spec
		{
			RowId = "witnessonly",
			Patch = "Outfit 0.7.387",
			Label = "Unseen = no world effect",
			TypeName = "OutfitMod.WitnessOnly07387",
			SwitchField = "Enabled",
			Section = "[World] WitnessOnlyImpact",
			LogFile = "Outfit.log",
			MinVersion = "0.7.387.0",
			SwitchOptional = true,
			Must = "[WITNESSONLY",
			RecentSec = 150,
			Step = "ohook:witnessonly:go",
			WaitSec = 4,
			Markers = new string[1] { "[WITNESSONLY-TEST] PASS" },
			Fails = new string[1] { "[WITNESSONLY-TEST] FAIL" },
			Do = "Press Enter twice, twice in total: (A) alone in the wild - PASS says 0 witnesses, effects SKIPPED; (B) in a town street - PASS says N witnesses, effects APPLY. Nothing spawns or dies."
		},
		new Spec
		{
			RowId = "fatalfirst",
			Patch = "Wounds 0.9.9.61",
			Label = "Killing wound first (no spawn)",
			TypeName = "WoundsMod.FatalFirst",
			SwitchField = "Enabled",
			Section = "[Card] FatalFirst",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.61",
			SwitchOptional = true,
			Must = "[FATALFIRST-TEST]",
			RecentSec = 150,
			Step = "xhook:WoundsMod:fatalfirst:run",
			WaitSec = 3,
			Markers = new string[1] { "[FATALFIRST-TEST] PASS" },
			Fails = new string[1] { "[FATALFIRST-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns (a pretend record in memory). By hand: kill a man with a heart shot after a leg wound, hold H - the first line is the killing wound."
		},
		new Spec
		{
			RowId = "kostatus",
			Patch = "Wounds 0.9.9.62",
			Label = "Standing man never KO (1 man)",
			TypeName = "WoundsMod.KoStatus",
			SwitchField = "Enabled",
			Section = "[Body] KoStatus8NotRunning",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.62",
			SwitchOptional = true,
			Must = "[KOSTATUS-TEST]",
			RecentSec = 150,
			Step = "stranger+after:3:xhook:WoundsMod:kostatus:run",
			WaitSec = 5,
			Markers = new string[1] { "[KOSTATUS-TEST] PASS" },
			Fails = new string[1] { "[KOSTATUS-TEST] FAIL" },
			Do = "Press Enter twice. A man stands in front of you; Wounds reads his body state. PASS = standing, never 'knocked out'."
		},
		new Spec
		{
			RowId = "bleedall",
			Patch = "Wounds 0.9.9.57",
			Label = "Bleeds on non-fatal shot (1 man)",
			TypeName = "WoundsMod.BleedVisual",
			SwitchField = "Enabled",
			Section = "[Blood] BleedVisualAllLocations",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.57",
			SwitchOptional = true,
			Must = "[BLEEDVIS-TEST]",
			RecentSec = 150,
			Step = "stranger+after:3:xhook:WoundsMod:bleedall:run",
			WaitSec = 14,
			Tail = "after:40:xhook:WoundsMod:bleedall:clear",
			Markers = new string[1] { "[BLEEDVIS-TEST] PASS" },
			Fails = new string[1] { "[BLEEDVIS-TEST] FAIL" },
			Do = "Press Enter twice. A man stands in front of you; Wounds' own hook gives him a pretend non-fatal wound and checks the bleed visual starts."
		},
		new Spec
		{
			RowId = "deadneverko",
			Patch = "Wounds 0.9.9.63",
			Label = "Dead reads dead, not KO (1 man)",
			TypeName = "WoundsMod.DeadNeverKo",
			SwitchField = "Enabled",
			Section = "[Card] DeadNeverKo",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.63",
			SwitchOptional = true,
			Must = "[DEADNEVERKO-TEST]",
			RecentSec = 150,
			Step = "stranger+after:3:xhook:WoundsMod:deadneverko:run",
			WaitSec = 8,
			Markers = new string[1] { "[DEADNEVERKO-TEST] PASS" },
			Fails = new string[1] { "[DEADNEVERKO-TEST] FAIL" },
			Do = "Press Enter twice. A man stands in front of you; Wounds' own hook kills him and reads his card. PASS = dead with a cause, never 'unconscious'. By hand: hold H on any corpse."
		},
		new Spec
		{
			RowId = "throatslit",
			Patch = "Wounds 0.9.9.60",
			Label = "Knife takedown = throat cut (1 man)",
			TypeName = "WoundsMod.ThroatSlit",
			SwitchField = "Enabled",
			Section = "[Knife] ThroatSlitFinisher",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.60",
			SwitchOptional = true,
			Must = "[THROATSLIT-TEST]",
			RecentSec = 150,
			Step = "stranger+after:3:xhook:WoundsMod:throatslit:run",
			WaitSec = 5,
			Tail = "after:30:xhook:WoundsMod:throatslit:clear",
			Markers = new string[1] { "[THROATSLIT-TEST] PASS" },
			Fails = new string[1] { "[THROATSLIT-TEST] FAIL" },
			Do = "Press Enter twice. A man stands in front of you; Wounds' own hook records a knife finisher with no impact point. PASS = neck wound, cause throat cut. By hand: knife a knocked-out man, hold H."
		},
		new Spec
		{
			RowId = "deadgundrop",
			Patch = "Wounds 0.9.9.59",
			Label = "Dead man's gun drops (1 armed man)",
			TypeName = "WoundsMod.DeadGunDrop",
			SwitchField = "Enabled",
			Section = "[Loot] DeadGunDrop",
			LogFile = "Wounds.log",
			MinVersion = "0.9.9.59",
			SwitchOptional = true,
			Must = "[DEADGUNDROP-TEST]",
			RecentSec = 150,
			Step = "ob:postpair:laramie+after:4:xhook:WoundsMod:deadgundrop:run",
			WaitSec = 9,
			Markers = new string[1] { "[DEADGUNDROP-TEST] PASS" },
			Fails = new string[1] { "[DEADGUNDROP-TEST] FAIL" },
			Do = "Press Enter twice. An armed Laramie man is posted near you (not hostile); Wounds' own hook kills him and checks his gun lies on the ground as a pickup. By hand: walk to the body, the vanilla pick-up prompt shows and looting still works."
		},
		new Spec
		{
			RowId = "gw2autowar",
			Patch = "GangWar2 2.0.3",
			Label = "Auto-war grudge steps (no spawn)",
			TypeName = "GangWar2.Core.AwProbe",
			SwitchField = "Enabled",
			Section = "[War] AutoWar / CampEscalation",
			LogFile = "GangWar2.log",
			MinVersion = "2.0.3.0",
			SwitchOptional = true,
			Must = "[GW2-AUTOWAR-TEST]",
			RecentSec = 28,
			Step = "xhook:GangWar2:autowar",
			WaitSec = 3,
			Markers = new string[1] { "[GW2-AUTOWAR-TEST] PASS" },
			Fails = new string[1] { "[GW2-AUTOWAR-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. GangWar2 runs its own grudge rules on a throwaway engine with FAKE input: the score builds, the brink warning is held back while you are alone and shown exactly once when you are not, the grace period runs its full time, then war, then a truce after the quiet days; AutoWar=false counts nothing. Nothing is shown, tasked, paid or saved. PASS line in GangWar2.log [GW2-AUTOWAR-TEST]."
		},
		new Spec
		{
			RowId = "gw2campwar",
			Patch = "GangWar2 2.0.3",
			Label = "Camp-attack jump steps (no spawn)",
			TypeName = "GangWar2.Core.AwProbe",
			SwitchField = "Enabled",
			Section = "[War] AutoWar / CampEscalation",
			LogFile = "GangWar2.log",
			MinVersion = "2.0.3.0",
			SwitchOptional = true,
			Must = "[GW2-CAMPWAR-TEST]",
			RecentSec = 28,
			Step = "xhook:GangWar2:campwar",
			WaitSec = 3,
			Markers = new string[1] { "[GW2-CAMPWAR-TEST] PASS" },
			Fails = new string[1] { "[GW2-CAMPWAR-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. GangWar2 runs the camp-attack step on fake input: a camp hit from calm adds the big jump and starts no war; a hit on your camp after the warning tips into war at once; a hit while only at the brink still gives the warning first; CampEscalation=false adds nothing. PASS line in GangWar2.log [GW2-CAMPWAR-TEST]."
		},
		new Spec
		{
			RowId = "gw2warflag",
			Patch = "GangWar2 2.0.3",
			Label = "War flag reaches the bus (no spawn)",
			TypeName = "GangWar2.Core.AwProbe",
			SwitchField = "Enabled",
			Section = "[War] AutoWar / CampEscalation",
			LogFile = "GangWar2.log",
			MinVersion = "2.0.3.0",
			SwitchOptional = true,
			Must = "[GW2-WARFLAG-TEST]",
			RecentSec = 28,
			Step = "xhook:GangWar2:warflag",
			WaitSec = 3,
			Markers = new string[1] { "[GW2-WARFLAG-TEST] PASS" },
			Fails = new string[1] { "[GW2-WARFLAG-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. GangWar2 checks the war-state text it publishes and the squad multiplier (war = 1.75x, other gang = 1.0, no war = nothing), then that the live buses GangWar2.v1.WarState / WarSquadMult / Incident / CampAttack are up. PASS line in GangWar2.log [GW2-WARFLAG-TEST]. This only proves GangWar2's side; Nemesis reading it is the separate warlink build."
		},
		new Spec
		{
			RowId = "census",
			Patch = "Outfit 0.7.403",
			Label = "Crowd census, reduction on (no spawn)",
			TypeName = "OutfitMod.Crowd07398",
			SwitchField = "Reduce",
			Section = "[Population] CrowdReduce",
			LogFile = "Outfit.log",
			MinVersion = "0.7.403.0",
			SwitchOptional = true,
			Must = "[CENSUS]",
			RecentSec = 29,
			Step = "xhook:OutfitMod:census:90",
			WaitSec = 4,
			Markers = new string[2] { "[CENSUS] humans within 90 m", "crowd reduction ON in towns" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns, nothing is deleted or moved. Outfit counts every person within 90 m (men, women, children, dead, mission-flagged, yours) and writes one [CENSUS] line to Outfit.log, plus a short subtitle. PASS = the line is written and the crowd reduction is ON (town ambient density x0.8). Run it once standing in a Valentine street and once in the wild: the town should read thinner than before. By hand: the people count in town drops a little, nobody vanishes in front of you. [Population] CrowdReduce=false turns it off."
		},
		new Spec
		{
			RowId = "crewlow",
			Patch = "Nemesis 2.53",
			Label = "Small squad when alone (no spawn)",
			TypeName = "NemesisSystem.P4CrewThreat",
			SwitchField = "Enabled",
			Section = "[CrewThreat] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod crewlow",
			RecentSec = 28,
			Step = "xhook:NemesisMod:crewlow",
			WaitSec = 3,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis runs its squad-size rule 20 times with no crew near you, no witnessed aggression and no war; PASS = the old minimum squad every time (never bigger). [CrewThreat] Enabled=false puts squad sizes back to how they were."
		},
		new Spec
		{
			RowId = "crewhigh",
			Patch = "Nemesis 2.53",
			Label = "Big squad when strong (no spawn)",
			TypeName = "NemesisSystem.P4CrewThreat",
			SwitchField = "Enabled",
			Section = "[CrewThreat] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod crewhigh",
			RecentSec = 28,
			Step = "xhook:NemesisMod:crewhigh",
			WaitSec = 3,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis runs the same rule with 3 crew near you, a town your outfit holds and recent witnessed kills (and the same in a war): PASS = a clearly bigger squad, a war one never smaller, and never above the max of 10 including the leader."
		},
		new Spec
		{
			RowId = "crewlive",
			Patch = "Nemesis 2.53",
			Label = "Squad size from right now (no spawn)",
			TypeName = "NemesisSystem.P4CrewThreat",
			SwitchField = "Enabled",
			Section = "[CrewThreat] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod crewlive",
			RecentSec = 28,
			Step = "xhook:NemesisMod:crewlive",
			WaitSec = 3,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis reads your real surroundings (crew within 40 m, the town you stand in, witnessed aggression in 3 days, the war state) and says what squad size a dispatch would pick right now. Always PASS when it can read; the numbers are the information. Run it near your crew, then alone, and compare."
		},
		new Spec
		{
			RowId = "crewsquad",
			Patch = "Nemesis 2.53",
			Label = "Real call-out squad sized (spawns)",
			TypeName = "NemesisSystem.P4CrewThreat",
			SwitchField = "Enabled",
			Section = "[CrewThreat] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod crewjudge",
			RecentSec = 73,
			Step = "xhook:NemesisMod:crewforce+after:45:xhook:NemesisMod:crewjudge",
			WaitSec = 48,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs 3 of your men within 40 m of you. Nemesis forces ONE real call-out squad; 45 s later it judges the size against the same rule. PASS = squad inside the allowed range with 3+ crew near you; INFO if fewer than 3 were close or the call-out was refused (quiet spell, nemesis already out, menu open). A real hit squad attacks you: be ready. The size is also in nemesis_phase4.log [CREWTHREAT]."
		},
		new Spec
		{
			RowId = "dangerprobe",
			Patch = "Nemesis 2.54",
			Label = "Minimap dot rules (no spawn)",
			TypeName = "NemesisSystem.P4Danger",
			SwitchField = "Enabled",
			Section = "[Danger] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod dangerprobe",
			RecentSec = 28,
			Step = "xhook:NemesisMod:dangerprobe",
			WaitSec = 3,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis checks the red-dot rules on fixed cases: no dot beyond 120 m, a dot inside it, none for a man already fighting you or already carrying a blip, the dot goes when he dies, is 40 m beyond the radius or starts fighting you. [Danger] Enabled=false = no dots."
		},
		new Spec
		{
			RowId = "dangersquad",
			Patch = "Nemesis 2.54",
			Label = "Red dots on approaching squad (spawns)",
			TypeName = "NemesisSystem.P4Danger",
			SwitchField = "Enabled",
			Section = "[Danger] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod dangerjudge",
			RecentSec = 103,
			Step = "xhook:NemesisMod:dangerforce+after:75:xhook:NemesisMod:dangerjudge",
			WaitSec = 78,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice, then stand still out of sight and watch the minimap. Nemesis forces ONE real call-out squad that spawns 100-200 m away and walks over; red dots should come on for every man when the first is 120 m from you. 75 s later the row judges: PASS = dots came on at about the radius; INFO if the squad appeared inside 120 m (not an approach test) or has not arrived yet - use the next row to re-read. Do NOT press Enter on this row twice in a row: it would reset the baseline. Unproven in game: how the dot looks and whether the minimap reaches 120 m."
		},
		new Spec
		{
			RowId = "dangerjudge",
			Patch = "Nemesis 2.54",
			Label = "Re-read dots verdict (no spawn)",
			TypeName = "NemesisSystem.P4Danger",
			SwitchField = "Enabled",
			Section = "[Danger] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod dangerjudge",
			RecentSec = 28,
			Step = "xhook:NemesisMod:dangerjudge",
			WaitSec = 3,
			Markers = new string[1] { ": PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Re-reads the verdict of the squad row above (use it if that row said INFO because the squad had not arrived). PASS = the dots came on when the first man was about 120 m away."
		},
		new Spec
		{
			RowId = "persistdup",
			Patch = "Hostage 0.6.131",
			Label = "Duplicate cleaner keeps look-alikes",
			TypeName = "HostageMod.PersistCleanCore",
			SwitchField = "DuplicateDelete",
			Section = "[PersistClean] DuplicateDelete",
			LogFile = "Hostage.log",
			MinVersion = "0.6.126.0",
			Must = "[PERSISTDUP-TEST]",
			RecentSec = 41,
			Step = "persistdup:run+after:12:persistdup:judge",
			WaitSec = 16,
			Markers = new string[1] { "[PERSISTDUP-TEST] PASS" },
			Fails = new string[1] { "[PERSISTDUP-TEST] FAIL" },
			Do = "Press Enter twice, then AIM at the man standing to the left of the three (look-alike B) and keep aiming for 12 s. Hostage spawns a test hostage and two same-model look-alikes (they stand for another mod's men) within 3 m, runs its real duplicate cleaner, 12 s later judges and then removes its own 3 test men and test record. PASS = the test hostage and both look-alikes are all kept (nobody wrongly deleted). FAIL = any of them deleted. The result is also valid if you do not aim (it then says you were not aiming at B). [PersistClean] DuplicateDelete=false = the cleaner never deletes a duplicate. Run it away from crowds."
		},
		new Spec
		{
			RowId = "campguard",
			Patch = "Outfit 0.7.399",
			Label = "Caged captive never shot (camp)",
			TypeName = "OutfitMod.CampGuard07399",
			SwitchField = "CampMen",
			Section = "[Posse] CampMenGuard",
			LogFile = "Outfit.log",
			MinVersion = "0.7.399.0",
			SwitchOptional = true,
			Must = "[CAMPGUARD-TEST]",
			RecentSec = 41,
			Step = "xhook:OutfitMod:campguard:run",
			WaitSec = 16,
			Markers = new string[2] { "[CAMPGUARD-TEST] PASS rules", "[CAMPGUARD-TEST] PASS: guard moved him" },
			Fails = new string[1] { "[CAMPGUARD-TEST] FAIL" },
			Do = "Press Enter twice. Part 1 needs nothing: Outfit checks its camp-guard rules with fake values (PASS rules). Part 2 needs you AT your camp with a man in the cage or on the pole and at least one camp man alive: Outfit puts that ONE captive in a temporary hostile group for 12 s, exactly what made the camp men shoot a caged man before. PASS = nobody (camp men or crew) hurt him and the guard moved him to the neutral group; he is then given his own group back and the test stops at once if anyone hurts him. Without a caged man the row stays INFO (rules only). It spawns nothing and touches no gun."
		},
		new Spec
		{
			RowId = "holdstatus",
			Patch = "Outfit 0.7.400",
			Label = "Hold-position fire status (no spawn)",
			TypeName = "OutfitMod.HoldFire07396",
			SwitchField = "Enabled",
			Section = "[Crew] HoldPositionFire",
			LogFile = "Outfit.log",
			MinVersion = "0.7.400.0",
			SwitchOptional = true,
			Must = "[HOLDFIRE-TEST]",
			RecentSec = 28,
			Step = "xhook:OutfitMod:holdfire:status",
			WaitSec = 3,
			Markers = new string[1] { "[HOLDFIRE-TEST] INFO Hold-position fire: on" },
			Fails = new string[1] { "[HOLDFIRE-TEST] FAIL" },
			Do = "Press Enter twice. Nothing spawns. Outfit reports whether hold-position fire is on, the reposition limit (8 m), how many holds and releases it has done and the Execute window. PASS = it reads 'on'. 'OFF' means [Crew] HoldPositionFire=false (the old walk-up)."
		},
		new Spec
		{
			RowId = "holdshoot",
			Patch = "Outfit 0.7.400",
			Label = "Shoot target from where he stands",
			TypeName = "OutfitMod.HoldFire07396",
			SwitchField = "Enabled",
			Section = "[Crew] HoldPositionFire",
			LogFile = "Outfit.log",
			MinVersion = "0.7.400.0",
			SwitchOptional = true,
			Must = "[HOLDFIRE-TEST]",
			RecentSec = 68,
			Step = "xhook:OutfitMod:holdfire:shoot+after:40:xhook:OutfitMod:holdfire:judge",
			WaitSec = 43,
			Tail = "after:60:xhook:OutfitMod:holdfire:clear",
			Markers = new string[1] { "[HOLDFIRE-TEST] PASS" },
			Fails = new string[1] { "[HOLDFIRE-TEST] FAIL" },
			Do = "Press Enter twice. Needs at least one ARMED crewman riding with you. Outfit spawns ONE armed test man 30 m ahead (he stands, does not fight back), 1 s later gives the real Shoot target order on him, and 40 s later judges. PASS = the man is dead AND every crewman stayed within 8 m (+1.5) of where he stood when the order was given, none walked up to the man. FAIL = he walked up or never fired. INFO = no armed rider, or it was still running (run again). The test man is removed after 60 s. Run it away from crowds."
		},
		new Spec
		{
			RowId = "holdexec",
			Patch = "Outfit 0.7.400",
			Label = "Execute order from where he stands",
			TypeName = "OutfitMod.HoldFire07396",
			SwitchField = "Enabled",
			Section = "[Crew] HoldPositionFire",
			LogFile = "Outfit.log",
			MinVersion = "0.7.400.0",
			SwitchOptional = true,
			Must = "[HOLDFIRE-TEST]",
			RecentSec = 68,
			Step = "xhook:OutfitMod:holdfire:exec+after:40:xhook:OutfitMod:holdfire:judge",
			WaitSec = 43,
			Tail = "after:60:xhook:OutfitMod:holdfire:clear",
			Markers = new string[1] { "[HOLDFIRE-TEST] PASS" },
			Fails = new string[1] { "[HOLDFIRE-TEST] FAIL" },
			Do = "Press Enter twice. Needs at least one ARMED crewman riding with you. Outfit spawns ONE cuffed test man 17 m ahead (held, so Execute is offered; he is marked surrendered), 1 s later gives the real Execute order (the one exception to crew never shooting a surrendered man), and 40 s later judges. PASS = he is dead and every crewman stayed within 8 m (+1.5) of where he stood. FAIL = a crewman walked up. INFO = no armed rider or still running. The test man is removed after 60 s."
		},
		new Spec
		{
			RowId = "ratjudge",
			Patch = "Nemesis 2.55",
			Label = "Rat rules (no spawn)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod ratjudge",
			RecentSec = 28,
			Step = "xhook:NemesisMod:ratjudge",
			WaitSec = 3,
			Markers = new string[1] { "ratjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis checks the rat rules: low loyalty turns more easily than high, a sharp man is harder to find than a dim one, a man's tendency is stable, kids are never rats, and the rat pressure on squad size is 2.53's size when off. Also reports how many rats are active (crew / enemy) and the session roll counters. PASS = all rules hold."
		},
		new Spec
		{
			RowId = "spotjudge",
			Patch = "Nemesis 2.55",
			Label = "Guard / intel spotting rules (no spawn)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod spotjudge",
			RecentSec = 28,
			Step = "xhook:NemesisMod:spotjudge",
			WaitSec = 3,
			Markers = new string[1] { "spotjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. Nemesis checks the spotting rules: with no bodyguards near you there are NO map blips, with guards there are; intel on 'who is coming' doubles the spotting range (120 to 240 m); both switches off = 2.54. Then reports right now: guards near, intel yes / no, squad radius, rat blips. PASS = the rules hold."
		},
		new Spec
		{
			RowId = "ratcrew",
			Patch = "Nemesis 2.55",
			Label = "Crew man becomes a rat (1 man)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod rat",
			RecentSec = 30,
			Step = "xhook:NemesisMod:ratcrew+after:2:xhook:NemesisMod:ratjudge",
			WaitSec = 5,
			Tail = "after:30:xhook:NemesisMod:ratclear",
			Markers = new string[2] { " now sells you to the ", "ratjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs one adult in your crew (Outfit YOUR GANG feed). Nemesis makes your first adult crew man an active rat now, selling you to the gang most angry with you; his gang attacks more often and bigger (through the 2.53 sizing). Kids are never picked. PASS = a man was made a rat and the rules still hold. Nothing on screen. It is cleared 30 s later (nemesis_rats.txt only). Look at nemesis_phase4.log [RATS]."
		},
		new Spec
		{
			RowId = "ratroll",
			Patch = "Nemesis 2.55",
			Label = "Rat dice rolls run (1 man)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod rat",
			RecentSec = 32,
			Step = "xhook:NemesisMod:ratcrew+after:2:xhook:NemesisMod:ratroll+after:4:xhook:NemesisMod:ratjudge",
			WaitSec = 7,
			Tail = "after:30:xhook:NemesisMod:ratclear",
			Markers = new string[2] { "one background turn / discovery check ran", "ratjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs one adult in your crew. Nemesis makes a crew rat, then runs ONE background turn check (low loyalty = likely) and one discovery check (high smarts = hard to catch) right now. Every roll goes to nemesis_phase4.log [RATS] only, nothing on screen. PASS = the checks ran and the rules hold. The rat is cleared 30 s later."
		},
		new Spec
		{
			RowId = "ratenemy",
			Patch = "Nemesis 2.55",
			Label = "Enemy gang man is a rat (1 man)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod rat",
			RecentSec = 30,
			Step = "xhook:NemesisMod:ratenemy+after:2:xhook:NemesisMod:ratjudge",
			WaitSec = 5,
			Markers = new string[2] { " now feeds the ", "ratjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs an adult gang man on the Nemesis roster. Nemesis makes the nearest one an active rat feeding a rival gang; he carries their letter. After PASS: hold him up and interrogate him, [Go through his coat for papers] should find it; pay or threaten may flip him. Vanilla loot stays as it is. Use the 'Clear test rats' row afterwards."
		},
		new Spec
		{
			RowId = "ratletter",
			Patch = "Nemesis 2.55",
			Label = "Informant letter shows (1 man)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod rat",
			RecentSec = 30,
			Step = "xhook:NemesisMod:ratenemy+after:2:xhook:NemesisMod:ratletter",
			WaitSec = 5,
			Markers = new string[2] { " now feeds the ", "was asked for" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs an adult gang man on the roster. Nemesis makes one an enemy rat and asks for his informant letter now: it shows now, or when somebody is near you (isolation rule). Log line [RATS] letter. PASS = the letter was asked for. Use the 'Clear test rats' row afterwards."
		},
		new Spec
		{
			RowId = "spotintel",
			Patch = "Nemesis 2.55",
			Label = "Intel widens spotting range",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod spot",
			RecentSec = 30,
			Step = "xhook:NemesisMod:spotintel+after:2:xhook:NemesisMod:spotjudge",
			WaitSec = 5,
			Markers = new string[3] { "you now hold a", "spotjudge: PASS", "intel yes" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Nothing spawns. You are given a 'who is coming for you' letter's worth of intel on the gang of the man out for you (the O'Driscolls if none). PASS = the spotting rules hold and right now the intel reads yes: that gang's squad is spotted from 240 m instead of 120 m, with map blips only when your bodyguards are near. By hand: use the squad row of Nemesis 2.54 after this."
		},
		new Spec
		{
			RowId = "ratintel",
			Patch = "Nemesis 2.55",
			Label = "Known enemy rat can be spotted",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod ",
			RecentSec = 32,
			Step = "xhook:NemesisMod:ratenemy+after:2:xhook:NemesisMod:ratintel+after:4:xhook:NemesisMod:spotjudge",
			WaitSec = 7,
			Markers = new string[2] { "enemy rat(s) marked as known to you", "spotjudge: PASS" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Needs an adult gang man on the roster. Nemesis makes him an enemy rat and marks every active enemy rat as known to you (as if a letter named him). PASS = marked and the spotting rules hold: with bodyguards near him he can get a blip, alone only the log says you would spot him. Use the 'Clear test rats' row afterwards."
		},
		new Spec
		{
			RowId = "ratclear",
			Patch = "Nemesis 2.55",
			Label = "Clear test rats (cleanup)",
			TypeName = "NemesisSystem.P4Rats",
			SwitchField = "Enabled",
			Section = "[Rats] Enabled",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod ratclear",
			RecentSec = 28,
			Step = "xhook:NemesisMod:ratclear",
			WaitSec = 3,
			Markers = new string[1] { "rat list cleared" },
			Fails = new string[1] { ": FAIL" },
			Do = "Press Enter twice. Forgets every rat Nemesis knows in nemesis_rats.txt (test rats AND real ones; the informer flags Nemesis already set stay). Use it after the rat rows. PASS = list cleared."
		},
		new Spec
		{
			RowId = "warlink",
			Patch = "Nemesis 2.56",
			Label = "War link to GangWar2 (no spawn)",
			TypeName = "NemesisSystem.P4WarLink",
			SwitchField = "Enabled",
			Section = "[CrewThreat] WarLinkFix",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod warlink",
			RecentSec = 28,
			Step = "xhook:NemesisMod:warlink",
			WaitSec = 3,
			Markers = new string[1] { "warlink: PASS self-check" },
			Fails = new string[1] { "FAIL self-check" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. Nemesis reports where it reads the GangWar2 war state from (bus or mirror file), the raw WS lines, which gangs it parsed as at war and the squad multiplier for each (war 1.75x), plus a self-check on real GangWar2 lines. PASS = the self-check passes. Gangs at war: none is fine when no gang is at war with you."
		},
		new Spec
		{
			RowId = "crewhandles",
			Patch = "Outfit 0.7.404",
			Label = "Crew list for Nemesis (no spawn)",
			TypeName = "OutfitMod.CrewHandles07404",
			SwitchField = "Enabled",
			Section = "[Bus] CrewHandles",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod crewhandles",
			RecentSec = 28,
			Step = "xhook:OutfitMod:crewhandles",
			WaitSec = 3,
			Markers = new string[1] { " crew published, " },
			Fails = new string[1] { "[CREWHANDLES] TEST FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. Outfit reads back the crew list it publishes (Outfit.v1.CrewHandles) the way Nemesis reads it, and reports how many crew are published and how many of them exist and are alive, with each CH|1|<name>|<ped> line. PASS = the key is up and the list is read. INFO = switched off ([Bus] CrewHandles=false). Stand near your crew to see them listed."
		},
		new Spec
		{
			RowId = "cfbus",
			Patch = "Nemesis 2.58",
			Label = "'Who is coming' feed to Outfit (no spawn)",
			TypeName = "NemesisSystem.P4ComingBus",
			SwitchField = "Enabled",
			Section = "[Bus] ComingForYou",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod cfbus",
			RecentSec = 28,
			Step = "xhook:NemesisMod:cfbus",
			WaitSec = 3,
			Markers = new string[2] { "cfbus: self-check PASS", "Key Nemesis.v1.ComingForYou UP" },
			Fails = new string[1] { "self-check FAIL" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. Nemesis prints the Nemesis.v1.ComingForYou lines exactly as Outfit reads them (CF|1|<gang>|<dist m>|<size>|<source>), whether the key is up, and a fresh rebuild. PASS = the self-check passes and the key is up. '(none - nothing coming)' is fine when nobody is coming; use the end-to-end row to see a line."
		},
		new Spec
		{
			RowId = "cfwarnstatus",
			Patch = "Outfit 0.7.405",
			Label = "Warning status (no spawn)",
			TypeName = "OutfitMod.ComingForYou07405",
			SwitchField = "Enabled",
			Section = "[Warnings] ComingForYou",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod cfwarn: [CFWARN] TEST status",
			RecentSec = 28,
			Step = "xhook:OutfitMod:cfwarn",
			WaitSec = 3,
			Markers = new string[1] { "[CFWARN] TEST status: switch ON" },
			Fails = new string[1] { "wrong type" },
			Do = "Press Enter twice. Nothing spawns and nothing changes. Outfit reports whether the coming-for-you warning is on, whether Nemesis.v1.ComingForYou is up, the last feed lines, the last decision (show-crew, hold-alone, skip-...) and how many warnings were shown or held. PASS = switch ON. 'bus ... up' means Nemesis 2.58 is feeding it."
		},
		new Spec
		{
			RowId = "cfwarnfake",
			Patch = "Outfit 0.7.405",
			Label = "Fake warning: Laramie 120 m, 6 men",
			TypeName = "OutfitMod.ComingForYou07405",
			SwitchField = "Enabled",
			Section = "[Warnings] ComingForYou",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod cfwarn: [CFWARN] TEST fake",
			RecentSec = 28,
			Step = "xhook:OutfitMod:cfwarn:fake:laramie:120:6",
			WaitSec = 3,
			Markers = new string[1] { "-> show-" },
			Fails = new string[0],
			Do = "Stand near a crew man (within about 40 m) BEFORE you press Enter twice. Outfit sends ONE fake 'Laramie gang coming, 120 m, 6 men' line through its real decide-and-show path and says it in words as that crew man (no digits on screen). Nobody is spawned, tasked or blipped, and the 3-minute cooldown is ignored. PASS = the decision is show-crew (or show-camp / show-person). hold-alone means nobody was near you to tell you: get a crew man close and run it again."
		},
		new Spec
		{
			RowId = "crewratblip",
			Patch = "Nemesis 2.57",
			Label = "Known crew rat gets a map blip",
			TypeName = "NemesisSystem.P4CrewRatBlips",
			SwitchField = "Enabled",
			Section = "[Spotting] CrewRatBlips",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] NemesisMod ",
			RecentSec = 32,
			Step = "xhook:NemesisMod:ratcrew+after:2:xhook:NemesisMod:crewratknow+after:4:xhook:NemesisMod:crewratblip",
			WaitSec = 8,
			Markers = new string[1] { "self-check PASS" },
			Fails = new string[1] { "self-check FAIL" },
			Do = "Press Enter twice. Needs one adult in your crew, and another crew man near you. Nemesis makes your first adult crew man a rat (ratcrew), marks him as known to you (crewratknow), then checks the crew-rat blip (crewratblip). Stand near the rat and near ANOTHER crew man, then read the line: PASS = every known crew rat in range with another guard has a blip. INFO = no known crew rat, or none in range with another guard right now. WAIT/FAIL = run crewratblip again in 2 s. Map blips only show when you have bodyguards with you. Use 'Clear test rats' afterwards."
		},
		new Spec
		{
			RowId = "cfe2e",
			Patch = "Nemesis 2.58",
			Label = "End to end: test squad reaches Outfit",
			TypeName = "NemesisSystem.P4ComingBus",
			SwitchField = "Enabled",
			Section = "[Bus] ComingForYou",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			SwitchOptional = true,
			Asm = "NemesisMod",
			Must = "[XHOOK] ",
			RecentSec = 50,
			Step = "xhook:NemesisMod:crewforce+after:20:xhook:NemesisMod:cfbus+after:3:xhook:OutfitMod:cfwarn",
			WaitSec = 27,
			Markers = new string[2] { "|test", "[CFWARN] TEST status: switch ON" },
			Fails = new string[0],
			Do = "WARNING: this row SPAWNS ONE REAL ATTACKING SQUAD (Nemesis test squad, source test). It may be refused if a nemesis is already out for you or Nemesis is in a quiet spell (then INFO). Press Enter twice, stand near a crew man and watch for the spoken warning. 20 s later Nemesis prints its ComingForYou lines and 3 s later Outfit reports its warning status. PASS = a CF|1|...|test line is published and Outfit's warning is ON. Look at 'last feed lines' and 'last decision' in the Outfit part to see that Outfit received it."
		},
		new Spec
		{
			RowId = "calltiersquad",
			Patch = "Outfit 0.7.406",
			Label = "Call squad: dry run",
			TypeName = "OutfitMod.CallTier",
			SwitchField = "Enabled",
			Section = "[Call] ThreeTier",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod calltier",
			RecentSec = 28,
			Step = "xhook:OutfitMod:calltier:squad",
			WaitSec = 3,
			Markers = new string[1] { "TEST dry run OK: Call squad" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns and nobody is called: a DRY RUN. Outfit lists who this tier would pull back to you, who it would call to ride in, and who it would leave out and why (already with you, posted, held captive, recovering, busy, full). PASS = the dry run answered. INFO = no squad yet (Call squad), the switch [Call] ThreeTier is off, or the row is off. Call squad = only the squad picked in the F3 cycle, else your first squad; posted squad men DO come."
		},
		new Spec
		{
			RowId = "calltierall",
			Patch = "Outfit 0.7.406",
			Label = "Call all: dry run",
			TypeName = "OutfitMod.CallTier",
			SwitchField = "Enabled",
			Section = "[Call] ThreeTier",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod calltier",
			RecentSec = 28,
			Step = "xhook:OutfitMod:calltier:all",
			WaitSec = 3,
			Markers = new string[1] { "TEST dry run OK: Call all" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns and nobody is called: a DRY RUN. Outfit lists who this tier would pull back to you, who it would call to ride in, and who it would leave out and why (already with you, posted, held captive, recovering, busy, full). PASS = the dry run answered. INFO = no squad yet (Call squad), the switch [Call] ThreeTier is off, or the row is off. Call all = every available man who is NOT posted."
		},
		new Spec
		{
			RowId = "calltierred",
			Patch = "Outfit 0.7.406",
			Label = "Red alert: dry run",
			TypeName = "OutfitMod.CallTier",
			SwitchField = "Enabled",
			Section = "[Call] ThreeTier",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod calltier",
			RecentSec = 28,
			Step = "xhook:OutfitMod:calltier:red",
			WaitSec = 3,
			Markers = new string[1] { "TEST dry run OK: Red alert" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns and nobody is called: a DRY RUN. Outfit lists who this tier would pull back to you, who it would call to ride in, and who it would leave out and why (already with you, posted, held captive, recovering, busy, full). PASS = the dry run answered. INFO = no squad yet (Call squad), the switch [Call] ThreeTier is off, or the row is off. Red alert = every available man, posted included, plus men riding to a post."
		},
		new Spec
		{
			RowId = "calltierredgo",
			Patch = "Outfit 0.7.406",
			Label = "Red alert: GO (calls)",
			TypeName = "OutfitMod.CallTier",
			SwitchField = "Enabled",
			Section = "[Call] ThreeTier",
			LogFile = "TestBench.log",
			MinVersion = "0.0.0.0",
			Must = "[XHOOK] OutfitMod calltier",
			RecentSec = 28,
			Step = "xhook:OutfitMod:calltier:red:go",
			WaitSec = 3,
			Markers = new string[1] { "TEST go: Red alert called" },
			Fails = new string[0],
			Do = "Press Enter twice. THIS REALLY CALLS: Red alert brings every available man, posted included, plus men riding to a post (held, recovering, busy, dead men never come). PASS = men were called or pulled back. INFO = found nobody (it says why, e.g. all your men are already with you)."
},
		new Spec
		{
			RowId = "hideoutcamp",
			Patch = "Outfit 0.7.446",
			Label = "Lived-in hideout camp (props only)",
			TypeName = "OutfitMod.HideoutLived07446",
			SwitchField = "Enabled",
			Section = "HideoutLivedIn",
			LogFile = "Outfit.log",
			MinVersion = "0.7.446.0",
			Must = "[HIDEOUT07446]",
			RecentSec = 30,
			Step = "xhook:OutfitMod:hideoutscene:go",
			WaitSec = 12,
			Markers = new string[1] { "[HIDEOUT07446] camp dressed" },
			Fails = new string[1] { "[HIDEOUT07446] dress start:" },
			Do = "Press Enter twice, standing on open ground. Outfit lays out the camp a 'Clear the camp' favour now uses, 20 m in front of you: a fire, tents, two bedrolls, firewood, crates, a barrel, a lantern and a whiskey bottle. No men, no guns. PASS = the log says how many props were laid out. Walk round it: nothing floating or sunk, tents facing the fire. Then run 'Remove the test camp'."
		},
		new Spec
		{
			RowId = "hideoutclear",
			Patch = "Outfit 0.7.446",
			Label = "Remove the test camp",
			TypeName = "OutfitMod.HideoutLived07446",
			SwitchField = "Enabled",
			Section = "HideoutLivedIn",
			LogFile = "TestBench.log",
			MinVersion = "0.7.446.0",
			SwitchOptional = true,
			Must = "[XHOOK] OutfitMod hideoutscene",
			RecentSec = 20,
			Step = "xhook:OutfitMod:hideoutscene:clear",
			WaitSec = 2,
			Markers = new string[1] { "test camp removed" },
			Fails = new string[0],
			Do = "Press Enter twice. Removes the test camp from the row above. PASS = it is gone."
		},
		new Spec
		{
			RowId = "messagescene",
			Patch = "Outfit 0.7.447",
			Label = "Message favour scene (props only)",
			TypeName = "OutfitMod.MessageLived07447",
			SwitchField = "Enabled",
			Section = "MessageLivedIn",
			LogFile = "Outfit.log",
			MinVersion = "0.7.447.0",
			Must = "[MESSAGE07447]",
			RecentSec = 30,
			Step = "xhook:OutfitMod:messagescene:go",
			WaitSec = 8,
			Markers = new string[1] { "[HIDEOUT07446] camp dressed" },
			Fails = new string[1] { "[MESSAGE07447] dress start:" },
			Do = "Press Enter twice. 12 m in front of you Outfit lays out where a 'Send X a message' target now hangs out: a barrel with a whiskey bottle (drinking) or a crate with a bottle (dice game). No men. PASS = props laid out. Run it again to see the other one, then 'Remove the message scene'."
		},
		new Spec
		{
			RowId = "messageclear",
			Patch = "Outfit 0.7.447",
			Label = "Remove the message scene",
			TypeName = "OutfitMod.MessageLived07447",
			SwitchField = "Enabled",
			Section = "MessageLivedIn",
			LogFile = "TestBench.log",
			MinVersion = "0.7.447.0",
			SwitchOptional = true,
			Must = "[XHOOK] OutfitMod messagescene",
			RecentSec = 20,
			Step = "xhook:OutfitMod:messagescene:clear",
			WaitSec = 2,
			Markers = new string[1] { "test scene removed" },
			Fails = new string[0],
			Do = "Press Enter twice. Removes the message test scene. PASS = it is gone."
		},
		new Spec
		{
			RowId = "roadblockscene",
			Patch = "Outfit 0.7.448",
			Label = "Escort roadblock (props only)",
			TypeName = "OutfitMod.EscortRoad07448",
			SwitchField = "Enabled",
			Section = "EscortRoadblock",
			LogFile = "Outfit.log",
			MinVersion = "0.7.448.0",
			Must = "[ROADBLOCK07448]",
			RecentSec = 30,
			Step = "xhook:OutfitMod:roadblockscene:go",
			WaitSec = 8,
			Markers = new string[1] { "[HIDEOUT07446] camp dressed" },
			Fails = new string[0],
			Do = "Press Enter twice, facing down a road. 25 m ahead Outfit lays the barricade an escort ambush now uses: three barrels and a crate stack across your line, a bottle behind. No men. PASS = props laid out. Then 'Remove the test roadblock'. In a real escort with an ambush the gang's men stand behind it smoking and drinking, laid out ~160 m before you reach it, and open up at ~35 m."
		},
		new Spec
		{
			RowId = "roadblockclear",
			Patch = "Outfit 0.7.448",
			Label = "Remove the test roadblock",
			TypeName = "OutfitMod.EscortRoad07448",
			SwitchField = "Enabled",
			Section = "EscortRoadblock",
			LogFile = "TestBench.log",
			MinVersion = "0.7.448.0",
			SwitchOptional = true,
			Must = "[XHOOK] OutfitMod roadblockscene",
			RecentSec = 20,
			Step = "xhook:OutfitMod:roadblockscene:clear",
			WaitSec = 2,
			Markers = new string[1] { "test roadblock removed" },
			Fails = new string[0],
			Do = "Press Enter twice. Removes the test roadblock. PASS = it is gone."
		},
		new Spec
		{
			RowId = "robberyforce",
			Patch = "Outfit 0.7.449",
			Label = "Make my open rescue a robbery",
			TypeName = "OutfitMod.Robbery07449",
			SwitchField = "Enabled",
			Section = "RescueRobbery",
			LogFile = "Outfit.log",
			MinVersion = "0.7.449.0",
			Must = "[ROBBERY07449]",
			RecentSec = 20,
			Step = "xhook:OutfitMod:robbery:force",
			WaitSec = 3,
			Markers = new string[1] { "turned into a robbery in progress" },
			Fails = new string[0],
			Do = "First take a 'Get X out' favour from someone in town (it is a rescue). Then press Enter twice: every open rescue that has not appeared yet becomes a robbery in progress. Ride to the circle: X on his knees hands up, two robbers with guns on him, the rest as lookouts, a chest and crate knocked about. Get spotted and they may shoot him. PASS here = it was turned; the real test is the ride. INFO = no open rescue yet."
		},
		new Spec
		{
			RowId = "robberystatus",
			Patch = "Outfit 0.7.449",
			Label = "Robbery status (no spawn)",
			TypeName = "OutfitMod.Robbery07449",
			SwitchField = "Enabled",
			Section = "RescueRobbery",
			LogFile = "Outfit.log",
			MinVersion = "0.7.449.0",
			SwitchOptional = true,
			Must = "[ROBBERY07449]",
			RecentSec = 20,
			Step = "xhook:OutfitMod:robbery:status",
			WaitSec = 2,
			Markers = new string[1] { "[ROBBERY07449] robbery:" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns. Says whether robberies are on, what share of rescues become one, and how many open favours are robberies."
		},
		new Spec
		{
			RowId = "ratmeet",
			Patch = "Outfit 0.7.450",
			Label = "Rat meet status (no spawn)",
			TypeName = "OutfitMod.RatMeet07450",
			SwitchField = "Enabled",
			Section = "RatMeet",
			LogFile = "Outfit.log",
			MinVersion = "0.7.450.0",
			SwitchOptional = true,
			Must = "[RATMEET07450]",
			RecentSec = 20,
			Step = "xhook:OutfitMod:ratmeet:status",
			WaitSec = 2,
			Markers = new string[1] { "[RATMEET07450] ratmeet:" },
			Fails = new string[0],
			Do = "Press Enter twice. Nothing spawns. Says whether the rat meet is on and how many 'Find the rat' favours are open. The real test: take a 'Find the rat' favour, stop ~40 m from the circle and watch. The suspects each do something different (smoke, drink, idle, crouch); ONE stands face to face with a second man - that is the rat and his contact. Walk in and the contact leaves at ~15 m. PASS here = status read."
		}
	};

	public static bool NeedsInfo = true;

	public static bool WoundSetup = true;

	public const string WoundArg = "Flesh@LUpperArm";

	public static Spec Find(string rowId)
	{
		return Specs.FirstOrDefault((Spec s) => s.RowId == rowId);
	}

	public static bool VersionAtLeast(string have, string min)
	{
		if (!Version.TryParse(have, out var result) || !Version.TryParse(min, out var result2))
		{
			return false;
		}
		return result >= result2;
	}

	public static string Judge(Spec s, Reading r)
	{
		if (s == null)
		{
			return "FAIL: unknown patch row.";
		}
		string text = s.Patch + ": ";
		if (r == null || (!string.IsNullOrEmpty(r.Error) && !r.ModPresent))
		{
			if (!NeedsInfo || r == null)
			{
				return "FAIL: " + text + (r?.Error ?? "could not read") + ".";
			}
			return NeedsText(s, "not running (" + r.Error + ")");
		}
		if (!r.TypePresent)
		{
			if (!NeedsInfo)
			{
				return "FAIL: " + text + "the loaded " + s.LogFile.Replace(".log", "") + " has no " + s.TypeName.Substring(s.TypeName.LastIndexOf('.') + 1) + " (needs " + s.Patch + " or newer; loaded version " + (string.IsNullOrEmpty(r.Version) ? "?" : r.Version) + ").";
			}
			return NeedsText(s, "loaded version " + (string.IsNullOrEmpty(r.Version) ? "?" : r.Version));
		}
		if (!VersionAtLeast(r.Version, s.MinVersion))
		{
			if (!NeedsInfo)
			{
				return "FAIL: " + text + "loaded version " + r.Version + " is older than " + s.MinVersion + ".";
			}
			return NeedsText(s, "loaded version " + r.Version);
		}
		if (!r.SwitchOn && !s.SwitchOptional)
		{
			return "INFO: " + text + "installed (" + r.Version + ") but " + s.Section + "=false, so it behaves like the previous build. Set it true (default) to test.";
		}
		if (r.FailSeen > 0)
		{
			return "FAIL: " + text + "the patch's own test logged " + r.FailSeen + " FAIL line(s) in " + s.LogFile + ". Last: " + r.FailLast;
		}
		int num = ((r.MarkerLines != null) ? r.MarkerLines.Count((int x) => x > 0) : 0);
		if (s.Markers != null && s.Markers.Length != 0 && num == s.Markers.Length)
		{
			return "PASS: " + text + "installed (" + r.Version + "), switch on, and " + string.Join(" + ", s.Markers.Select((string m, int i) => "'" + m + "' x" + r.MarkerLines[i])) + " in " + s.LogFile + "." + ((r.Extracts != null && r.Extracts.Count > 0) ? (" Seen: " + string.Join(" || ", r.Extracts.Take(4)) + ".") : "") + (string.IsNullOrEmpty(r.LastLine) ? "" : (" Last: " + r.LastLine));
		}
		string text2 = string.Join(", ", from m in s.Markers.Where((string m, int i) => r.MarkerLines == null || i >= r.MarkerLines.Length || r.MarkerLines[i] == 0)
			select "'" + m + "'");
		return "INFO: " + text + "installed (" + r.Version + "), switch on, but not exercised yet: no " + text2 + " in " + s.LogFile + ". " + s.Do;
	}

	public static string NeedsText(Spec s, string have)
	{
		return "INFO: needs " + s.Patch + " or newer (" + have + "). That build is not installed yet - install the staged build, then run this row. Nothing is wrong with what is installed.";
	}

	public static string Label(string rowId)
	{
		return Find(rowId)?.Label ?? rowId;
	}

	public static string DoText(string rowId)
	{
		Spec spec = Find(rowId);
		if (spec == null || spec.Step == null)
		{
			return "Press Enter. Nothing spawns and nothing is written: the row reads the mod's version, its switch and its own log lines. " + spec?.Do;
		}
		return spec.Do;
	}

	public static string SeeText(string rowId)
	{
		return "One line. PASS = installed, switch on and the patch's own log line(s) seen. INFO = installed but not exercised yet (it says what to do). FAIL = mod not running or too old.";
	}

	public static string Off()
	{
		return "The patch check rows are off ([TestBench] PatchChecks=false).";
	}

	public static string Trigger(string rowId)
	{
		Spec spec = Find(rowId);
		if (spec == null || spec.Step == null)
		{
			return "patchcheck:" + rowId;
		}
		return spec.Step + "+after:" + spec.WaitSec + ":patchcheck:" + rowId + ((spec.Tail != null) ? ("+" + spec.Tail) : "");
	}

	public static bool WoundArgOk(string a)
	{
		return a == "Flesh@LUpperArm";
	}

	public static string WoundOff()
	{
		return "The test-rider wound is off ([TestBench] PatchWoundSetup=false).";
	}

	public static string NoRider()
	{
		return "No test rider yet - this row spawns them first; try again in a few seconds.";
	}

	public static int LineAgeSec(string line, TimeSpan nowTod)
	{
		if (string.IsNullOrEmpty(line))
		{
			return -1;
		}
		Match match = Regex.Match((line.Length > 40) ? line.Substring(0, 40) : line, "(\\d\\d):(\\d\\d):(\\d\\d)");
		if (!match.Success)
		{
			return -1;
		}
		int num = int.Parse(match.Groups[1].Value) * 3600 + int.Parse(match.Groups[2].Value) * 60 + int.Parse(match.Groups[3].Value);
		int num2 = (int)nowTod.TotalSeconds - num;
		if (num2 < 0)
		{
			num2 += 86400;
		}
		return num2;
	}

	public static Reading CountMarkers(Spec s, IEnumerable<string> lines, Reading r)
	{
		return CountMarkers(s, lines, r, DateTime.Now.TimeOfDay);
	}

	public static Reading CountMarkers(Spec s, IEnumerable<string> lines, Reading r, TimeSpan nowTod)
	{
		r.MarkerLines = new int[s.Markers.Length];
		foreach (string line in lines)
		{
			if (line == null || (s.Must != null && line.IndexOf(s.Must, StringComparison.Ordinal) < 0))
			{
				continue;
			}
			if (s.RecentSec > 0)
			{
				int num = LineAgeSec(line, nowTod);
				if (num < 0 || num > s.RecentSec)
				{
					continue;
				}
			}
			if (s.Fails != null)
			{
				string[] fails = s.Fails;
				foreach (string value in fails)
				{
					if (line.IndexOf(value, StringComparison.Ordinal) >= 0)
					{
						r.FailSeen++;
						r.FailLast = ((line.Length > 200) ? line.Substring(0, 200) : line);
					}
				}
			}
			for (int j = 0; j < s.Markers.Length; j++)
			{
				if (line.IndexOf(s.Markers[j], StringComparison.Ordinal) >= 0)
				{
					r.MarkerLines[j]++;
					r.LastLine = ((line.Length > 140) ? line.Substring(0, 140) : line);
				}
			}
			if (s.Extract != null && line.IndexOf(s.Markers[0], StringComparison.Ordinal) >= 0)
			{
				Match match = Regex.Match(line, s.Extract);
				if (match.Success && match.Groups.Count > 1 && !r.Extracts.Contains(match.Groups[1].Value.Trim()))
				{
					r.Extracts.Add(match.Groups[1].Value.Trim());
				}
			}
		}
		return r;
	}
}
