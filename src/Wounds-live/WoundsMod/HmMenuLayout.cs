using System;
using System.Collections.Generic;

namespace WoundsMod;

internal sealed class HmMenuLayout
{
	public const float DefaultWidth = 0.36f;

	public const float DefaultTextScale = 0.29f;

	public const float DefaultRowH = 0.028f;

	public const float DefaultX = 0.03f;

	public const float DefaultY = 0.16f;

	public const float DefaultMarginX = 0.02f;

	public const float DefaultMarginY = 0.06f;

	public const float MinWidth = 0.18f;

	public const float MaxWidth = 0.4f;

	public const float CentreX = 0.5f;

	public const float CentreY = 0.5f;

	public const float CentreClear = 0.02f;

	public const float TextPad = 0.012f;

	public const float CharWidthFactor = 0.024f;

	public float X;

	public float Y;

	public float W;

	public float H;

	public float TitleScale;

	public float SubScale;

	public float BodyScale;

	public float RowScale;

	public float FooterScale;

	public float PadTop;

	public float TitleH;

	public float SubH;

	public float SuppliesH;

	public float InfoH;

	public float GapH;

	public float RowH;

	public float HighlightH;

	public float MoreH;

	public float FooterH;

	public float AccentH;

	public int ItemCount;

	public int Cursor;

	public int InfoCount;

	public int VisStart;

	public int VisCount;

	public bool ShowMore;

	public float TextX => X + 0.012f;

	public float TextRight => X + W - 0.012f;

	public float TextMaxW => Math.Max(0.08f, W - 0.024f);

	public float TitleY => Y + PadTop;

	public float SubY => TitleY + TitleH;

	public float SuppliesY => SubY + SubH;

	public float RowsY => SuppliesY + SuppliesH + InfoH * (float)InfoCount + GapH;

	public float MoreY => RowsY + RowH * (float)VisCount;

	public float FooterY => Y + H - FooterH;

	public bool CoversCentre => Contains(0.5f, 0.5f);

	public bool IsOnRight => X >= 0.5f;

	public bool IsTopLeft
	{
		get
		{
			if (X + W <= 0.5005f)
			{
				return Y + H * 0.25f <= 0.5f;
			}
			return false;
		}
	}

	public bool Contains(float px, float py)
	{
		if (px >= X && px <= X + W && py >= Y)
		{
			return py <= Y + H;
		}
		return false;
	}

	public float OptionY(int absIndex)
	{
		return RowsY + RowH * (float)(absIndex - VisStart);
	}

	public bool OptionVisible(int absIndex)
	{
		if (absIndex >= VisStart)
		{
			return absIndex < VisStart + VisCount;
		}
		return false;
	}

	public void HighlightRect(int absIndex, out float hx, out float hy, out float hw, out float hh)
	{
		hx = X + 0.006f;
		hy = OptionY(absIndex) - 0.003f;
		hw = W - 0.012f;
		hh = HighlightH;
	}

	public bool HighlightInsidePanel(int absIndex)
	{
		HighlightRect(absIndex, out var hx, out var hy, out var hw, out var hh);
		if (hx >= X && hy >= Y && hx + hw <= X + W + 0.0005f)
		{
			return hy + hh <= Y + H + 0.0005f;
		}
		return false;
	}

	public static float CharW(float scale)
	{
		return Math.Max(0.0045f, scale * 0.024f);
	}

	public int Chars(float scale)
	{
		int val = (int)(TextMaxW / CharW(scale));
		return Math.Max(12, val);
	}

