using System;

namespace HostageMod;

public static class GritRules
{
	public static bool Enabled = true;

	public static bool InjuredHoldUp = true;

	public static float MoraleGrit = 10f;

	public static float HitYouGrit = 10f;

	public static int SurrenderGritThreshold = 50;

	public static float BraveBase = 25f;

	public static float BravePerPoint = 0.5f;

	public static float CowardBase = 25f;

	public static float LoyalBase = 45f;

	public static float GreedyBase = 40f;

	public static float DrifterBase = 40f;

	public static float ColdBase = 55f;

	public static float ProudBase = 60f;

	public static float HotheadBase = 65f;

	public static float UnknownBase = 45f;

	public static float LawBonus = 15f;

	public static float EnemyBonus = 10f;

	public static float ArmedBonus = 5f;

	public static float CivilianBonus = -10f;

	public static float AdrenalineGrit = 35f;

	public static int BraveAdrenalineAt = 75;

	public static float BloodWeight = 0.6f;

	public static float ShockWeight = 8f;

	public static float PainBeg = 20f;

	public static float PainFlee = 10f;

	public static float PainFight = 0f;

	public static float HealthWeight = 15f;

	public static float FearWeight = 0.3f;

	public static float AloneWeight = 15f;

	public static float AllyWeight = 6f;

	public static float PressureWeight = 5f;

	public static string Mode = "Gates";

	public static int BraveThreshold = 45;

	public static int NormalThreshold = 50;

	public static int CowardThreshold = 60;

	public static float LayeredBase = 50f;

	public static float AdrenalineFadeSec = 25f;

	public static float FakeSurrenderChance = 0.12f;

	public static bool IsLayered => string.Equals(Mode, "Layered", StringComparison.OrdinalIgnoreCase);
}
