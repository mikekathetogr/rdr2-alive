using System;
using System.Globalization;
using System.IO;

namespace NemesisSystem;

internal static class P4Log
{
	private static string _path;

	private static int _lines;

	private static int _errs;

	public static void Line(string msg)
	{
		try
		{
			if (_lines > 3000)
			{
				return;
			}
			if (_path == null)
			{
				string text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2"), "enRAGE");
				if (!Directory.Exists(text))
				{
					return;
				}
				_path = Path.Combine(text, "nemesis_phase4.log");
				File.AppendAllText(_path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " session start - Nemesis 2.68 (ground notice direction: \"The X are gaining ground\" / \"losing their grip\" is judged against the control value just before the change, not the last value told or the lore share - kill switch [Territory] GroundByPrevious; includes Nemesis 2.67 (turn stand-ins: Turn him now shows for any conscious man of a known gang you hold or talk to, even one Nemesis kept no record on - choosing it puts him on file as a real gang man first (the steps Nemesis already uses), then the normal Turn him roll runs; yes makes him an informant with letters and a place in YOUR INFORMANTS, no keeps his record so said-no-today and grudges work; never crew, children, unconscious or dead men; words only, no numbers - kill switch [Informants] TurnStandIns, [Informants] TurnStandInTalk for the talk menu only; includes 2.66 (camps bus: publishes NemesisMod.v1.Camps, a read-only list of every camp site with its owner, whether you know it and whether it is a hideout, for Outfit's F2 Camps tab and kidnap holding camps - switch [Bus] Camps; includes 2.65 (pool guard: when the game already has [Spawn] PoolGuardMax people loaded - townsfolk, horses, animals and bodies share a pool of 150 - an optional ambient Nemesis spawn (town regulars, camp and patrol men, saloon men, sightings, aftermath) is held for now; encounters, rivals, bounty hunters, hit squads, army crew, crew companions and anything while a nemesis is out for you are never held and nobody is ever removed - kill switch [Spawn] PoolGuard; includes 2.64 (leads within 1.5 km, kill switch [Leads] MaxDistEnabled) and 2.63 (Turn him: talk or interrogate a conscious gang man and turn him into your informant - low loyalty and dim turn easily but get found out sooner, sharp and loyal rarely; he sends letters through the rats path, his gang finds out only through the 2.55 dice; YOUR INFORMANTS words only for Outfit F2 Reports (bus NemesisMod.v1.Informants); crew betrayal: a disloyal crew rat can set up an ambush with his gang and turn his gun on you, warnings first; rat letters stored, bus NemesisMod.v1.RatLetters - kill switches [Informants] Enabled / TurnOption / CrewBetrayal, [Letters] StoreRatLetters; includes 2.62 (letter jobs on site: a known job whose window passes during a respawn, sleep or fast travel is held once, a cattle job brings a small vanilla herd, lock on to the leader to Ride with you or Back off, one words-only news line when it ends, told lies can be a real trap, letters almost never lie - kill switches [LetterEvents] Enabled / Cattle / HoldOnTimeJump / Join / LieTraps, [Intel] Enabled / LetterLieChance / ToldLieChance; 2.61 aftermath within 1 km, kill switch [Aftermath] Enabled; includes 2.60 (death report: every time you die, a file in C:\\Users\\mikef\\modder\\deathreports listing what you lost - hostages, crew, cash and guns, turf, rats, who saw it - kill switch [DeathReport] Enabled; 2.59 crew-rat gone check matches the \"crew:\" id prefix, kill switch [Rats] CrewIdFix; 2.58 publishes Nemesis.v1.ComingForYou for Outfit's warnings: squads, assassins, known rats, wars, letters, switch [Bus] ComingForYou; 2.57 crew-rat blips, switch [Spotting] CrewRatBlips; 2.56 GangWar2 war link, kill switch [CrewThreat] WarLinkFix; 2.55 rats both ways + spotting, kill switch [Rats] Enabled; 2.54 early red minimap dots, kill switch [Danger] Enabled; 2.53 threat-based hit-squad size, kill switch [CrewThreat] Enabled; 2.52 held captive never slips away; 2.46 solid interrogate menu; 2.45 isolation gate; 2.39 Favors mark name, kill switch [NameCards] FavorsMarkName))))\r\n");
			}
			_lines++;
			File.AppendAllText(_path, DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " " + msg + "\r\n");
		}
		catch
		{
		}
	}

	public static void Err(string where, Exception ex)
	{
		if (++_errs <= 40)
		{
			Line("error in " + where + ": " + ex.GetType().Name + ": " + ex.Message);
		}
	}
}
