using System;
using System.Collections.Generic;
using System.Linq;
using DownedMod.Core;
using RDR2;
using RDR2.Math;

namespace DownedMod;

// 0.1.35 (OWNERSHIP.md: Downed owns law, wanted and bounty; Mike 13 Dec Q58 "if i got at least 1 guy alive in camp or with
// me he should be able to pick me up at no cost and respawn to base by giving up").
//  1) Bus DownedMod.v1.ClearLaw(why) -> true. why "pursuit: ..." = wanted only, bounty kept; anything else = full clear. The ONLY way another mod clears wanted/bounty. Runs the verified clear
//     (+2 s / +10 s re-check). Repeated calls within 60 s for the same reason clear silently. [Law] ClearLawBus.
//  2) Crew pickup: Give up with a crew man alive (with you or in camp) and no lawman within 25 m = your boys haul you to
//     camp. No cost, nothing taken. Lawman on top of you = normal arrest. [Downed] CrewPickup.
//  3) Release away from hostile gangs: a jail or doctor in a town where a hostile gang has men posted (Outfit bus
//     OutfitMod.v1.HostileNear) is skipped for the nearest town without them. [SafeWake] AvoidHostileTown.
public partial class DownedScript
{
	private bool _lawBus0135;

	private readonly Dictionary<string, int> _lawBusLast0135 = new Dictionary<string, int>();

	internal int LawBusCalls0135;

	private int _gwLast0136;

	private int _gwBase0136;

	private void LawOwnerTick0135()
	{
		bool want = Cfg.ClearLawBus0135;
		if (want == _lawBus0135)
		{
			return;
		}
		_lawBus0135 = want;
		try
		{
			AppDomain.CurrentDomain.SetData("DownedMod.v1.ClearLaw", want ? new Func<string, bool>(ClearLawBus0135) : null);
			Log.Info("[OWNERCHECK] law bus DownedMod.v1.ClearLaw " + (want ? "published - other mods clear the law only through Downed" : "withdrawn"));
		}
		catch
		{
		}
	}

