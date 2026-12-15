using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RDR2;

namespace NemesisSystem;

internal static class P4Post
{
	internal const int KeyP = 80;

	internal const int KeyEnter = 13;

	internal const int KeyBack = 8;

	internal const int KeyEsc = 27;

	internal const int KeyTab = 9;

	internal const int KeyUp = 38;

	internal const int KeyDown = 40;

	private static bool _open;

	private static string _manId;

	private static string _manName;

	private static List<P4PostDest> _dests = new List<P4PostDest>();

	private static int _pick;

	internal static Func<OutfitGangRow, int> PedOf;

	internal const float BoxX = 0.378f;

	internal const float BoxY = 0.214f;

	internal const float BoxW = 0.552f;

	internal const float BoxH = 0.646f;

	internal const float RowH = 0.034f;

	internal const float HeadH = 0.05f;

	internal const float FootH = 0.045f;

	internal const float Pad = 0.01f;

	[SpecialName]
	internal static bool get_IsOpen()
	{
		return _open;
	}

	[SpecialName]
	internal static int get_Pick()
	{
		return _pick;
	}

	[SpecialName]
	internal static int get_Count()
	{
		return _dests.Count;
	}

	internal static int Key(int k)
	{
		if (_open)
		{
			if (!OutfitGang.Page)
			{
				Close();
				return 0;
			}
			switch (k)
			{
			case 9:
				Close();
				return -1;
			case 8:
			case 27:
			case 80:
				Close();
				OutfitGang.Flash("Post up cancelled.");
				NemesisMod.UiSound("BACK");
				return 1;
			case 38:
				if (_dests.Count > 0)
				{
					_pick = ((_pick <= 0) ? (_dests.Count - 1) : (_pick - 1));
					return 1;
				}
				break;
			}
			if (k == 40 && _dests.Count > 0)
			{
				_pick = ((_pick < _dests.Count - 1) ? (_pick + 1) : 0);
				return 1;
			}
			if (k == 13 && _dests.Count > 0)
			{
				Send();
				return 1;
			}
			return 1;
		}
		if (k != 80 || !OutfitGang.Page || OutfitGang.Territory)
		{
			return 0;
		}
		List<OutfitGangRow> rows = OutfitGang._rows;
		int sel = OutfitGang._sel;
		if (rows == null || rows.Count == 0 || sel < 0 || sel >= rows.Count)
		{
			return 0;
		}
		Open(rows[sel]);
		return 1;
	}

