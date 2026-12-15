// DistrictLife config. Every switch ON by default, a missing key = the default, every number clamped to its range. No keys at all: the mod binds nothing.
using System;
using System.Collections.Generic;

namespace DistrictLife.Core;

internal sealed class DlConfig
{
	public readonly List<string> Problems = new List<string>();
	// [DistrictLife]
	public bool Enabled = true;                 // KILL SWITCH: false = exactly the old game (no ped, no prop, no overlay, no bus, no note)
	// [PedCap] (a) the hard cap comes first
	public int MaxPeds = 12;                    // 0..30 extra people DistrictLife may own at once, ALL kinds together (0 = nobody is ever spawned)
	public int MaxProps = 2;                    // 0..6 campfire props at once (they are counted apart from people)
	public int SpawnMinM = 35, SpawnMaxM = 80;  // new people appear this far from you (never on you, never in plain view)
	public int DespawnM = 130;                  // farther than this from you = removed
	public int RadiusPct = 100;                 // 50..200 scale of every town's active radius
	public int SpawnGapMs = 3000;               // 1000..30000 at most one new person per this many ms
	public int DeadDelaySec = 45;               // a dead one is let go this long after dying (the game then clears it)
	public int RetireSec = 15;                  // an on-screen person asked to leave walks off this long before he is removed
	// [Fps]
	public bool FpsGuard = true;                // false only for testing: the cap still holds
	public int MinFps = 60;                     // 30..120 the floor: below it DistrictLife backs off
	public int HeadroomFps = 3;                 // 0..30 new people only appear while smoothed fps is at least MinFps + this (a game capped at 60 is detected and waived)
	public int BackoffSec = 20;                 // 5..300 no new people for this long after a back-off
	// [Lookouts] (b)
	public bool Lookouts = true; public int LookoutsMax = 3;     // 0..6
	public bool Campfire = true; public int CampMenMax = 2;      // 0..4 men sitting at it
	// [Civilians] (c)
	public bool Civilians = true; public int CivMax = 7;         // 0..20 townsfolk at full calm
	public bool Families = true; public int FamilyPairs = 1;     // 0..2 mother + child walking, only where your side holds and it is calm
	public bool NightQuiet = true;                               // townsfolk and children are indoors 21:00-05:00
	// [Why] (d)
	public bool Why = true;                     // the reason box
	public bool WhyOnlyWithMenu = true;         // shown only while the Outfit F2 menu is open (no new hotkey)
	// [Chronicle]
	public bool Notes = true;                   // one WorldSim.v1.Note line when a district's look changes (rate limited), only if that bus exists
	public int NoteGapMin = 15;                 // 5..240 real minutes between notes about the same town
	public bool Debug = false;

	public static DlConfig From(Ini i)
	{
		var c = new DlConfig();
		c.Enabled = i.B("DistrictLife.Enabled", c.Enabled);
		c.MaxPeds = i.I("PedCap.MaxPeds", c.MaxPeds, 0, 30);
		c.MaxProps = i.I("PedCap.MaxProps", c.MaxProps, 0, 6);
		c.SpawnMinM = i.I("PedCap.SpawnMinM", c.SpawnMinM, 20, 120);
		c.SpawnMaxM = i.I("PedCap.SpawnMaxM", c.SpawnMaxM, c.SpawnMinM + 10, 200);
		c.DespawnM = i.I("PedCap.DespawnM", c.DespawnM, c.SpawnMaxM + 10, 400);
		c.RadiusPct = i.I("PedCap.RadiusPct", c.RadiusPct, 50, 200);
		c.SpawnGapMs = i.I("PedCap.SpawnGapMs", c.SpawnGapMs, 1000, 30000);
		c.DeadDelaySec = i.I("PedCap.DeadDelaySec", c.DeadDelaySec, 5, 600);
		c.RetireSec = i.I("PedCap.RetireSec", c.RetireSec, 3, 120);
		c.FpsGuard = i.B("Fps.Guard", c.FpsGuard);
		c.MinFps = i.I("Fps.MinFps", c.MinFps, 30, 120);
		c.HeadroomFps = i.I("Fps.HeadroomFps", c.HeadroomFps, 0, 30);
		c.BackoffSec = i.I("Fps.BackoffSec", c.BackoffSec, 5, 300);
		c.Lookouts = i.B("Lookouts.Enabled", c.Lookouts); c.LookoutsMax = i.I("Lookouts.Max", c.LookoutsMax, 0, 6);
		c.Campfire = i.B("Campfire.Enabled", c.Campfire); c.CampMenMax = i.I("Campfire.MenMax", c.CampMenMax, 0, 4);
		c.Civilians = i.B("Civilians.Enabled", c.Civilians); c.CivMax = i.I("Civilians.Max", c.CivMax, 0, 20);
		c.Families = i.B("Civilians.Families", c.Families); c.FamilyPairs = i.I("Civilians.FamilyPairs", c.FamilyPairs, 0, 2);
		c.NightQuiet = i.B("Civilians.NightQuiet", c.NightQuiet);
		c.Why = i.B("Why.Enabled", c.Why); c.WhyOnlyWithMenu = i.B("Why.OnlyWithOutfitMenu", c.WhyOnlyWithMenu);
		c.Notes = i.B("Chronicle.Notes", c.Notes); c.NoteGapMin = i.I("Chronicle.NoteGapMin", c.NoteGapMin, 5, 240);
		c.Debug = i.B("Debug.Log", c.Debug);
		c.Problems.AddRange(i.Problems);
		return c;
	}
}
