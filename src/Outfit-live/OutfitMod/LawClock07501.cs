namespace OutfitMod;

// 0.7.501 (log 12 Dec 20:46:30, "LAW decision: law coming - response delay 134024 s"): three day events (a rat telling the law,
// opium seized on the road, opium bust in town) stamped the law's crime time with the PC clock (Environment.TickCount, ~37 h
// of uptime) while the law code counts in game time (Game.GameTime, minutes since launch). The delay then read as 37 hours,
// so from 20:46 on the law sat in "coming" for the rest of the session: lawmen held back and your wanted score was cleared
// every tick. Now every stamp uses game time, and a stamp from the wrong clock (in the future) is reset to now (normal 20 s
// delay). Log [LAWCLOCK]. Kill switch: Outfit.ini LawClockFix=false.
public sealed partial class OutfitScript
{
	private int LawClock07501()
	{
		return Cfg.LawClockFix07501 ? Now : System.Environment.TickCount;
	}

	private void LawClockGuard07501(int now)
	{
		if (Cfg.LawClockFix07501 && _lawCrimeAt != 0 && now - _lawCrimeAt < 0)
		{
			Log.Info("[LAWCLOCK] crime time was " + (_lawCrimeAt - now) / 1000 + " s in the future (wrong clock) - reset to now, normal response delay");
			_lawCrimeAt = now;
		}
	}
}