	private static int FindPed(OutfitGangRow row)
	{
		try
		{
			Func<int, bool> func = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
			Func<int, string> func2 = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf") as Func<int, string>;
			if (func == null || func2 == null || row == null)
			{
				return 0;
			}
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped ped in allPeds)
			{
				if (!(ped == null))
				{
					int handle = ped.Handle;
					if (func(handle) && string.Equals(func2(handle), row.Name, StringComparison.Ordinal))
					{
						return handle;
					}
				}
			}
		}
		catch
		{
		}
		return 0;
	}

	private static object Bus(string k)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData(k);
		}
		catch
		{
			return null;
		}
	}

	internal static string GateFor(OutfitGangRow row)
	{
		int num = 0;
		try
		{
			num = ((PedOf != null) ? PedOf(row) : FindPed(row));
		}
		catch
		{
			num = 0;
		}
		string text = null;
		string text2 = null;
		string query = null;
		bool captive = false;
		if (num != 0)
		{
			try
			{
				if (Bus("HostageMod.v1.Held") is Func<int, string> func)
				{
					text = func(num);
				}
			}
			catch
			{
			}
			try
			{
				if ((Bus("HostageMod.v1.IsCaptive") ?? Bus("OutfitMod.v1.IsCaptive")) is Func<int, bool> func2)
				{
					captive = func2(num);
				}
			}
			catch
			{
			}
			try
			{
				if (Bus("WoundsMod.v1.BodyState") is Func<int, string> func3)
				{
					text2 = func3(num);
				}
			}
			catch
			{
			}
			try
			{
				if (Bus("WoundsMod.v1.Query") is Func<int, string> func4)
				{
					query = func4(num);
				}
			}
			catch
			{
			}
		}
		string text3 = P4PostRules.Gate(row.State, text, captive, text2, query);
		P4Log.Line("POST gate " + row.Name + " ped=" + num + " state=" + row.State + " held=" + (text ?? "-") + " captive=" + captive + " body=" + (text2 ?? "-") + " -> " + (text3 ?? "ok"));
		return text3;
	}

	internal static void Open(OutfitGangRow row)
	{
		string text = GateFor(row);
		if (text != null)
		{
			OutfitGang.Flash(P4PostRules.GateText(row.Name, text));
			NemesisMod.UiSound("BACK");
			return;
		}
		string text2 = P4Bus.GangCmd("postdests", row.Id);
		if (text2 == null)
		{
			OutfitGang.Flash("Post up from YOUR GANG needs the Outfit update (GangCmd postdests/post). Until then: F2 > More > Post up at...");
			P4Log.Line("POST " + row.Name + ": Outfit has no postdests");
			return;
		}
		List<P4PostDest> list = P4PostRules.ParseDests(text2);
		if (list.Count == 0)
		{
			OutfitGang.Flash((text2.Length > 0) ? text2 : ("No post-up places for " + row.Name + " right now."));
			return;
		}
		_dests = list;
		_pick = 0;
		_open = true;
		_manId = row.Id;
		_manName = row.Name;
		NemesisMod.UiSound("SELECT");
		P4Log.Line("POST picker for " + row.Name + ": " + list.Count + " places");
	}

	private static void Send()
	{
		string manId = _manId;
		string manName = _manName;
		int pick = _pick;
		string label = _dests[pick].Label;
		Close();
		OutfitGangRow outfitGangRow = null;
		foreach (OutfitGangRow row in OutfitGang._rows)
		{
			if (row != null && row.Id == manId)
			{
				outfitGangRow = row;
				break;
			}
		}
		if (outfitGangRow != null)
		{
			string text = GateFor(outfitGangRow);
			if (text != null)
			{
				OutfitGang.Flash(P4PostRules.GateText(manName, text));
				NemesisMod.UiSound("BACK");
				return;
			}
		}
		string text2 = P4Bus.GangCmd("post", P4PostRules.PostArg(manId, pick));
		P4Log.Line("POST " + manName + " -> [" + pick + "] " + label + ": " + (text2 ?? "(no reply)"));
		OutfitGang.Flash((text2 == null) ? "Post up from YOUR GANG needs the Outfit update (GangCmd postdests/post). Until then: F2 > More > Post up at..." : ((text2.Length > 0) ? text2 : (manName + " is riding to " + label + ".")));
		OutfitGang._nextPull = 0;
		NemesisMod.UiSound("SELECT");
	}

	internal static void Close()
	{
		_open = false;
		_dests = new List<P4PostDest>();
		_manId = null;
	}

	[SpecialName]
	internal static int get_MaxRows()
	{
		return Math.Max(1, 16);
	}

	internal static string RowText(P4PostDest d)
	{
		if (!string.IsNullOrEmpty(d.Km))
		{
			return d.Label + "   -   " + d.Km + " km";
		}
		return d.Label;
	}

	internal static void Draw()
	{
		if (!_open)
		{
			return;
		}
		if (!OutfitGang.Page)
		{
			Close();
			return;
		}
		UiDraw.SetDrawOrder(8);
		(int, int, int) selectedText = Theme.SelectedText;
		(int, int, int) text = Theme.Text;
		(int, int, int) dim = Theme.Dim;
		int count = _dests.Count;
		int maxRows = get_MaxRows();
		float num = 0.378f;
		float num2 = 0.214f;
		float num3 = 0.552f;
		float num4 = 0.646f;
		UiDraw.Rect(num, num2, num3, num4, 12, 10, 9, 252);
		UiDraw.Outline(num, num2, num3, num4, 160, 125, 60, 230);
		Theme.Label("POST UP AT...  -  " + (_manName ?? "").ToUpperInvariant(), num + 0.018f, num2 + 0.014f, 0.24f);
		UiDraw.HLine(num + 0.01f, num + num3 - 0.01f, num2 + 0.05f - 0.006f, 120, 95, 55, 220);
		int num5 = Math.Max(0, Math.Min(_pick - maxRows / 2, count - maxRows));
		float num6 = num2 + 0.05f;
		for (int i = num5; i < count && i < num5 + maxRows; i++)
		{
			bool flag = i == _pick;
			if (flag)
			{
				UiDraw.Rect(num + 0.01f, num6, num3 - 0.02f, 0.032f, 196, 64, 52, 255);
			}
			string text2 = RowText(_dests[i]);
			float x = num + 0.02f;
			float y = num6 + 0.004f;
			int r;
			if (!flag)
			{
				(r, _, _) = text;
			}
			else
			{
				(r, _, _) = selectedText;
			}
			UiDraw.Text(text2, x, y, 0.26f, r, flag ? selectedText.Item2 : text.Item2, flag ? selectedText.Item3 : text.Item3);
			num6 += 0.034f;
		}
		if (count > maxRows)
		{
			UiDraw.Text(num5 + 1 + "-" + Math.Min(count, num5 + maxRows) + " of " + count, num + num3 - 0.085f, num2 + 0.016f, 0.2f, dim.Item1, dim.Item2, dim.Item3);
		}
		UiDraw.HLine(num + 0.01f, num + num3 - 0.01f, num2 + num4 - 0.045f + 0.004f, 120, 95, 55, 220);
		UiDraw.Text("Up/Down  Pick     Enter  Send him     P / Backspace  Cancel", num + 0.018f, num2 + num4 - 0.045f + 0.012f, 0.22f, dim.Item1, dim.Item2, dim.Item3);
		UiDraw.SetDrawOrder(7);
	}
}
