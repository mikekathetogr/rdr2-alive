using System;
using System.Collections.Generic;
using System.Diagnostics;
using RDR2.Native;

namespace OutfitMod;

// 0.7.534 (Mike 13 Dec 01:27 Q10: "not all the businesses pay protection. hotel barber etc. scan all the businesses").
// The protection list was 31 hand-picked shopkeeper models. Now, once per session, Outfit builds every likely business
// model name (town x trade x _01.._03: barber, hotel, stable, bank, post office, train station, undertaker, photo studio,
// tailor, fence, trapper, saloon, blacksmith, dentist, plus the stores/guns/butchers/barkeeps of every town) and asks the
// GAME which of them really exist (IS_MODEL_VALID). Every real one becomes a business you can ask for protection and
// rivals can contest, the same as the old five. Names that don't exist are never used. The found list goes to Outfit.log
// as [BIZSCAN]. Kill switch: Outfit.ini AllBusinesses=false.
public sealed partial class OutfitScript
{
	private static readonly string[] BizTowns07534 = new string[17]
	{
		"Val", "Rhd", "Sd", "Blw", "Str", "Tum", "Arm", "Asb", "Nbx", "Vht", "Wal", "Lag", "Biv", "Emr", "Tlj", "Mac", ""
	};

	private static readonly (string trade, string kind)[] BizTrades07534 = new(string, string)[32]
	{
		("Barber", "barber"), ("HotelOwner", "hotel"), ("HotelClerk", "hotel"), ("Hotel", "hotel"),
		("StableHand", "stable"), ("StableOwner", "stable"), ("StableMaster", "stable"), ("Stable", "stable"),
		("BankManager", "bank"), ("BankGreet", "bank"), ("BankTeller", "bank"), ("Teller", "bank"),
		("PostMaster", "post office"), ("PostOffice", "post office"),
		("TrainStationWorker", "train station"), ("StationMaster", "train station"), ("TicketAgent", "train station"),
		("Undertaker", "undertaker"), ("Photographer", "photo studio"), ("Tailor", "tailor"), ("Fence", "fence"),
		("Trapper", "trapper"), ("SaloonOwner", "saloon"), ("Blacksmith", "blacksmith"), ("Dentist", "dentist"),
		("GenStoreOwner", "general store"), ("GeneralStoreOwner", "general store"), ("Gunsmith", "gunsmith"),
		("Butcher", "butcher"), ("Bartender", "barkeep"), ("Doctor", "doctor"), ("Sheriff", null)
	};

	private static readonly string[] BizPrefix07534 = new string[4] { "U_M_M_", "U_M_O_", "U_F_M_", "U_F_O_" };

	private static bool _bizScanned07534;

	internal static bool AllBusinesses07534 = true;

	private static void BizScan07534(Dictionary<uint, string> d)
	{
		if (_bizScanned07534)
		{
			return;
		}
		_bizScanned07534 = true;
		Stopwatch sw = Stopwatch.StartNew();
		List<string> found = new List<string>();
		int tried = 0;
		foreach (string pre in BizPrefix07534)
		{
			foreach (string town in BizTowns07534)
			{
				foreach ((string, string) t in BizTrades07534)
				{
					if (t.Item2 == null)
					{
						continue;
					}
					for (int n = 1; n <= 3; n++)
					{
						string name = pre + town + t.Item1 + "_0" + n;
						uint h = N.Hash2(name);
						tried++;
						if (d.ContainsKey(h))
						{
							continue;
						}
						bool ok = false;
						try
						{
							ok = STREAMING.IS_MODEL_VALID(h);
						}
						catch
						{
						}
						if (ok)
						{
							d[h] = t.Item2;
							found.Add(name.ToUpperInvariant() + "=" + t.Item2);
						}
					}
				}
			}
		}
		Log.Info("[BIZSCAN] asked the game about " + tried + " business model names in " + sw.ElapsedMilliseconds + " ms: " + found.Count + " real ones added to protection (" + d.Count + " in all): " + string.Join(", ", found));
	}
}
