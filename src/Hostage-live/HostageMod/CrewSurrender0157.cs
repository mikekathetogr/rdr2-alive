namespace HostageMod;

// 0.6.157 (Mike 13 Dec 01:50 Q21: "who gave up to my guy just now and why?" on "He gives up to Alpheus Holcomb [grit 14 < 55]").
// A man who gives up to your crew is named by what he is ("A lawman", "A man"), never "He", and the reason is plain words
// with no grit numbers. While the crew man he gave up to stands within 25 m of him, he stays held even if you walk away.
// Kill switch: Hostage.ini [Surrender] CrewSurrenderPlain=false.
public partial class HostageScript
{
	internal static bool CrewSurrenderPlain0157 = true;

	internal static bool LawAlwaysArrest0158 = true;

	internal static string PlainWhy0157(string why)
	{
		string w = (why ?? "").ToLowerInvariant();
		if (w.Contains("hurt") || w.Contains("wound") || w.Contains("bleed"))
		{
			return "he's badly hurt";
		}
		return "outnumbered, no backup near him";
	}
}