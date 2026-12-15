using System;
using System.Globalization;
using RDR2.Math;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.94 (Mike 23:17: "i never actually black out without dying... i should stumble and fall on my face"):
// the player had no faint stage: blood went from shock (35) straight to death (0). Now:
//  - below WarnBlood (22) effective blood: one line, your sight's going grey;
//  - below FaintBlood (15): you pitch forward on your face (ragdoll fall in the direction you face), the screen fades to
//    black, and you lie out cold. You keep bleeding while out: if it doesn't stop you die where you lie (normal Wounds death).
//  - you come round after OutSec (25 s) once the bleeding has stopped (bandage, tourniquet, crew/doctor care) or your blood
//    is back up 5 points; MaxOutSec (90 s) is a hard cap so you never lie there forever.
// Effective blood counts the same masks as shock (stimulant, stamina items, tonics), so a cocaine/stimulant shot delays it.
// No faint while the player bleed is paused (cutscene, mission freeze). Screen always fades back in on death, wake, switch off
// or script unload. Log [FAINT]. Kill switch: Wounds.ini [Faint] Enabled=false (FadeScreen=false keeps the screen on).
public sealed partial class WoundsScript
{
	private bool _faintOn0994;

	private bool _faintArmed0994 = true;

	private bool _faintWarned0994;

	private bool _faintFaded0994;

	private int _faintAt0994;

	private int _faintNextRag0994;

	private static string Fx0994(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private void FaintTick0994(int now)
	{
		if (!Cfg.FaintEnabled0994)
		{
			if (_faintOn0994)
			{
				FaintEnd0994(now, "switched off", wake: true);
			}
			return;
		}
		if (_player == 0 || !Patients.TryGetValue(_player, out var p) || p == null)
		{
			if (_faintOn0994)
			{
				FaintEnd0994(now, "no player record", wake: false);
			}
			return;
		}
		if (p.State == PatientState.Dead || N.IsDead(_player))
		{
			if (_faintOn0994)
			{
				FaintEnd0994(now, "died while out cold", wake: false);
			}
			_faintArmed0994 = true;
			_faintWarned0994 = false;
			return;
		}
		string why;
		bool paused = PlayerBleedPaused(out why);
		float eff = p.Blood + p.StimMaskLoss + TonicShockMask();
		if (!_faintOn0994)
		{
			if (eff >= Cfg.FaintBlood0994 + 3f)
			{
				_faintArmed0994 = true;
			}
			if (eff >= Cfg.FaintWarnBlood0994 + 3f)
			{
				_faintWarned0994 = false;
			}
			if (paused)
			{
				return;
			}
			if (!_faintWarned0994 && eff < Cfg.FaintWarnBlood0994 && eff >= Cfg.FaintBlood0994)
			{
				_faintWarned0994 = true;
				Hint("Your sight's going grey at the edges - stop that bleeding or you'll pass out.");
				Log.Info("[FAINT] warning: blood " + Fx0994(p.Blood) + "% (effective " + Fx0994(eff) + "), bleeding " + Fx0994(p.TotalBleed(RulesFor(p))) + "%/s");
			}
			if (_faintArmed0994 && eff < Cfg.FaintBlood0994)
			{
				FaintStart0994(now, p, eff);
			}
			return;
		}
		if (paused)
		{
			_odOut0998 = false;
			FaintEnd0994(now, "bleed paused (" + why + ")", wake: true);
			return;
		}
		int outMs = now - _faintAt0994;
		if (outMs >= 2500 && now >= _faintNextRag0994)
		{
			_faintNextRag0994 = now + 4000;
			if (!N.IsRagdoll(_player))
			{
				N.Ragdoll(_player, 6000, 8000);
			}
		}
		if (Cfg.FaintFade0994 && !_faintFaded0994 && outMs >= 1500)
		{
			_faintFaded0994 = true;
			CAM.DO_SCREEN_FADE_OUT(2500);
		}
		if (_odOut0998)
		{
			return;
		}
		float bleed = p.TotalBleed(RulesFor(p));
		bool stopped = bleed <= 0.001f;
		bool recovered = eff >= Cfg.FaintBlood0994 + 5f;
		bool heldByDowned = FaintHeldByDowned099107(p);
		if (outMs >= Cfg.FaintOutSec0994 * 1000 && (stopped || recovered))
		{
			FaintEnd0994(now, stopped ? "bleeding stopped" : "blood back up", wake: true);
		}
		else if (outMs >= Cfg.FaintMaxOutSec0994 * 1000 && !heldByDowned)
		{
			FaintEnd0994(now, "max time out (still bleeding " + Fx0994(bleed) + "%/s)", wake: true);
		}
	}

	private void FaintStart0994(int now, Patient p, float eff)
	{
		_faintOn0994 = true;
		_faintArmed0994 = false;
		_faintFaded0994 = false;
		_faintAt0994 = now;
		_faintNextRag0994 = now + 2500;
		bool fell = false;
		try
		{
			if (!PostureBlocks(_player))
			{
				Vector3 fwd = ENTITY.GET_ENTITY_FORWARD_VECTOR(_player);
				PED.SET_PED_TO_RAGDOLL_WITH_FALL(_player, 5000, 7000, 1, fwd.X, fwd.Y, fwd.Z, 1f, 0f, 0f, 0f, 0f, 0f, 0f);
				fell = true;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[FAINT] fall: " + ex.Message);
		}
		if (!fell)
		{
			N.Ragdoll(_player, 5000, 7000);
		}
		Hint("Your legs go out from under you...");
		Log.Info("[FAINT] PLAYER FAINTS - blood " + Fx0994(p.Blood) + "% (effective " + Fx0994(eff) + ", faint below " + Fx0994(Cfg.FaintBlood0994) + "), bleeding " + Fx0994(p.TotalBleed(RulesFor(p))) + "%/s, fall " + (fell ? "forward" : "plain ragdoll"));
	}

	private void FaintEnd0994(int now, string why, bool wake)
	{
		int outMs = now - _faintAt0994;
		_faintOn0994 = false;
		if (_faintFaded0994)
		{
			_faintFaded0994 = false;
			try
			{
				if (!FaintFadeLeftToDowned099107())
				{
					CAM.DO_SCREEN_FADE_IN(wake ? 2500 : 0);
				}
			}
			catch
			{
			}
		}
		if (wake)
		{
			Hint("You come round, face in the dirt. Get that wound seen to.");
		}
		Log.Info("[FAINT] " + (wake ? "comes round" : "ends") + " after " + outMs / 1000 + " s (" + why + ")");
	}

	private void FaintAbort0994()
	{
		if (_faintFaded0994)
		{
			_faintFaded0994 = false;
			CAM.DO_SCREEN_FADE_IN(0);
		}
		_faintOn0994 = false;
	}
}