using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class HandOver
{
	public static int Price(int baseDollars, int perGuard, int guardsUp, int grudge, int tier, double tierDiscount)
	{
		double raw = (double)(baseDollars + perGuard * Math.Max(0, guardsUp)) + (double)Math.Max(0, grudge) * 0.5;
		raw *= Math.Max(0.5, 1.0 - (double)Math.Max(0, tier) * tierDiscount);
		return Math.Max(1, (int)Math.Round(raw));
	}

	public static int PayRefusePct(int basePct, int grudge)
	{
		return Math.Max(0, Math.Min(45, basePct + (int)Math.Round((double)Math.Max(0, grudge) * 0.2)));
	}

	public static int TalkPct(int basePct, int bravery, int grudge, int tier, bool outnumber)
	{
		int c = basePct;
		switch (bravery)
		{
		case 0:
			c += 15;
			break;
		case 2:
			c -= 15;
			break;
		}
		c -= (int)Math.Round((double)Math.Max(0, grudge) * 0.3);
		c += tier * 5;
		if (outnumber)
		{
			c += 15;
		}
		return Math.Max(5, Math.Min(80, c));
	}

	public static bool Accepts(int roll, int chancePct)
	{
		return roll < chancePct;
	}

	public static string Why(bool sceneUp, bool captiveAlive, bool coolDown, bool fighting)
	{
		if (sceneUp)
		{
			if (captiveAlive)
			{
				if (!fighting)
				{
					if (!coolDown)
					{
						return null;
					}
					return "they just turned you down - give it a minute";
				}
				return "they are fighting you";
			}
			return "your man is not alive";
		}
		return "no one of yours held here";
	}

	public static string PayLabel(string man, int price)
	{
		return "Buy " + (man ?? "your man") + " back ($" + price + ")";
	}

	public static string TalkLabel(string man)
	{
		return "Talk them into handing " + (man ?? "your man") + " over";
	}

	public static List<CaptiveRow> Rows(string man, int price, int purseDollars, int payRefusePct, int talkPct, string why, Action pay, Action talk)
	{
		List<CaptiveRow> list = new List<CaptiveRow>();
		bool cash = purseDollars >= price;
		list.Add(CaptiveMenu.Row("handpay", PayLabel(man, price), "they cut him loose for cash - " + payRefusePct + "% they refuse", why == null && cash && pay != null, why ?? ((!cash) ? ("you have $" + purseDollars + ", it costs $" + price) : "not now"), pay));
		list.Add(CaptiveMenu.Row("handtalk", TalkLabel(man), talkPct + "% they agree - if not, a brave man may draw on you", why == null && talk != null, why ?? "not now", talk));
		return list;
	}
}