	public static float Measure(string s, float scale)
	{
		if (string.IsNullOrEmpty(s))
		{
			return 0f;
		}
		int num = 0;
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] != '~')
			{
				num++;
			}
		}
		return (float)num * CharW(scale);
	}

	public bool Fits(string s, float scale)
	{
		return TextX + Measure(s, scale) <= TextRight + 0.0005f;
	}

	public string CutFor(string s, float scale)
	{
		return Cut(s, Chars(scale));
	}

	public string[] WrapFor(string s, float scale)
	{
		return Wrap(s, Chars(scale));
	}

	public static string Cut(string s, int n)
	{
		if (s == null)
		{
			return "";
		}
		if (n < 2)
		{
			n = 2;
		}
		if (CardTextRule.Enabled)
		{
			if (s.Length > n)
			{
				return s.Substring(0, Math.Max(1, n - 3)).TrimEnd(' ', ',') + "...";
			}
			return s;
		}
		if (s.Length > n)
		{
			return s.Substring(0, n - 1) + "~";
		}
		return s;
	}

	public static string[] Wrap(string s, int n)
	{
		if (s == null)
		{
			return new string[1] { "" };
		}
		if (n < 2)
		{
			n = 2;
		}
		if (s.Length <= n)
		{
			return new string[1] { s };
		}
		List<string> list = new List<string>();
		int i = 0;
		while (i < s.Length)
		{
			for (; i < s.Length && s[i] == ' '; i++)
			{
			}
			if (i >= s.Length)
			{
				break;
			}
			if (s.Length - i <= n)
			{
				list.Add(s.Substring(i));
				break;
			}
			int num = n;
			int num2 = (CardTextRule.Enabled ? CardTextRule.PhraseBreak(s, i, n) : (-1));
			if (num2 > i)
			{
				list.Add(s.Substring(i, num2 - i));
				i = num2;
				continue;
			}
			int num3 = s.LastIndexOf(' ', i + num - 1, num);
			if (num3 >= i)
			{
				num = num3 - i;
				if (num <= 0)
				{
					num = n;
				}
			}
			list.Add(s.Substring(i, num));
			i += num;
		}
		if (list.Count != 0)
		{
			return list.ToArray();
		}
		return new string[1] { "" };
	}

	public static string TitleLine(string name, string state, bool hostage, bool self)
	{
		if (self)
		{
			return "YOURSELF";
		}
		bool num = !string.IsNullOrWhiteSpace(name);
		string text = (string.IsNullOrWhiteSpace(state) ? "WOUNDED" : state.Trim());
		if (!num)
		{
			if (text == "WOUNDED")
			{
				text = "WOUNDED MAN";
			}
			else if (text == "STABILIZED")
			{
				text = "STABILIZED MAN";
			}
		}
		string text2 = (num ? (name.Trim().ToUpperInvariant() + "  -  " + text) : text);
		if (hostage)
		{
			text2 += "  (HOSTAGE)";
		}
		return text2;
	}

	public static string StateLabel(bool self, bool dead, bool stabilized, string deadHeadline)
	{
		if (self)
		{
			return "YOURSELF";
		}
		if (dead)
		{
			if (!string.IsNullOrEmpty(deadHeadline))
			{
				return deadHeadline;
			}
			return "DEAD";
		}
		if (!stabilized)
		{
			return "WOUNDED";
		}
		return "STABILIZED";
	}

	public static HmMenuLayout Compute(int itemCount, int cursor, int infoLines)
	{
		return Compute(itemCount, cursor, infoLines, 0.36f, 0.03f, 0.16f, 0.29f, 0.028f, 0.02f, 0.06f);
	}

	public static HmMenuLayout Compute(int itemCount, int cursor, int infoLines, float width, float x, float y, float textScale, float rowH, float marginX, float marginY)
	{
		itemCount = Math.Max(0, itemCount);
		infoLines = Math.Max(0, infoLines);
		if (cursor < 0)
		{
			cursor = 0;
		}
		if (itemCount > 0 && cursor >= itemCount)
		{
			cursor = itemCount - 1;
		}
		width = Clamp(width, 0.18f, 0.4f);
		textScale = Clamp(textScale, 0.22f, 0.5f);
		rowH = Clamp(rowH, 0.022f, 0.05f);
		marginX = Clamp(marginX, 0.005f, 0.08f);
		marginY = Clamp(marginY, 0.02f, 0.12f);
		HmMenuLayout hmMenuLayout = new HmMenuLayout();
		hmMenuLayout.W = width;
		hmMenuLayout.TitleScale = Clamp(textScale + 0.02f, 0.22f, 0.5f);
		if (textScale <= 0.35f && hmMenuLayout.TitleScale > 0.35f)
		{
			hmMenuLayout.TitleScale = 0.35f;
		}
		hmMenuLayout.SubScale = hmMenuLayout.TitleScale;
		hmMenuLayout.BodyScale = Clamp(textScale - 0.02f, 0.22f, 0.5f);
		hmMenuLayout.RowScale = textScale;
		hmMenuLayout.FooterScale = Clamp(textScale - 0.01f, 0.22f, 0.5f);
		hmMenuLayout.PadTop = 0.006f;
		hmMenuLayout.TitleH = Math.Max(0.028f, hmMenuLayout.TitleScale * 0.11f);
		hmMenuLayout.SubH = Math.Max(0.022f, hmMenuLayout.SubScale * 0.085f);
		hmMenuLayout.SuppliesH = hmMenuLayout.SubH;
		hmMenuLayout.InfoH = Math.Max(0.018f, hmMenuLayout.BodyScale * 0.075f);
		hmMenuLayout.GapH = 0.008f;
		hmMenuLayout.RowH = rowH;
		hmMenuLayout.HighlightH = Math.Max(0.018f, rowH - 0.002f);
		hmMenuLayout.MoreH = 0.022f;
		hmMenuLayout.FooterH = 0.03f;
		hmMenuLayout.AccentH = 0.004f;
		hmMenuLayout.ItemCount = itemCount;
		hmMenuLayout.Cursor = cursor;
		hmMenuLayout.InfoCount = infoLines;
		int num = itemCount;
		int num2 = Math.Min(9, Math.Max(1, (num == 0) ? 1 : num));
		float num3 = 1f - marginY - 0.03f;
		while (num2 > 3 && HeightOf(hmMenuLayout, infoLines, num2, num > num2) > num3)
		{
			num2--;
		}
		while (num2 > 3 && HeightOf(hmMenuLayout, infoLines, num2, num > num2) > num3)
		{
			num2--;
		}
		hmMenuLayout.VisCount = num2;
		hmMenuLayout.ShowMore = num > num2;
		hmMenuLayout.VisStart = ((num != 0) ? Math.Max(0, Math.Min(cursor - num2 / 2, num - num2)) : 0);
		hmMenuLayout.H = HeightOf(hmMenuLayout, infoLines, num2, hmMenuLayout.ShowMore);
		if (x < 0f)
		{
			hmMenuLayout.X = 1f - marginX - hmMenuLayout.W;
		}
		else
		{
			hmMenuLayout.X = Clamp(x, 0f, Math.Max(0f, 1f - marginX - hmMenuLayout.W));
		}
		if (y < 0f)
		{
			hmMenuLayout.Y = 1f - marginY - hmMenuLayout.H;
		}
		else
		{
			hmMenuLayout.Y = y;
		}
		if (hmMenuLayout.Y < 0.03f)
		{
			hmMenuLayout.Y = 0.03f;
		}
		if (hmMenuLayout.Y + hmMenuLayout.H > 0.98f)
		{
			hmMenuLayout.Y = Math.Max(0.03f, 0.98f - hmMenuLayout.H);
		}
		if (hmMenuLayout.Contains(0.5f, 0.5f))
		{
			hmMenuLayout.X = 0.52f;
			if (hmMenuLayout.X + hmMenuLayout.W > 1f - marginX)
			{
				hmMenuLayout.X = 1f - marginX - hmMenuLayout.W;
			}
			if (hmMenuLayout.X < 0f)
			{
				hmMenuLayout.X = 0f;
			}
		}
		return hmMenuLayout;
	}

	private static float HeightOf(HmMenuLayout L, int info, int vis, bool more)
	{
		return L.PadTop + L.TitleH + L.SubH + L.SuppliesH + L.InfoH * (float)info + L.GapH + L.RowH * (float)vis + (more ? L.MoreH : 0f) + L.FooterH;
	}

	public static float Clamp(float v, float lo, float hi)
	{
		if (v < lo)
		{
			return lo;
		}
		if (v > hi)
		{
			return hi;
		}
		return v;
	}
}
