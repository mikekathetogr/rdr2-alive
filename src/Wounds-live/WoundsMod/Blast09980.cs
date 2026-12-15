using System;
using System.Globalization;

namespace WoundsMod;

public static class Blast09980
{
	public static bool Scaled = true;

	public static float FarEdgeMult = 0.5f;

	public static float BurnSeverity = 0.6f;

	public static float DistMult(float distM, float edgeM, float farEdgeMult)
	{
		if (distM < 0f || float.IsNaN(distM) || edgeM <= 0f)
		{
			return 1f;
		}
		float num = Math.Max(0.1f, Math.Min(1f, farEdgeMult));
		float num2 = Math.Max(0f, Math.Min(1f, distM / edgeM));
		return 1f - (1f - num) * num2;
	}

	public static void Refine(BlastRule0969.Plan plan, bool fire, float distM, float closeM, float midM, Func<int, int> rnd)
	{
		if (!Scaled || plan == null || plan.Band == BlastRule0969.Band.None)
		{
			return;
		}
		if (fire)
		{
			plan.Items.RemoveAll((BlastRule0969.Item i) => i.Type == WoundType.Fracture || (i.Type == WoundType.Flesh && i.Track == "blast shrapnel") || i.Type == WoundType.Concussion || i.Track == "blast burns");
			plan.Shrapnel = 0;
			plan.Fracture = false;
			plan.GoesDown = false;
			plan.Burns = false;
			int num = ((plan.Band == BlastRule0969.Band.Close) ? 3 : ((plan.Band == BlastRule0969.Band.Mid) ? 1 : 0));
			float severity = Math.Max(0.1f, Math.Min(2f, BurnSeverity));
			for (int j = 0; j < num; j++)
			{
				plan.Items.Add(new BlastRule0969.Item
				{
					Type = WoundType.Flesh,
					Part = ((j == 0) ? BodyPart.Torso : BlastRule0969.FractureParts[Rn(BlastRule0969.FractureParts.Length)]),
					Severity = severity,
					Track = "fire-bottle burns"
				});
			}
			plan.Burns = num > 0;
			return;
		}
		float edgeM = ((plan.Band == BlastRule0969.Band.Close) ? closeM : midM);
		float num2 = DistMult(distM, edgeM, FarEdgeMult);
		foreach (BlastRule0969.Item item in plan.Items)
		{
			if (item.Type == WoundType.Flesh)
			{
				if (item.Track == "blast shrapnel")
				{
					item.Severity = Math.Max(0.1f, item.Severity * num2);
				}
				else if (item.Track == "blast burns")
				{
					item.Severity = Math.Max(0.1f, Math.Min(item.Severity, Math.Max(0.1f, Math.Min(2f, BurnSeverity))));
				}
			}
		}
		int Rn(int n)
		{
			if (n <= 1)
			{
				return 0;
			}
			int num3 = rnd(n);
			if (num3 >= 0)
			{
				if (num3 < n)
				{
					return num3;
				}
				return n - 1;
			}
			return 0;
		}
	}

	public static string CardLine(BlastRule0969.Plan plan, string src, float distM, bool fromDamage, bool fire)
	{
		if (!fire)
		{
			return BlastRule0969.CardLine(plan, src, distM, fromDamage);
		}
		string text = ((distM >= 0f) ? ("~" + distM.ToString("0", CultureInfo.InvariantCulture) + " m") : (fromDamage ? "close by (from the damage)" : "?"));
		if (!plan.Burns)
		{
			return src + " " + text + ": singed, no burn wound";
		}
		int num = 0;
		foreach (BlastRule0969.Item item in plan.Items)
		{
			if (item.Track == "fire-bottle burns")
			{
				num++;
			}
		}
		return src + " " + text + ": burns x" + num + " (seeping)";
	}
}
