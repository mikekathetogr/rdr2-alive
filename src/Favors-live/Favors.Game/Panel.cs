using System.Collections.Generic;

namespace Favors.Game;

internal static class Panel
{
	public const float X = 0.012f;

	public const float Y = 0.1f;

	public const float W = 0.4f;

	public const float LH = 0.024f;

	public static void Draw(string title, List<string> lines, List<PanelRow> rows, int sel, string footer)
	{
		List<string> list = new List<string>();
		foreach (string item in lines ?? new List<string>())
		{
			list.AddRange(Wrap(item, 64));
		}
		float h = (float)(1 + list.Count + (rows?.Count ?? 0) + ((!string.IsNullOrEmpty(footer)) ? 1 : 0)) * 0.024f + 0.03f;
		try
		{
			Gfx.Rect(0.012f, 0.1f, 0.4f, h, 24, 24, 24, 200);
			float num = 0.108f;
			Gfx.Text(title ?? "", 0.02f, num, 0.34f, 235, 235, 235, 255);
			num += 0.028f;
			foreach (string item2 in list)
			{
				Gfx.Text(item2, 0.02f, num, 0.25f, 205, 205, 205, 255);
				num += 0.024f;
			}
			if (rows != null)
			{
				for (int i = 0; i < rows.Count; i++)
				{
					bool flag = i == sel;
					if (flag)
					{
						Gfx.Rect(0.016f, num - 0.002f, 0.39200002f, 0.024f, 90, 90, 90, 220);
					}
					int num2 = (rows[i].Enabled ? (flag ? 255 : 220) : 130);
					Gfx.Text((flag ? "> " : "  ") + rows[i].Label, 0.02f, num, 0.27f, num2, num2, num2, 255);
					num += 0.024f;
				}
			}
			if (!string.IsNullOrEmpty(footer))
			{
				Gfx.Text(footer, 0.02f, num + 0.002f, 0.22f, 160, 160, 160, 255);
			}
		}
		catch
		{
		}
	}

	public static void Hint(string text)
	{
		try
		{
			Gfx.Rect(0.012f, 0.1f, 0.4f, 0.04f, 24, 24, 24, 190);
			Gfx.Text(text, 0.02f, 0.108f, 0.27f, 230, 230, 230, 255);
		}
		catch
		{
		}
	}

	public static List<string> Wrap(string s, int width)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(s))
		{
			return list;
		}
		string[] array = s.Split(' ');
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text.Length > 0 && text.Length + 1 + text2.Length > width)
			{
				list.Add(text);
				text = text2;
			}
			else
			{
				text = ((text.Length == 0) ? text2 : (text + " " + text2));
			}
		}
		if (text.Length > 0)
		{
			list.Add(text);
		}
		return list;
	}
}
