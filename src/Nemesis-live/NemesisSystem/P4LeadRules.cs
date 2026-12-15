using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4LeadRules
{
	public const float HardMaxM = 1500f;

	public const float MinCapM = 100f;

	public const string Far = "somewhere far off, out of your country";

	public static float Cap(float m)
	{
		if (!(m > 1500f))
		{
			if (!(m < 100f))
			{
				return m;
			}
			return 100f;
		}
		return 1500f;
	}

	public static float Dist(float ax, float ay, float bx, float by)
	{
		double num = ax - bx;
		double num2 = ay - by;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	public static bool TooFar(bool enabled, float maxM, float rx, float ry, float tx, float ty)
	{
		if (!enabled)
		{
			return false;
		}
		return Dist(rx, ry, tx, ty) > Cap(maxM);
	}

	public static int Nearest(bool enabled, float maxM, float px, float py, float[] xs, float[] ys)
	{
		if (xs == null || ys == null)
		{
			return -1;
		}
		if (!enabled)
		{
			if (xs.Length == 0)
			{
				return -1;
			}
			return 0;
		}
		int result = -1;
		float num = float.MaxValue;
		float num2 = Cap(maxM);
		for (int i = 0; i < xs.Length && i < ys.Length; i++)
		{
			float num3 = Dist(px, py, xs[i], ys[i]);
			if (num3 <= num2 && num3 < num)
			{
				num = num3;
				result = i;
			}
		}
		return result;
	}

	private static bool No(string v)
	{
		switch (v)
		{
		default:
			return v == "off";
		case "false":
		case "0":
		case "no":
			return true;
		}
	}

	public static P4LeadCfg Parse(string[] lines)
	{
		P4LeadCfg p4LeadCfg = new P4LeadCfg();
		if (lines == null)
		{
			return p4LeadCfg;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[Leads]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
					string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					float result;
					if (text2 == "maxdistenabled")
					{
						p4LeadCfg.Enabled = !No(text3);
					}
					else if (text2 == "maxleaddistm" && float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						p4LeadCfg.MaxM = Cap(result);
					}
				}
			}
		}
		return p4LeadCfg;
	}

	public static string Scrub(string text, string[] labels)
	{
		if (string.IsNullOrEmpty(text) || labels == null)
		{
			return text;
		}
		string text2 = text;
		bool flag = false;
		foreach (string text3 in labels)
		{
			if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
			{
				int num = text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase);
				while (num >= 0)
				{
					string text4 = text2.Substring(num, text3.Length);
					string text5 = ((text4 == text4.ToUpperInvariant() && text4 != text4.ToLowerInvariant()) ? "somewhere far off, out of your country".ToUpperInvariant() : "somewhere far off, out of your country");
					text2 = text2.Substring(0, num) + text5 + text2.Substring(num + text3.Length);
					flag = true;
					num = text2.IndexOf(text3, num + text5.Length, StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		if (flag || text2.IndexOf("somewhere far off, out of your country", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			text2 = text2.Replace(" Marked on your map.", " Too far off to mark.").Replace("Marked on your map.", "Too far off to mark.");
			text2 = text2.Replace("MARKED ON YOUR MAP", "TOO FAR OFF TO MARK");
		}
		return text2;
	}
}
