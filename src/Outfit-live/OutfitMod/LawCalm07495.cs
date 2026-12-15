using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.495 (Mike 12 Dec 20:38 Q7: "the deputies WERE shooting at my guys befor ei shot them. why the fuck"): at 20:33 a gang
// attack on his camp (on Valentine's edge) was a gang shootout ("law stays out"), but two seconds later Valentine deputies
// reacted to the gunfire, the scan counted them as "law in the fight" and handed the fight to vanilla law - which then shot
// his men. Now, while a gang shootout is on and your hands are clean (you haven't hurt a lawman or a civilian), lawmen who
// join in don't turn it into law business: they're calmed (combat cleared, every 3 s) and the fight stays gang business.
// The moment you hurt a lawman or a civilian, the old rule applies. Log [LAWCALM]. Kill switch: Outfit.ini LawDefendStaysGang=false.
public sealed partial class OutfitScript
{
	private readonly List<int> _lawFightPeds07495 = new List<int>();

	private int _lawCalmAt07495;

	private int _lawCalmLogAt07495;

	private bool LawDefendStaysGang07495(int now, bool cleanHands, int lawFighters)
	{
		if (!Cfg.LawDefendStaysGang07495 || !cleanHands || lawFighters <= 0)
		{
			return false;
		}
		if (now - _lawCalmAt07495 >= 3000 || now < _lawCalmAt07495)
		{
			_lawCalmAt07495 = now;
			int calmed = 0;
			foreach (int h in _lawFightPeds07495)
			{
				try
				{
					if (N.Exists(h) && !N.IsDead(h))
					{
						N.ClearTasks(h);
						calmed++;
					}
				}
				catch
				{
				}
			}
			if (calmed > 0 && (now - _lawCalmLogAt07495 >= 10000 || now < _lawCalmLogAt07495))
			{
				_lawCalmLogAt07495 = now;
				Log.Info("[LAWCALM] gang shootout, your hands clean: " + calmed + " lawm" + ((calmed == 1) ? "a" : "e") + "n who joined in calmed - stays gang business");
			}
		}
		return true;
	}
}
