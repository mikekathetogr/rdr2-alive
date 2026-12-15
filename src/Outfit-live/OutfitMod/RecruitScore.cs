using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class RecruitScore
{
	internal sealed class Weights
	{
		public int Threshold = 45;

		public int BaseOffset;

		public float LikeWeight = 0.25f;

		public float FearWeight = 0.25f;

		public float GrudgeWeight = 0.33f;

		public int RivalGangMalus = 8;

		public int PerOwnedDistrict = 3;

		public int PerRenownTier = 5;

		public int StrangerMalus = 10;

		public int WritheBonus = 10;

		public int PrisonerAskBonus = 5;

		public int BraveMod = 5;

		public float PerDollar = 0.1f;

		public int MoneyMax = 10;
	}

	internal sealed class Inputs
	{
		public string Path = "?";

		public string Name;

		public string Temper;

		public string Faction;

		public string Town;

		public int TemperBase = 40;

		public int Like;

		public int Fear;

		public int Grudge;

		public int OwnedDistricts;

		public int RespectMod;

		public int RenownTier;

		public int HonorMod;

		public int CaptiveMod;

		public int PrisonerAsked;

		public int OverCapMalus;

		public double PurseDollars;

		public bool Known;

		public bool RivalGang;

		public bool Writhe;

		public bool Brave;

		public bool Willing;

		public bool CountMoney;
	}

	internal sealed class Verdict
	{
		public int Score;

		public int Need;

		public bool Joins;

		public List<(string t, int v)> Parts = new List<(string, int)>();

		public string Line(int top)
		{
			IEnumerable<string> mods = from p in (from p in Parts.Skip(1)
					where p.v != 0
					orderby (!Joins) ? p.v : (-p.v)
					select p).Take(Math.Max(1, top))
				select p.t + " " + ((p.v > 0) ? "+" : "") + p.v;
			return "score " + Score + " vs " + Need + " needed" + (mods.Any() ? (": " + string.Join(", ", mods)) : "");
		}

		public string All()
		{
			return "score " + Score + " vs " + Need + " | " + string.Join(", ", Parts.Select(((string t, int v) p) => p.t + " " + ((p.v > 0) ? "+" : "") + p.v));
		}
	}

	internal static Verdict Compute(Inputs i, Weights w)
	{
		Verdict v = new Verdict
		{
			Need = w.Threshold
		};
		Add("his nerve (" + (i.Temper ?? "?") + ")", i.TemperBase + w.BaseOffset);
		if (i.Like != 0)
		{
			Add(((i.Like > 0) ? "likes you" : "dislikes you") + " (Like " + i.Like + ")", (int)Math.Round((float)i.Like * w.LikeWeight));
		}
		if (i.Fear > 0)
		{
			Add("fear of you (" + i.Fear + ")", (int)Math.Round((float)i.Fear * w.FearWeight));
		}
		else
		{
			Add("fear", 0);
		}
		if (i.Grudge > 0)
		{
			Add("grudge (" + i.Grudge + ")", -(int)Math.Round((float)i.Grudge * w.GrudgeWeight));
		}
		if (i.Brave)
		{
			Add("brave", w.BraveMod);
		}
		if (i.RivalGang)
		{
			Add("rides with the " + (i.Faction ?? "?"), -w.RivalGangMalus);
		}
		if (i.OwnedDistricts > 0)
		{
			Add("your ground (" + i.OwnedDistricts + ")", i.OwnedDistricts * w.PerOwnedDistrict);
		}
		if (i.RespectMod != 0)
		{
			Add((i.Town ?? "this town") + ((i.RespectMod < 0) ? " hates you" : " respects you"), i.RespectMod);
		}
		if (i.RenownTier > 0)
		{
			Add("your name (tier " + i.RenownTier + ")", i.RenownTier * w.PerRenownTier);
		}
		if (i.CountMoney)
		{
			Add("your money", (int)Math.Min(w.MoneyMax, Math.Max(0.0, i.PurseDollars) * (double)w.PerDollar));
		}
		if (i.HonorMod != 0)
		{
			Add("your honor suits him", i.HonorMod);
		}
		if (!i.Known)
		{
			Add("a stranger to you", -w.StrangerMalus);
		}
		if (i.CaptiveMod != 0)
		{
			Add("taken captive", i.CaptiveMod);
		}
		if (i.Writhe)
		{
			Add("hurt on the ground", w.WritheBonus);
		}
		if (i.PrisonerAsked > 0)
		{
			Add("asked " + i.PrisonerAsked + "x in the cell", i.PrisonerAsked * w.PrisonerAskBonus);
		}
		if (i.OverCapMalus > 0)
		{
			Add("too many men for your name", -i.OverCapMalus);
		}
		v.Score = v.Parts.Sum(((string t, int v) p) => p.v);
		if (i.Willing)
		{
			Add("he owes you his life and asked to ride", 0);
			v.Joins = true;
		}
		else
		{
			v.Joins = v.Score >= v.Need;
		}
		return v;
		void Add(string t, int n)
		{
			v.Parts.Add((t, n));
		}
	}
}
