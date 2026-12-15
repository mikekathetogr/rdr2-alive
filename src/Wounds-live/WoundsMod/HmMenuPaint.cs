using System;
using System.Collections.Generic;

namespace WoundsMod;

internal sealed class HmMenuPaint
{
	public HmMenuLayout Lay;

	public readonly List<HmMenuQuad> Rects = new List<HmMenuQuad>();

	public readonly List<HmMenuGlyph> Texts = new List<HmMenuGlyph>();

	public static HmMenuPaint Build(string who, string sub, string supplies, IList<string> rawInfo, IList<HmMenuRow> rows, int cursor)
	{
		return Build(who, sub, supplies, rawInfo, rows, cursor, 0.36f, 0.03f, 0.16f, 0.29f, 0.028f, 0.02f, 0.06f, 235, 205, 140);
	}

	public static HmMenuPaint Build(string who, string sub, string supplies, IList<string> rawInfo, IList<HmMenuRow> rows, int cursor, float width, float x, float y, float textScale, float rowH, float marginX, float marginY, int titleR, int titleG, int titleB)
	{
		return Build(who, sub, supplies, rawInfo, rows, cursor, width, x, y, textScale, rowH, marginX, marginY, titleR, titleG, titleB, HmCardStyle.Solid);
	}

	public static HmMenuPaint Build(string who, string sub, string supplies, IList<string> rawInfo, IList<HmMenuRow> rows, int cursor, float width, float x, float y, float textScale, float rowH, float marginX, float marginY, int titleR, int titleG, int titleB, HmCardStyle st)
	{
		if (rawInfo == null)
		{
			rawInfo = new string[0];
		}
		if (rows == null)
		{
			rows = new HmMenuRow[0];
		}
		int count = rows.Count;
		HmMenuLayout hmMenuLayout = HmMenuLayout.Compute(Math.Max(1, count), cursor, 0, width, x, y, textScale, rowH, marginX, marginY);
		List<string> list = new List<string>();
		for (int i = 0; i < rawInfo.Count; i++)
		{
			string[] array = hmMenuLayout.WrapFor(rawInfo[i], hmMenuLayout.BodyScale);
			for (int j = 0; j < array.Length; j++)
			{
				list.Add(hmMenuLayout.CutFor(array[j], hmMenuLayout.BodyScale));
			}
		}
		string s = supplies;
		int num = 0;
		if (CardTextRule.Enabled && supplies != null)
		{
			string[] array2 = hmMenuLayout.WrapFor(supplies, hmMenuLayout.BodyScale);
			if (array2.Length > 1)
			{
				s = array2[0];
				for (int k = 1; k < array2.Length && k <= 2; k++)
				{
					list.Insert(num++, hmMenuLayout.CutFor(array2[k], hmMenuLayout.BodyScale));
				}
			}
		}
		HmMenuLayout hmMenuLayout2 = HmMenuLayout.Compute(count, cursor, list.Count, width, x, y, textScale, rowH, marginX, marginY);
		HmMenuPaint hmMenuPaint = new HmMenuPaint();
		hmMenuPaint.Lay = hmMenuLayout2;
		hmMenuPaint.Rects.Add(new HmMenuQuad(hmMenuLayout2.X, hmMenuLayout2.Y, hmMenuLayout2.W, hmMenuLayout2.H, st.Shade, st.Shade, st.Shade, st.Alpha));
		if (st.Accent)
		{
			hmMenuPaint.Rects.Add(new HmMenuQuad(hmMenuLayout2.X, hmMenuLayout2.Y, hmMenuLayout2.W, hmMenuLayout2.AccentH, 200, 40, 30, 255));
		}
		hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor(who, hmMenuLayout2.TitleScale), hmMenuLayout2.TextX, hmMenuLayout2.TitleY, hmMenuLayout2.TitleScale, titleR, titleG, titleB, 255));
		hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor(sub, hmMenuLayout2.SubScale), hmMenuLayout2.TextX, hmMenuLayout2.SubY, hmMenuLayout2.SubScale, 230, 230, 230, 255));
		hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor(s, hmMenuLayout2.BodyScale), hmMenuLayout2.TextX, hmMenuLayout2.SuppliesY, hmMenuLayout2.BodyScale, 150, 230, 150, 255));
		for (int l = 0; l < list.Count; l++)
		{
			hmMenuPaint.Texts.Add(new HmMenuGlyph(list[l], hmMenuLayout2.TextX, hmMenuLayout2.SuppliesY + hmMenuLayout2.SuppliesH + hmMenuLayout2.InfoH * (float)l, hmMenuLayout2.BodyScale, (l < num) ? 150 : 210, (l < num) ? 230 : 210, (l < num) ? 150 : 210, 255));
		}
		if (count == 0)
		{
			hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor("Nothing to do.", hmMenuLayout2.RowScale), hmMenuLayout2.TextX, hmMenuLayout2.RowsY, hmMenuLayout2.RowScale, 200, 200, 200, 255));
		}
		int visStart = hmMenuLayout2.VisStart;
		int visCount = hmMenuLayout2.VisCount;
		for (int m = visStart; m < visStart + visCount && m < count; m++)
		{
			HmMenuRow hmMenuRow = rows[m];
			bool num2 = m == cursor;
			float y2 = hmMenuLayout2.OptionY(m);
			if (num2)
			{
				hmMenuLayout2.HighlightRect(m, out var hx, out var hy, out var hw, out var hh);
				if (st.Accent)
				{
					hmMenuPaint.Rects.Add(new HmMenuQuad(hx, hy, hw, hh, hmMenuRow.Blocked ? 110 : 190, hmMenuRow.Blocked ? 50 : 40, hmMenuRow.Blocked ? 50 : 30, 240));
				}
				else
				{
					hmMenuPaint.Rects.Add(new HmMenuQuad(hx, hy, hw, hh, hmMenuRow.Blocked ? 110 : 150, hmMenuRow.Blocked ? 50 : 30, hmMenuRow.Blocked ? 50 : 30, st.SelAlpha));
				}
			}
			int num3 = (hmMenuRow.Blocked ? 150 : 255);
			hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor(hmMenuRow.Line, hmMenuLayout2.RowScale), hmMenuLayout2.TextX, y2, hmMenuLayout2.RowScale, num3, num3, num3, 255));
		}
		if (hmMenuLayout2.ShowMore)
		{
			hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor("(" + (cursor + 1) + "/" + count + ")  more with Up / Down", hmMenuLayout2.FooterScale), hmMenuLayout2.TextX, hmMenuLayout2.MoreY, hmMenuLayout2.FooterScale, 170, 170, 170, 255));
		}
		hmMenuPaint.Texts.Add(new HmMenuGlyph(hmMenuLayout2.CutFor("Up/Down   Enter   Backspace", hmMenuLayout2.FooterScale), hmMenuLayout2.TextX, hmMenuLayout2.FooterY, hmMenuLayout2.FooterScale, 190, 190, 190, 255));
		return hmMenuPaint;
	}

	public bool AllInside(out string why)
	{
		why = null;
		if (Lay == null)
		{
			why = "no layout";
			return false;
		}
		float x = Lay.X;
		float y = Lay.Y;
		float num = Lay.X + Lay.W;
		float num2 = Lay.Y + Lay.H;
		for (int i = 0; i < Rects.Count; i++)
		{
			HmMenuQuad hmMenuQuad = Rects[i];
			if (hmMenuQuad.X < x - 0.0005f || hmMenuQuad.Y < y - 0.0005f || hmMenuQuad.X + hmMenuQuad.W > num + 0.0005f || hmMenuQuad.Y + hmMenuQuad.H > num2 + 0.0005f)
			{
				why = "rect " + i + " overflows the card";
				return false;
			}
		}
		for (int j = 0; j < Texts.Count; j++)
		{
			HmMenuGlyph hmMenuGlyph = Texts[j];
			if (hmMenuGlyph.X < x - 0.0005f || hmMenuGlyph.Y < y - 0.0005f)
			{
				why = "text " + j + " origin is outside the card";
				return false;
			}
			if (hmMenuGlyph.X + HmMenuLayout.Measure(hmMenuGlyph.Text, hmMenuGlyph.Scale) > num + 0.0005f)
			{
				why = "text " + j + " past the right edge";
				return false;
			}
		}
		return true;
	}
}
