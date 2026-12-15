using System;

namespace OutfitMod;

internal static class BulkStep
{
	public static readonly int[] Steps = new int[3] { 1, 2, 5 };

	public static int Norm(int step)
	{
		int[] steps = Steps;
		foreach (int s in steps)
		{
			if (s == step)
			{
				return s;
			}
		}
		return 1;
	}

	public static int Next(int step, int d)
	{
		int i = Array.IndexOf(Steps, Norm(step));
		int j = Steps.Length;
		return Steps[((i + ((d >= 0) ? 1 : (-1))) % j + j) % j];
	}

	public static int Qty(int step, int chestCount, int chestMax)
	{
		return Math.Max(0, Math.Min(Norm(step), ShopBulkGuns.Room(chestCount, chestMax)));
	}

	public static string StepLine(int step, int bought, int chestCount, int chestMax)
	{
		return "Each Enter buys: " + Norm(step) + "   (Enter / Left / Right: 1, 2, 5)   Bought here: " + bought + "   Chest " + chestCount + "/" + chestMax;
	}

	public static string GunLabel(ShopGun g, int qty)
	{
		if (qty > 1)
		{
			return g.Label + "  " + qty + " x " + ShopBulkGuns.Money(g.Cents) + " = " + ShopBulkGuns.Money(ShopBulkGuns.Total(g.Cents, qty));
		}
		return g.Label + "  " + ShopBulkGuns.Money(g.Cents);
	}
}
