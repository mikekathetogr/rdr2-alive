using System;

namespace NemesisSystem;

internal static class P4InterroLayoutRules
{
	public const float OldPitch = 0.027f;

	public const float NewPitch = 0.036f;

	public const float Footer = 0.029f;

	public const float HeaderGap = 0.02f;

	public const float SelectAbove = 0.002f;

	public const float OldSelectH = 0.025f;

	public const float MinPitch = 0.03f;

	public static bool Parse(string[] lines)
	{
		bool result = false;
		if (lines == null)
		{
			return result;
		}
		int num = 0;
		bool flag = false;
		bool flag2 = true;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				num = (StartsTalk(text) ? 1 : (StartsMenu(text) ? 2 : 0));
			}
			else
			{
				if (num == 0)
				{
					continue;
				}
				int num2 = text.IndexOf(';');
				if (num2 >= 0)
				{
					text = text.Substring(0, num2).Trim();
				}
				int num3 = text.IndexOf('=');
				if (num3 > 0)
				{
					string text2 = text.Substring(0, num3).Trim().ToLowerInvariant();
					string text3 = text.Substring(num3 + 1).Trim().ToLowerInvariant();
					int num4;
					switch (text3)
					{
					default:
						num4 = ((text3 == "off") ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						num4 = 1;
						break;
					}
					bool flag3 = (byte)num4 != 0;
					if (num == 1 && text2 == "interrolayout")
					{
						result = !flag3;
					}
					if (num == 2 && text2 == "compactrows")
					{
						flag = true;
						flag2 = !flag3;
					}
				}
			}
		}
		if (flag)
		{
			return !flag2;
		}
		return result;
	}

	private static bool StartsMenu(string l)
	{
		if (l.Length < 6)
		{
			return false;
		}
		return l.StartsWith("[Menu]", StringComparison.OrdinalIgnoreCase);
	}

	private static bool StartsTalk(string l)
	{
		if (l.Length < 6)
		{
			return false;
		}
		return l.StartsWith("[Talk]", StringComparison.OrdinalIgnoreCase);
	}

	public static void Panel(float y, float h, int count, float headerBottom, float pitch, out float newY, out float newH, out float row0, out float usedPitch)
	{
		if (count < 0)
		{
			count = 0;
		}
		usedPitch = pitch;
		float num = (float)count * (pitch - 0.027f);
		if (num < 0f)
		{
			num = 0f;
		}
		float num2 = headerBottom + 0.02f;
		float num3 = y - num;
		if (num3 < num2)
		{
			float num4 = y - num2;
			if (num4 < 0f)
			{
				num4 = 0f;
			}
			float num5 = ((count > 0) ? (num4 / (float)count) : 0f);
			usedPitch = 0.027f + num5;
			if (usedPitch < 0.03f && 0.027f + num5 < 0.03f)
			{
				usedPitch = 0.027f + num5;
				if (usedPitch < 0.027f)
				{
					usedPitch = 0.027f;
				}
			}
			num = (float)count * (usedPitch - 0.027f);
			if (num < 0f)
			{
				num = 0f;
			}
			num3 = y - num;
		}
		newY = num3;
		newH = h + num;
		row0 = y + h - 0.029f - (float)count * 0.027f;
	}

	public static float RowY(float row0, int i, float pitch)
	{
		return row0 + (float)i * pitch;
	}

	public static float RemapY(float y, float row0, float pitch, bool on)
	{
		if (!on)
		{
			return y;
		}
		float num = row0 - 0.002f - 0.0005f;
		if (y < num)
		{
			return y;
		}
		return row0 + (y - row0) * (pitch / 0.027f);
	}

	public static float SelectH(float pitch)
	{
		float num = 0.025f * (pitch / 0.027f);
		float num2 = pitch - 0.002f;
		if (num > num2)
		{
			num = num2;
		}
		if (num < 0.025f)
		{
			num = 0.025f;
		}
		return num;
	}

	public static bool RowsOverlap(int count, float pitch, float rowH)
	{
		if (count < 2)
		{
			return false;
		}
		return rowH > pitch + 1E-05f;
	}

	public static bool SpanOverlap(float y1, float h1, float y2, float h2)
	{
		float num = y1 + h1;
		float num2 = y2 + h2;
		float num3 = ((y1 > y2) ? y1 : y2);
		return ((num < num2) ? num : num2) - num3 > 0.0005f;
	}

	public static string Judge(string[] labels, float[] ys, int n, float pitch, float rowH)
	{
		if (n <= 0 || labels == null || ys == null)
		{
			return "FAIL: the interrogation menu did not draw any option rows";
		}
		for (int i = 0; i < n; i++)
		{
			for (int j = i + 1; j < n; j++)
			{
				if (SpanOverlap(ys[i], rowH, ys[j], rowH))
				{
					return "FAIL: option rows overlap (" + labels[i] + " at " + ys[i].ToString("0.000") + " and " + labels[j] + " at " + ys[j].ToString("0.000") + ")";
				}
			}
		}
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		for (int i = 0; i < n; i++)
		{
			string text = ((labels[i] == null) ? "" : labels[i]).ToUpperInvariant();
			if (text.IndexOf("[THREATEN]", StringComparison.Ordinal) >= 0)
			{
				num = i;
			}
			else if (text.IndexOf("LET HIM GO", StringComparison.Ordinal) >= 0 || text.IndexOf("THAT'S ALL", StringComparison.Ordinal) >= 0)
			{
				num2 = i;
			}
			else if (text.IndexOf("WHERE", StringComparison.Ordinal) >= 0 && num3 < 0)
			{
				num3 = i;
			}
			else if (text.IndexOf("PAY HIM", StringComparison.Ordinal) >= 0)
			{
				num4 = i;
			}
		}
		if (num >= 0 && num2 >= 0 && Math.Abs(ys[num] - ys[num2]) < 0.008f)
		{
			return "FAIL: [Threaten] and Let him go share a row (y=" + ys[num].ToString("0.000") + ")";
		}
		if (RowsOverlap(n, pitch, rowH))
		{
			return "FAIL: row height " + rowH.ToString("0.000") + " is taller than pitch " + pitch.ToString("0.000");
		}
		return "PASS: " + n + " interrogation rows, pitch " + pitch.ToString("0.000") + ", no overlaps" + ((num4 >= 0) ? ", Pay him drawn" : "") + ((num >= 0) ? ", [Threaten] drawn" : "") + ((num2 >= 0) ? ", Let him go drawn" : "") + ((num3 >= 0) ? ", WHERE drawn" : "") + ".";
	}
}
