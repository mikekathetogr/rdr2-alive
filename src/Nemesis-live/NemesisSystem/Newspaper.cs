using System.Collections.Generic;

namespace NemesisSystem;

internal sealed class Newspaper
{
	public string Name;

	public string Town;

	public string Date;

	public string ShortDate;

	public string Motto;

	public string Volume;

	public string Number;

	public string PlayerName;

	public string Banner = "LATEST NEWS";

	public string RivalName;

	public string RivalJab;

	public int Day;

	public int Bounty;

	public Article Lead;

	public readonly List<Article> Stories = new List<Article>();

	public readonly List<Article> Local = new List<Article>();

	public readonly List<Article> Territory = new List<Article>();

	public readonly List<string> About = new List<string>();

	public readonly List<string> Wanted = new List<string>();

	public readonly List<string> Wars = new List<string>();

	public readonly List<string> Overheard = new List<string>();

	public readonly List<string> Further = new List<string>();

	public readonly List<string> Ads = new List<string>();

	public readonly List<(string Goods, string Price)> Market = new List<(string, string)>();

	public readonly List<string> Letters = new List<string>();

	public readonly List<(string Name, string Of, string When, string Where, string Until)> Funerals = new List<(string, string, string, string, string)>();

	public readonly List<Plan> FuneralPlans = new List<Plan>();

	public int Layout;

	public readonly HashSet<string> OnFront = new HashSet<string>();

	public bool FrontDrawn;

	public int AboutOnFront;

	public int HeardOnFront;

	public string LeadBody;

	public int LeadShown;

	public bool War
	{
		get
		{
			if (Wars.Count > 0)
			{
				return !Wars[0].StartsWith("The outfits keep");
			}
			return false;
		}
	}
}
