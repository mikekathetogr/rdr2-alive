using System;
using System.Collections.Generic;

namespace OutfitMod;

public sealed class SaveData
{
	public Dictionary<string, double> TurfCarry = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, double> TurfHourSum07535 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, int> TurfHourN07535 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	public long TurfHourLast07535;

	public bool NorwoodBack07537;

	public Dictionary<string, long> PushDue07536 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, string> PushBy07536 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, long> PushLast07536 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, object> squads;

	public bool DeathGunsRepaired;

	public int HealChoice;

	public int CrewPriority;

	public bool CrewKillAll;

	public List<string> GunChest = new List<string>();

	public bool HandGunsRule;

	public bool ArmOneRuleDone;

	public long LastDayTickKey;

	public PlayerWagon Wagon;

	public long WagonReadyMin;

	public SquadHitJob SquadHit;

	public long SquadHitReadyMin;

	public List<string> SquadHitLog = new List<string>();

	public List<SquadHitJob> SquadHits = new List<SquadHitJob>();

	public Dictionary<string, long> SquadHitReadyBy = new Dictionary<string, long>();

	public CrewFavourJob CrewJob;

	public long CrewJobReadyMin;

	public List<string> CrewJobLog = new List<string>();

	public List<CrewFavourJob> CrewJobs = new List<CrewFavourJob>();

	public Dictionary<string, long> CrewRestBy = new Dictionary<string, long>();

	public Dictionary<string, int> BooksToday = new Dictionary<string, int>();

	public int BooksStartCents;

	public bool BooksStarted;

	public List<BooksDay> BooksLog = new List<BooksDay>();

	public int Version = 1;

	public List<Member> Members = new List<Member>();

	public List<ExMember> SentAway = new List<ExMember>();

	public List<Prisoner> Prisoners = new List<Prisoner>();

	public Dictionary<string, DistrictState> Districts = new Dictionary<string, DistrictState>();

	public List<Intel> Intel = new List<Intel>();

	public int PurseCents;

	public long LastDay;

	public long LastHourKey;

	public int NextId = 1;

	public Dictionary<string, long> TreasurySeen = new Dictionary<string, long>();

	public List<string> CampsSeen = new List<string>();

	public bool CampsSeeded;

	public bool TreasurySeeded;

	public bool StarterKitGiven;

	public int TotalCutCents;

	public int TimesFallen;

	public List<string> Reports = new List<string>();

	public List<LetterRec> Letters = new List<LetterRec>();

	// 0.7.500: every standing change with each gang (newest last, max 300)
	public List<GangHistRec> GangHistory = new List<GangHistRec>();

	public List<string> InfSeen = new List<string>();

	public List<string> TipDone = new List<string>();

	public List<ReportPlace> ReportPlaces = new List<ReportPlace>();

	public bool CampSet;

	public float CampX;

	public float CampY;

	public float CampZ;

	public float CampH;

	public bool PlayerVest;

	public Prisoner PoleCaptive;

	public List<CampCaptive> CampCaptives = new List<CampCaptive>();

	public List<CrewEscort> CrewEscorts = new List<CrewEscort>();

	public long LastMealMin;

	public int Renown;

	public int OwedCents;

	public int UpkeepPaidCents;

	public string LastDeed;

	public List<string> Deeds = new List<string>();

	public List<string> RenownSeen = new List<string>();

	public List<Favour> Favours = new List<Favour>();

	public Dictionary<string, string> PostIds = new Dictionary<string, string>();

	public long FavourDay;

	public long LastFavourMin;

	public int FavoursToday;

	public int VolunteersToday;

	public int FavoursDone;

	public int FavoursFailed;

	public Dictionary<string, SightState> OnSight = new Dictionary<string, SightState>();

	public List<string> AtWar = new List<string>();

	public string WorldSeededAt;

	public long LastTurnMin;

	public string WorldSeedV3At;

	public string WorldSeedV2At;

	public List<string> SeedBefore = new List<string>();

	public List<string> SeedAfter = new List<string>();

	public bool GunResetDone;

	public string GunResetAt;

	public bool GunsBackDone;

	public string GunsBackAt;

	public string TrackLead;

	public int CampCashCents;

	public int CellarLevel07539;

	public List<string> CampGuns = new List<string>();

	public long RatBoostUntilMin;

	public int OpiumRaw;

	public int OpiumCutting;

	public int OpiumStock;

