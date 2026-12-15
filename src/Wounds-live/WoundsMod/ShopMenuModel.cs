using System;
using System.Collections.Generic;

namespace WoundsMod;

internal static class ShopMenuModel
{
	public sealed class Entry
	{
		public string Name;

		public int Price;

		public int Own;

		public int Max;

		// 0.9.9.102: a service (doctor's checkup), not an item - no 'have n/m'
		public bool Service;
	}

	public const string LaneName = "Wounds shop";

	public const float HintY = 0.84f;

	public const float HintH = 0.04f;

	public const float HintScale = 0.3f;

	public static string Dollars(int cents)
	{
		if (cents < 0)
		{
			cents = 0;
		}
		return "$" + cents / 100 + "." + (cents % 100).ToString("00");
	}

	public static string BlockReason(int price, int own, int max, int cash, int debtCents)
	{
		if (own >= max)
		{
			return "can't carry more (" + own + "/" + max + ")";
		}
		if (cash < 0)
		{
			return "cash unreadable";
		}
		if (cash < price)
		{
			if (debtCents > 0)
			{
				return "doctor debt " + Dollars(debtCents) + " - pay it first";
			}
			return "no cash (" + Dollars(price - cash) + " short)";
		}
		return null;
	}

	public static string RowLine(int index, int cursor, Entry e, string reason)
	{
		string text = ((index == cursor) ? "> " : "   ") + ((index < 9) ? (index + 1 + "  ") : "") + e.Name + "   " + Dollars(e.Price) + (e.Service ? "" : ("   have " + e.Own + "/" + e.Max));
		if (reason != null)
		{
			text = text + "  -  " + reason;
		}
		return text;
	}

	public static int Step(int cursor, int d, int n)
	{
		if (n <= 0)
		{
			return 0;
		}
		int num = (cursor + d) % n;
		if (num < 0)
		{
			num += n;
		}
		return num;
	}

	public static string Title(string shopName)
	{
		if (!string.IsNullOrEmpty(shopName))
		{
			return shopName + "  -  buy supplies";
		}
		return "Buy supplies";
	}

	public static HmMenuPaint Paint(string shopName, int cash, string supplies, IList<Entry> entries, IList<string> reasons, int cursor, float width, float x, float y, float textScale, float rowH)
	{
		List<HmMenuRow> list = new List<HmMenuRow>(entries.Count);
		for (int i = 0; i < entries.Count; i++)
		{
			string text = ((reasons != null && i < reasons.Count) ? reasons[i] : null);
			list.Add(new HmMenuRow(RowLine(i, cursor, entries[i], text), text != null));
		}
		List<string> rawInfo = new List<string> { "Enter buys one. Greyed rows say why not." };
		return HmMenuPaint.Build(Title(shopName), "cash " + ((cash < 0) ? "?" : Dollars(cash)), supplies ?? "", rawInfo, list, cursor, width, x, y, textScale, rowH, 0.02f, 0.06f, 235, 205, 140);
	}

	public static string HintText(string keyLabel, string shopName)
	{
		return "[" + keyLabel + "]  Buy supplies" + (string.IsNullOrEmpty(shopName) ? "" : ("  -  " + shopName));
	}

	public static void HintBox(string text, out float x, out float y, out float w, out float h, out float tx, out float ty)
	{
		float num = HmMenuLayout.Measure(text, 0.3f);
		w = Math.Min(0.6f, num + 0.03f);
		h = 0.04f;
		x = 0.5f - w * 0.5f;
		y = 0.84f;
		tx = x + 0.015f;
		ty = y + 0.008f;
	}

	public static string OwnerBlock(string owner, bool iOpen)
	{
		if (string.IsNullOrEmpty(owner))
		{
			return null;
		}
		if (string.Equals(owner, "Wounds shop", StringComparison.Ordinal))
		{
			return null;
		}
		return owner + " has the keys";
	}
}