	private bool ClearLawBus0135(string why)
	{
		try
		{
			LawBusCalls0135++;
			string key = why ?? "?";
			// 0.1.36 (Mike 14 Dec 01:48: "let the law stay well away from gang vs gang, EVEN IF I START IT"): "gangwar: ..." =
			// wanted cleared, and the bounty held at what it was when the gang fight began (bounty from earlier crimes is kept).
			// A fight "begins" at the first call after 2 min without one. Kill switch: Downed.ini [Law] GangWarNoBounty=false.
			if (key.StartsWith("gangwar:", StringComparison.OrdinalIgnoreCase) && Cfg.GangWarNoBounty0136)
			{
				int nowG = Game.GameTime;
				int bNow = 0;
				try
				{
					bNow = N.Bounty();
				}
				catch
				{
				}
				if (_gwLast0136 == 0 || nowG - _gwLast0136 > 120000 || nowG < _gwLast0136)
				{
					_gwBase0136 = bNow;
					Log.Info("[GANGWAR] gang fight began - bounty held at " + _gwBase0136 + "c until it is over");
				}
				_gwLast0136 = nowG;
				try
				{
					N.ClearWantedScore();
				}
				catch
				{
				}
				try
				{
					N.ClearWantedLevel();
				}
				catch
				{
				}
				if (bNow > _gwBase0136)
				{
					try
					{
						N.SetBounty(_gwBase0136);
					}
					catch
					{
					}
					Log.Info("[GANGWAR] bounty " + bNow + "c added during a gang fight taken back -> " + _gwBase0136 + "c (" + key + ")");
				}
				return true;
			}
			if (key.StartsWith("pursuit:", StringComparison.OrdinalIgnoreCase))
			{
				// Pursuit only: wanted level + score, bounty kept (what Outfit / Hostage used to do themselves).
				try
				{
					N.ClearWantedScore();
				}
				catch
				{
				}
				try
				{
					N.ClearWantedLevel();
				}
				catch
				{
				}
				int nowP = Game.GameTime;
				if (!_lawBusLast0135.TryGetValue(key, out var atP) || nowP - atP >= 60000 || nowP < atP)
				{
					_lawBusLast0135[key] = nowP;
					Log.Info("[LAWCLEAR] bus " + key + ": pursuit cleared, bounty kept - now " + LawState0134());
				}
				return true;
			}
			int now = Game.GameTime;
			if (_lawBusLast0135.TryGetValue(key, out var at) && now - at < 60000 && now >= at)
			{
				ClearLawOnce0134();
				return true;
			}
			_lawBusLast0135[key] = now;
			if (Cfg.VerifiedClear0134)
			{
				ClearLawVerified("bus: " + key);
			}
			else
			{
				ClearLawOnce0134();
				Log.Info("[LAWCLEAR] bus: " + key + " (unverified, VerifiedClear off) - now " + LawState0134());
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("[LAWCLEAR] bus: " + ex.Message);
			return false;
		}
	}

	private int CrewAlive0135()
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.CrewAlive") is Func<int> f)
			{
				return f();
			}
		}
		catch
		{
		}
		return -1;
	}

	private bool LawOnTop0135(out string who)
	{
		who = null;
		try
		{
			Vector3 me = N.Coords(_player);
			foreach (Ped p in World.GetAllPeds())
			{
				if ((Entity)(object)p == (Entity)null)
				{
					continue;
				}
				int h = ((PoolObject)p).Handle;
				if (h == 0 || h == _player || !N.Exists(h) || N.IsDead(h) || !_law.Contains(N.RelGroup(h)))
				{
					continue;
				}
				float d = Dist(N.Coords(h), me);
				if (d <= 25f)
				{
					who = "lawman ped " + h + " " + (int)d + " m";
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	// Called first thing in OnGiveUp. True = handled (crew pickup started).
	private bool CrewPickup0135(int now)
	{
		if (!Cfg.CrewPickup0135)
		{
			return false;
		}
		if (LawOnTop0135(out var lawWho))
		{
			Log.Info("[CREWPICKUP] no - " + lawWho + " is on top of you: normal arrest");
			return false;
		}
		bool near = false;
		string whyNear = "";
		try
		{
			near = NearbyOutfitAlly(out whyNear);
		}
		catch
		{
		}
		int alive = CrewAlive0135();
		if (!near && alive <= 0)
		{
			Log.Info("[CREWPICKUP] no - no crew man alive (" + whyNear + ", crew alive " + alive + ")");
			return false;
		}
		if (!ReadOutfitCamp(out var camp, out var heading, out var whyCamp))
		{
			Log.Info("[CREWPICKUP] no - no camp to take you to (" + whyCamp + ")");
			return false;
		}
		DownData down = _down;
		try
		{
			if (down != null && down.Decider != 0)
			{
				ReleaseDecider();
			}
		}
		catch
		{
		}
		Vec3 dest = CampOffset(camp, heading, 0f - Cfg.GiveUpCampBedDist, 0f);
		Log.Info("[CREWPICKUP] gave up -> crew carry you to camp " + dest.ToString() + " (" + (near ? whyNear : ("crew alive in camp: " + alive)) + "), no cost");
		Hint("You stop fighting it. Your boys get to you first.");
		StartTransition(now, Kind.Camp, "gave up (crew pickup)", 0);
		if (_trans != null)
		{
			_trans.Dest = dest;
			_trans.DestHeading = heading + 180f;
			_trans.PlaceName = "camp";
			_trans.NeedGround = true;
			_trans.KeepSpot = true;
			_trans.Hours = Cfg.GiveUpCampHours;
			_trans.Message = "Your boys got to you and hauled you back to camp. Nothing taken, no bill.";
		}
		return true;
	}

	private string HostileNear0135(Vec3 at)
	{
		if (!Cfg.AvoidHostileTown0135)
		{
			return null;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.HostileNear") is Func<float, float, float, float, string> f)
			{
				return f(at.X, at.Y, at.Z, 200f);
			}
		}
		catch
		{
		}
		return null;
	}

	// Nearest place in the list with no hostile gang posted; falls back to the plain nearest.
	private Place SafePlace0135(IList<Place> list, Vec3 origin, string what)
	{
		Place first = Places.Nearest(list, origin);
		if (first == null || !Cfg.AvoidHostileTown0135)
		{
			return first;
		}
		string bad = HostileNear0135(first.Pos);
		if (bad == null)
		{
			return first;
		}
		foreach (Place p in list.Where((Place x) => x != null).OrderBy((Place x) => x.Pos.Dist2D(origin)))
		{
			string b2 = HostileNear0135(p.Pos);
			if (b2 == null)
			{
				Log.Info("[SAFEWAKE] " + what + ": skipped " + first.Name + " (" + bad + " posted there) -> " + p.Name);
				return p;
			}
		}
		Log.Info("[SAFEWAKE] " + what + ": every " + what + " has hostile men posted - using " + first.Name);
		return first;
	}
}
