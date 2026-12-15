using System.Collections.Generic;

namespace HostageMod;

public static class HostageMenuCore
{
	public static bool Enabled = true;

	public static bool HoldGOpens = false;

	public static bool StepCloserHint = true;

	public const string StepCloserText = "Step closer to tie him.";

	private static readonly HashSet<int> _stepSaid = new HashSet<int>();

	public const float PanelX = 0.018f;

	public const float PanelY = 0.042f;

	public const float PanelW = 0.26f;

	public const float RowH = 0.032f;

	public static readonly int[] PanelRgbA = new int[4] { 48, 48, 48, 200 };

	public static readonly int[] HighlightRgbA = new int[4] { 80, 80, 80, 220 };

	public static readonly int[] TitleRgb = new int[3] { 230, 230, 230 };

	public static readonly int[] TextRgb = new int[3] { 255, 255, 255 };

	public static readonly int[] HintRgb = new int[3] { 180, 180, 180 };

	public static bool HoldOpensPanel(bool enabled)
	{
		if (enabled)
		{
			return HoldGOpens;
		}
		return false;
	}

	public static bool HideCycleList(bool enabled)
	{
		if (enabled)
		{
			return HoldGOpens;
		}
		return false;
	}

	public static bool StepCloserOnce(bool on, bool close, int ped)
	{
		if (!on || close || ped == 0)
		{
			return false;
		}
		if (_stepSaid.Count > 256)
		{
			_stepSaid.Clear();
		}
		return _stepSaid.Add(ped);
	}

	public static bool ShowNumbers(bool enabled)
	{
		return !enabled;
	}

	public static bool UseGreyPanel(bool enabled)
	{
		return enabled;
	}

	public static string PanelTitle(string name, string state)
	{
		return (string.IsNullOrEmpty(name) ? "Hostage" : name) + (string.IsNullOrEmpty(state) ? "" : ("  -  " + state));
	}

	public static string RowLabel(bool showNumbers, int index, string text)
	{
		if (text == null)
		{
			text = "";
		}
		if (!showNumbers)
		{
			return text;
		}
		return ((index < 9) ? (index + 1).ToString() : ((index == 9) ? "0" : "-")) + "  " + text;
	}

	public static string Footer(bool showNumbers)
	{
		if (!showNumbers)
		{
			return "Arrows move, Enter select, Back close";
		}
		return "Up/Down move, Enter select, Back close";
	}
}
