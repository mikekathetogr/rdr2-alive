using System.Linq;

namespace WoundsMod;

public sealed class KCell
{
	public string Id;

	public string Key;

	public string Press;

	public string Owner;

	public string Action;

	public string[] Bodies;

	public string[] Controls;

	public string[] Players;

	public bool Match(string b, string c, string p, string k, string pr)
	{
		if (Key == k && (Press == "any" || Press == pr) && (Players.Contains("any") || Players.Contains(p)) && (Bodies.Contains("any") || Bodies.Contains(b)))
		{
			if (!Controls.Contains("any"))
			{
				return Controls.Contains(c);
			}
			return true;
		}
		return false;
	}
}