	public long OpiumCutDueMin;

	public Dictionary<string, int> OpiumAt = new Dictionary<string, int>();

	public OpiumWagonTrip OpiumTrip;

	public List<FuneralRec> FuneralRecs = new List<FuneralRec>();

	public List<Grave> Graves = new List<Grave>();

	public bool FuneralSeeded;

	public List<BurialGrave> BurialGraves = new List<BurialGrave>();

	public Dictionary<string, int> CampTiers = new Dictionary<string, int>();

	public List<string> CampDamaged = new List<string>();

	public int UpgUnpaidDays;

	public int WageUnpaidDays;

	public Dictionary<string, int> RivalChest = new Dictionary<string, int>();

	public List<RivalFamily> Families = new List<RivalFamily>();

	public List<CaravanTip> Caravans = new List<CaravanTip>();

	public Dictionary<string, long> Infight = new Dictionary<string, long>();

	public Defector Defector;

	public List<string> ExchangeOffered = new List<string>();

	public long SnowSeenDay;

	public List<string> ArmsStock = new List<string>();

	public List<string> MoneyChron = new List<string>();

	public float UpgCampX;

	public float UpgCampY;

	public int CampMeds;

	public List<OwnedBiz> Businesses = new List<OwnedBiz>();

	public List<SafeHouse> Houses = new List<SafeHouse>();

	public Dictionary<string, long> TributePaid = new Dictionary<string, long>();

	public Dictionary<string, long> PushQuiet = new Dictionary<string, long>();

	public Dictionary<string, long> FamilyWarned = new Dictionary<string, long>();

	public long CaptiveDay;

	public Dictionary<string, double> GangStanding = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public long CampRaidLastMin;

	public long CampRaidLastCheckMin;

	public Dictionary<string, CampFind> CampKnown = new Dictionary<string, CampFind>();

	public bool CampKnownSeeded;

	public long CampFindDay;

	public Dictionary<string, TownHit> Hits = new Dictionary<string, TownHit>();

	public List<string> NoPost = new List<string>();

	public List<string> WaveOn = new List<string>();

	public Dictionary<string, int> WaveCnt = new Dictionary<string, int>();

	public Dictionary<string, double> WaveT = new Dictionary<string, double>();

	public Dictionary<string, long> WaveDue = new Dictionary<string, long>();

	public Dictionary<string, long> WaveLast = new Dictionary<string, long>();

	public Dictionary<string, long> Foothold = new Dictionary<string, long>();

	public Dictionary<string, string> WaveGang = new Dictionary<string, string>();

	public Dictionary<string, long> RepostFrom = new Dictionary<string, long>();

	public Dictionary<string, double> PresOff = new Dictionary<string, double>();

	public Dictionary<string, long> NoPostSince = new Dictionary<string, long>();

	public Dictionary<string, long> DirtyNext = new Dictionary<string, long>();

	public List<string> SentryOff = new List<string>();

	public List<string> StockUp = new List<string>();

	public Dictionary<string, List<long>> RivalRehire = new Dictionary<string, List<long>>();

	public Dictionary<string, double> GangSpent = new Dictionary<string, double>();

	public long ParityDay;

	public Dictionary<string, VacuumRec> Vacuums = new Dictionary<string, VacuumRec>();

	public long HealDay;

	public Dictionary<string, double> HealToday = new Dictionary<string, double>();

	public Dictionary<string, int> HealLoyToday = new Dictionary<string, int>();

	public List<string> Owes = new List<string>();

	public Dictionary<string, long> TalkUntil = new Dictionary<string, long>();

	public Dictionary<string, string> TalkWhat = new Dictionary<string, string>();

	public Dictionary<string, int> GangGoodwill = new Dictionary<string, int>();

	public List<Rat> Rats = new List<Rat>();

	public List<Debt> Debts = new List<Debt>();

	public List<WordBack> WordBacks = new List<WordBack>();

	public Dictionary<string, double> ReleaseGangToday = new Dictionary<string, double>();

	public long ReleaseDay;

	public List<WordPend> WordPends = new List<WordPend>();

	public List<BodyPend> BodyPends = new List<BodyPend>();

	public Save0780 V80;

	public Save0781 V81;

	public CrewRatSave CrewRat;

	public Save07426 Dip;

	public Save07427 DipFx;

	public SaveAlly07427 Ally;

	public bool LassoKnifeRestored;
}
