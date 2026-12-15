using System;
using System.IO;
using RDR2;

namespace DownedMod;

// 0.1.32 (Mike 13 Dec 00:00 Q16 "next game I want total reset of my bounties everywhere" + 00:14 "law only, not gang
// grudges; bounty hunters stay on but clear my current bounty"). One time only: 20 s after the first load with this
// build, your vanilla bounty is set to 0 and the wanted level/score cleared, and other law mods are asked to drop their
// law heat (bus KATHETO.LawWipe.v1, a game-time stamp Outfit reads). A marker file scripts\Downed.bountywipe.done stops
// it ever running again. Gang standings/grudges untouched. Log [BOUNTYWIPE]. Kill switch: Downed.ini [Downed] BountyWipeOnce=false.
public partial class DownedScript
{
	private const string BountyWipeToken0132 = "wipe-20261213";

	private int _bwDueAt0132;

	private bool _bwDone0132;

	private void BountyWipeTick0132(int now)
	{
		if (_bwDone0132 || !Cfg.BountyWipeOnce0132)
		{
			return;
		}
		string marker = null;
		try
		{
			marker = Path.Combine(Log.GameDir(), "scripts", "Downed.bountywipe.done");
			if (File.Exists(marker) && File.ReadAllText(marker).Contains(BountyWipeToken0132))
			{
				_bwDone0132 = true;
				return;
			}
		}
		catch
		{
		}
		if (_bwDueAt0132 == 0)
		{
			_bwDueAt0132 = now + 20000;
			return;
		}
		if (now < _bwDueAt0132)
		{
			return;
		}
		_bwDone0132 = true;
		int before = -1;
		try
		{
			before = N.Bounty();
		}
		catch
		{
		}
		try
		{
			N.SetBounty(0);
		}
		catch (Exception ex)
		{
			Log.Error("[BOUNTYWIPE] SET_BOUNTY: " + ex.Message);
		}
		try
		{
			N.ClearBounty();
		}
		catch
		{
		}
		try
		{
			N.ClearWantedScore();
			N.ClearWantedLevel();
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("KATHETO.LawWipe.v1", Game.GameTime);
		}
		catch
		{
		}
		try
		{
			if (marker != null)
			{
				File.WriteAllText(marker, BountyWipeToken0132 + " done " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " (bounty was " + before + " cents)");
			}
		}
		catch (Exception ex2)
		{
			Log.Error("[BOUNTYWIPE] marker: " + ex2.Message);
		}
		int after = -1;
		try
		{
			after = N.Bounty();
		}
		catch
		{
		}
		Log.Info("[BOUNTYWIPE] one-time law reset: bounty " + before + " -> " + after + " cents, wanted cleared, law mods told (gang grudges untouched)");
		try
		{
			RDR2.UI.Screen.DisplaySubtitle("Your slate is clean: every bounty on you is gone.");
		}
		catch
		{
		}
	}
}
