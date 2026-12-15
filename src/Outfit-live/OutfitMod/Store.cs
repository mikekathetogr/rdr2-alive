using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace OutfitMod;

internal static class Store
{
	public static string Dir;

	public static string FilePath;

	public static SaveData Data = new SaveData();

	private static volatile bool _dirty;

	private static int _saving;

	private static int _nextSave;

	public static void Init(string saveDir)
	{
		Dir = ((!string.IsNullOrWhiteSpace(saveDir)) ? saveDir.Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Outfit"));
		try
		{
			Directory.CreateDirectory(Dir);
		}
		catch (Exception ex)
		{
			Log.Error("save folder: " + ex.Message);
		}
		FilePath = Path.Combine(Dir, "outfit.json");
		Data = LoadFile(FilePath) ?? LoadFile(FilePath + ".bak") ?? new SaveData();
		if (Data.Members == null)
		{
			Data.Members = new List<Member>();
		}
		if (Data.SentAway == null)
		{
			Data.SentAway = new List<ExMember>();
		}
		if (Data.Prisoners == null)
		{
			Data.Prisoners = new List<Prisoner>();
		}
		if (Data.Districts == null)
		{
			Data.Districts = new Dictionary<string, DistrictState>();
		}
		if (Data.Intel == null)
		{
			Data.Intel = new List<Intel>();
		}
		if (Data.TreasurySeen == null)
		{
			Data.TreasurySeen = new Dictionary<string, long>();
		}
		if (Data.Hits == null)
		{
			Data.Hits = new Dictionary<string, TownHit>();
		}
		if (Data.NoPost == null)
		{
			Data.NoPost = new List<string>();
		}
		if (Data.NoPostSince == null)
		{
			Data.NoPostSince = new Dictionary<string, long>();
		}
		if (Data.DirtyNext == null)
		{
			Data.DirtyNext = new Dictionary<string, long>();
		}
		if (Data.SentryOff == null)
		{
			Data.SentryOff = new List<string>();
		}
		if (Data.StockUp == null)
		{
			Data.StockUp = new List<string>();
		}
		if (Data.CampGuns == null)
		{
			Data.CampGuns = new List<string>();
		}
		if (Data.CampsSeen == null)
		{
			Data.CampsSeen = new List<string>();
		}
		if (Data.Reports == null)
		{
			Data.Reports = new List<string>();
		}
		if (Data.ReportPlaces == null)
		{
			Data.ReportPlaces = new List<ReportPlace>();
		}
		if (Data.Letters == null)
		{
			Data.Letters = new List<LetterRec>();
		}
		Data.Letters.RemoveAll((LetterRec x) => x == null);
		if (Data.InfSeen == null)
		{
			Data.InfSeen = new List<string>();
		}
		if (Data.TipDone == null)
		{
			Data.TipDone = new List<string>();
		}
		if (Data.Deeds == null)
		{
			Data.Deeds = new List<string>();
		}
		if (Data.RenownSeen == null)
		{
			Data.RenownSeen = new List<string>();
		}
		if (Data.CampCaptives == null)
		{
			Data.CampCaptives = new List<CampCaptive>();
		}
		if (Data.CrewEscorts == null)
		{
			Data.CrewEscorts = new List<CrewEscort>();
		}
		Data.CrewEscorts.RemoveAll((CrewEscort x) => x?.Delivered ?? true);
		if (Data.FuneralRecs == null)
		{
			Data.FuneralRecs = new List<FuneralRec>();
		}
		if (Data.Graves == null)
		{
			Data.Graves = new List<Grave>();
		}
		if (Data.BurialGraves == null)
		{
			Data.BurialGraves = new List<BurialGrave>();
		}
		if (Data.CampTiers == null)
		{
			Data.CampTiers = new Dictionary<string, int>();
		}
		if (Data.CampDamaged == null)
		{
			Data.CampDamaged = new List<string>();
		}
		if (Data.Favours == null)
		{
			Data.Favours = new List<Favour>();
		}
		if (Data.SquadHitLog == null)
		{
			Data.SquadHitLog = new List<string>();
		}
		if (Data.CrewJobLog == null)
		{
			Data.CrewJobLog = new List<string>();
		}
		if (Data.BooksToday == null)
		{
			Data.BooksToday = new Dictionary<string, int>();
		}
		if (Data.BooksLog == null)
		{
			Data.BooksLog = new List<BooksDay>();
		}
		if (Data.PostIds == null)
		{
			Data.PostIds = new Dictionary<string, string>();
		}
		if (Data.RivalRehire == null)
		{
			Data.RivalRehire = new Dictionary<string, List<long>>();
		}
		if (Data.GangSpent == null)
		{
			Data.GangSpent = new Dictionary<string, double>();
		}
		if (Data.HealToday == null)
		{
			Data.HealToday = new Dictionary<string, double>();
		}
		if (Data.HealLoyToday == null)
		{
			Data.HealLoyToday = new Dictionary<string, int>();
		}
		if (Data.Owes == null)
		{
			Data.Owes = new List<string>();
		}
		if (Data.TalkUntil == null)
		{
			Data.TalkUntil = new Dictionary<string, long>();
		}
		if (Data.TalkWhat == null)
		{
			Data.TalkWhat = new Dictionary<string, string>();
		}
		if (Data.GangGoodwill == null)
		{
			Data.GangGoodwill = new Dictionary<string, int>();
		}
		if (Data.Rats == null)
		{
			Data.Rats = new List<Rat>();
		}
		Data.Rats.RemoveAll((Rat r) => r == null);
		if (Data.Debts == null)
		{
			Data.Debts = new List<Debt>();
		}
		Data.Debts.RemoveAll((Debt x) => x == null || string.IsNullOrEmpty(x.Key));
		if (Data.WordBacks == null)
		{
			Data.WordBacks = new List<WordBack>();
		}
		Data.WordBacks.RemoveAll((WordBack x) => x == null);
		if (Data.ReleaseGangToday == null)
		{
			Data.ReleaseGangToday = new Dictionary<string, double>();
		}
		if (Data.WordPends == null)
		{
			Data.WordPends = new List<WordPend>();
		}
		Data.WordPends.RemoveAll((WordPend x) => x == null);
		if (Data.BodyPends == null)
		{
			Data.BodyPends = new List<BodyPend>();
		}
		Data.BodyPends.RemoveAll((BodyPend x) => x == null);
		if (Data.Vacuums == null)
		{
			Data.Vacuums = new Dictionary<string, VacuumRec>();
		}
		if (Data.CampKnown == null)
		{
			Data.CampKnown = new Dictionary<string, CampFind>();
		}
		Data.Favours.RemoveAll((Favour f) => f == null);
		foreach (Member j in Data.Members)
		{
			if (j.Traits == null)
			{
				j.Traits = new List<string>();
			}
		}
		foreach (DistrictState d in Data.Districts.Values)
		{
			if (d != null && d.Shops == null)
			{
				d.Shops = new Dictionary<string, ShopDeal>();
			}
		}
		if (Data.PoleCaptive != null)
		{
			bool already = false;
			foreach (CampCaptive c2 in Data.CampCaptives)
			{
				if (c2 != null && c2.Person != null && c2.Person.Id == Data.PoleCaptive.Id)
				{
					already = true;
					break;
				}
			}
			if (!already)
			{
				Data.CampCaptives.Add(new CampCaptive
				{
					Hold = "pole",
					Slot = 0,
					HeldMin = Data.PoleCaptive.JailedMin,
					Person = Data.PoleCaptive
				});
			}
			Data.PoleCaptive = null;
			_dirty = true;
		}
		for (int i = Data.CampCaptives.Count - 1; i >= 0; i--)
		{
			CampCaptive c = Data.CampCaptives[i];
			if (c == null || c.Person == null || c.Person.Model == 0)
			{
				Data.CampCaptives.RemoveAt(i);
			}
		}
		Log.Info("save: " + FilePath + " members=" + Data.Members.Count + " prisoners=" + Data.Prisoners.Count + " districts=" + Data.Districts.Count + " campCaptives=" + Data.CampCaptives.Count + " favours=" + Data.Favours.Count + " purse=$" + Data.PurseCents / 100);
	}

	private static SaveData LoadFile(string p)
	{
		try
		{
			if (!File.Exists(p))
			{
				return null;
			}
			string t = File.ReadAllText(p, Encoding.UTF8);
			if (string.IsNullOrWhiteSpace(t))
			{
				return null;
			}
			return new JavaScriptSerializer
			{
				MaxJsonLength = int.MaxValue
			}.Deserialize<SaveData>(t);
		}
		catch (Exception ex)
		{
			Log.Error("save load failed (" + p + "): " + ex.Message);
			return null;
		}
	}

	public static void Dirty()
	{
		_dirty = true;
	}

	public static string NewId()
	{
		return "o" + Data.NextId++;
	}

	// 0.7.524: outfit.json (158 KB) was serialized on the game thread every 4 s; now every 20 s. Outfit.ini SlowerSave=false restores 4 s.
	internal static int SaveGapMs07524 = 20000;

	public static void Tick(int now, bool force = false)
	{
		if (!_dirty || (!force && now < _nextSave))
		{
			return;
		}
		_nextSave = now + SaveGapMs07524;
		if (Interlocked.CompareExchange(ref _saving, 1, 0) != 0)
		{
			return;
		}
		_dirty = false;
		string json;
		try
		{
			json = new JavaScriptSerializer
			{
				MaxJsonLength = int.MaxValue
			}.Serialize(Data);
		}
		catch (Exception ex)
		{
			Log.Error("save serialize: " + ex.Message);
			Interlocked.Exchange(ref _saving, 0);
			return;
		}
		if (force)
		{
			Write(json);
			Interlocked.Exchange(ref _saving, 0);
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				Write(json);
			}
			finally
			{
				Interlocked.Exchange(ref _saving, 0);
			}
		});
	}

	private static void Write(string json)
	{
		try
		{
			string tmp = FilePath + ".tmp";
			File.WriteAllText(tmp, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (File.Exists(FilePath))
			{
				File.Copy(FilePath, FilePath + ".bak", overwrite: true);
			}
			if (File.Exists(FilePath))
			{
				File.Replace(tmp, FilePath, null);
			}
			else
			{
				File.Move(tmp, FilePath);
			}
		}
		catch (Exception ex)
		{
			Log.Error("save write: " + ex.Message);
		}
	}
}
