using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NemesisSystem;

public class Acquaintance
{
	public long LastScaredMin { get; set; }

	public string Id { get; set; }

	public string Name { get; set; }

	public string Title { get; set; }

	public int LifeRules { get; set; }

	[JsonIgnore]
	public string FullName
	{
		get
		{
			if (!string.IsNullOrEmpty(Title))
			{
				return Name + " " + Title;
			}
			return Name;
		}
	}

	public uint Model { get; set; }

	public string Town { get; set; }

	public bool Met { get; set; }

	public string Temper { get; set; }

	public int Grudge { get; set; }

	public bool GrudgeSettled { get; set; }

	public bool? SawFace { get; set; }

	public int TimesSeen { get; set; }

	public DateTime FirstSeen { get; set; }

	public DateTime LastSeen { get; set; }

	public DateTime LastDealt { get; set; }

	public DateTime LastSpawned { get; set; }

	public bool Dead { get; set; }

	public string Note { get; set; }

	public int Favours { get; set; }

	public int Fear { get; set; }

	public List<string> Witnessed { get; set; }

	public List<HistoryEntry> Log { get; set; }

	public int Like { get; set; }

	public bool Reported { get; set; }

	public bool KeptQuiet { get; set; }

	public List<string> FavourNotes { get; set; }

	public string Affil { get; set; }

	public long LastGameMin { get; set; }

	public bool Lookout { get; set; }

	public int LastGreetDay { get; set; }

	public bool LikeSpread { get; set; }

	public List<string> Circle { get; set; }

	public int TalkDay { get; set; }

	public float TalkUsed { get; set; }

	public List<string> Talked { get; set; }

	public int TalkDays { get; set; }

	public int TalkDaysAt { get; set; }

	public string YouTold { get; set; }

	public bool Recognized { get; set; }

	public int IntroRules { get; set; }

	public string FirstWhen { get; set; }

	public long LifeNextAt { get; set; }

	public string LifeStory { get; set; }

	public int LifeStep { get; set; }

	public long LifeDueAt { get; set; }

	public string LifeOther { get; set; }

	public string LifeOtherId { get; set; }

	public List<string> LifeLast { get; set; }

	public int TalksSinceAsk { get; set; }

	public int AskEvery { get; set; }

	public List<string> AskedYou { get; set; }

	public Dictionary<string, string> YouSaid { get; set; }

	public int InsultCount { get; set; }

	public List<long> InsultTimes { get; set; }

	public long InsultLast { get; set; }

	public bool InsultSwung { get; set; }

	public bool InsultAnswered { get; set; }

	public long SawAt { get; set; }

	public bool SawCameAt { get; set; }

	public bool SawHarsh { get; set; }

	public bool SawAnswered { get; set; }

	public string FirstPlace { get; set; }

	public string FamilyId { get; set; }

	public string KinRel { get; set; }

	public string KinOfName { get; set; }

	public bool KinHeadF { get; set; }

	public int BornYear { get; set; }

	public bool KinRolled { get; set; }

	public bool KinKnown { get; set; }

	public string KinLost { get; set; }

	public bool KinLostKnows { get; set; }

	public string ErrandTo { get; set; }

	public int ErrandMoney { get; set; }

	public long ErrandAt { get; set; }

	public string ErrandName { get; set; }

	public bool ErrandThanks { get; set; }
}
