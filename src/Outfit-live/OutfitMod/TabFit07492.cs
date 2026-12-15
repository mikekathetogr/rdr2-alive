using System;

namespace OutfitMod;

// 0.7.492: fit the F2 tab strip inside the panel (see the painter). Picks the widest run of tabs that holds the open tab.
public sealed partial class OutfitScript
{
	// 0.7.503 (Mike 12 Dec 21:34, screenshot: "hud is still fucked up the border is smaller than the rows look at the you fucking thing"):
	// before hiding tabs behind < >, squeeze the gap between tabs so all of them fit inside the border. Returns the stride padding
	// per tab (0.022 = as before), or -1 when even the tightest gap (0.010) can't fit them all (then the 0.7.492 window kicks in).
	// Kill: Outfit.ini TabStripSqueeze=false.
	private float TabPad07503(MenuModel m, float avail)
	{
		int n = m.Tabs.Count;
		if (n == 0)
		{
			return 0.022f;
		}
		float text = 0f;
		for (int i = 0; i < n; i++)
		{
			text += RichText.Width(m.Tabs[i].Name, 0.3f);
		}
		float pad = (avail - 0.004f - text) / (float)n;
		if (pad >= 0.022f)
		{
			return 0.022f;
		}
		if (pad >= 0.010f)
		{
			return pad;
		}
		return -1f;
	}

	private void TabWindow07492(MenuModel m, float avail, out int first, out int last)
	{
		int n = m.Tabs.Count;
		first = 0;
		last = n - 1;
		float[] wd = new float[n];
		float total = 0f;
		for (int i = 0; i < n; i++)
		{
			wd[i] = RichText.Width(m.Tabs[i].Name, 0.3f) + 0.022f;
			total += wd[i];
		}
		if (total <= avail || n == 0)
		{
			return;
		}
		float room = avail - 0.03f;
		int sel = Math.Max(0, Math.Min(n - 1, m.TabIdx));
		first = sel;
		last = sel;
		float used = wd[sel];
		bool grew = true;
		while (grew)
		{
			grew = false;
			if (last + 1 < n && used + wd[last + 1] <= room)
			{
				last++;
				used += wd[last];
				grew = true;
			}
			if (first - 1 >= 0 && used + wd[first - 1] <= room)
			{
				first--;
				used += wd[first];
				grew = true;
			}
		}
	}
}
