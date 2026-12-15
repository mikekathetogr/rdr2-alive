using System;

namespace WoundsMod;

// 0.9.9.105 (Mike 12 Dec 20:54-21:03: "it says no bleeding but im bleeding", "i couldnt patch myself up"):
// after a death the player's record stayed DEAD ("DEAD - cause: head, no pulse") because the respawn reset only runs when a
// tick sees the player ped dead and then alive. The game's death screen / respawn happened between ticks, so it was never
// seen (0 "Player respawned" lines for both deaths that night). A dead record only offers drug rows, so no bandages, and
// the respawn fall guard never armed either (broken thigh from the respawn drop).
// Now: if your record says dead but you are alive and on your feet for 3 s, the record is cleared exactly like a normal
// respawn (wounds gone, fall guard armed). Log [RESPAWNFIX]. Kill switch: Wounds.ini [Guard] RespawnClear=false.
public sealed partial class WoundsScript
{
	private int _respawnSeenAlive099105;

	private void RespawnMissed099105()
	{
		if (!Cfg.RespawnClear || _player == 0 || _playerWasDead)
		{
			_respawnSeenAlive099105 = 0;
			return;
		}
		if (!Patients.TryGetValue(_player, out var p) || p.State != PatientState.Dead || N.IsDead(_player))
		{
			_respawnSeenAlive099105 = 0;
			return;
		}
		int now = ((Now == 0) ? 1 : Now);
		if (_respawnSeenAlive099105 == 0)
		{
			_respawnSeenAlive099105 = now;
			return;
		}
		if (now - _respawnSeenAlive099105 < 3000)
		{
			return;
		}
		_respawnSeenAlive099105 = 0;
		string cause = p.Cause ?? "?";
		Remove(p, "player respawned (death screen missed)");
		_respawnAt0966 = now;
		Log.Info("[RESPAWNFIX] your record said dead (" + cause + ") but you are alive - cleared like a respawn: wounds gone, fall guard armed");
	}
}