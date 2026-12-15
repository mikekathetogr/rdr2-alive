using System;
using System.Globalization;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.121 food v1 (Mike Q19 "food system in game"; decided: hunger works through Wounds as master). No second hunger
// meter: the game's own health core IS your belly (it drains over time and the game's food fills it). Wounds now makes it
// matter for healing: well fed (core 50+) blood comes back 15% faster; hungry (core under 20) 40% slower; starving (core 0)
// at a quarter speed. A line tells you when you get hungry, starve, or are fed again. Eating stays the game's own.
// Kill switch: Wounds.ini [Food] HungerHeals=false.
public sealed partial class WoundsScript
{
	private int _hungerLvl099121 = -1;

	private int _hungerNext099121;

	private float _hungerMult099121 = 1f;

	private void HungerTick099121(int now)
	{
		if (!Cfg.HungerHeals099121 || now < _hungerNext099121 || _player == 0)
		{
			return;
		}
		_hungerNext099121 = now + 3000;
		int core;
		try
		{
			core = ATTRIBUTE._GET_ATTRIBUTE_CORE_VALUE(_player, 0);
		}
		catch
		{
			return;
		}
		int lvl = (core <= 0) ? 0 : ((core < 20) ? 1 : ((core < 50) ? 2 : 3));
		_hungerMult099121 = lvl switch
		{
			0 => 0.25f,
			1 => 0.6f,
			3 => 1.15f,
			_ => 1f,
		};
		if (_hungerLvl099121 >= 0 && lvl != _hungerLvl099121)
		{
			if (lvl == 1 && _hungerLvl099121 > 1)
			{
				Hint("You're hungry - your wounds heal slower. Eat something.");
			}
			else if (lvl == 0)
			{
				Hint("You're starving - your body can barely heal. Eat.");
			}
			else if (lvl >= 2 && _hungerLvl099121 <= 1)
			{
				Hint("You've eaten - your body can heal again.");
			}
			Log.Info("[HUNGER] health core " + core + " -> level " + _hungerLvl099121 + " to " + lvl + " (blood regen x" + _hungerMult099121.ToString("0.00", CultureInfo.InvariantCulture) + ")");
		}
		_hungerLvl099121 = lvl;
	}

	private float HungerRegen099121(Patient p, float num, System.Text.StringBuilder sb)
	{
		if (p == null || !p.IsPlayer || !Cfg.HungerHeals099121 || Math.Abs(_hungerMult099121 - 1f) < 0.001f)
		{
			return num;
		}
		sb.Append(" food x").Append(_hungerMult099121.ToString("0.00", CultureInfo.InvariantCulture));
		return num * _hungerMult099121;
	}
}
