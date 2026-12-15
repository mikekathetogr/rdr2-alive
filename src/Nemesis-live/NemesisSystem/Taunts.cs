using System;
using System.Collections.Generic;
using System.Linq;

namespace NemesisSystem;

internal static class Taunts
{
	[LocTable("taunt.scar")]
	private static readonly Dictionary<string, string> ScarBoasts = new Dictionary<string, string>
	{
		{ "PD_Right_cut_cheek", "See this cheek? Every mornin' in the mirror, I think of you." },
		{ "PD_ODR6_Duster_Slash_Belly", "Stitched my own gut shut. Had a lot of time to think about you." },
		{ "PD_Right_bruise_eye_A", "This eye never did heal right. Neither did my temper." },
		{ "PD_Nose_cut", "You broke my nose. I'm gonna break the rest of you." },
		{ "PD_Animal_attack_left_face1_Enemy", "Crawled outta that den with half a face. Worth it, to see you again." },
		{ "PD_Victim_Dead_Arrow_Wounds1", "Pulled your arrows out myself. Kept one for you." },
		{ "PD_ODR3_Arthur_Wound_Shoulder_L_Cauterized", "You burned me. I don't burn twice." },
		{ "PD_Ped_Throat_slash", "Ain't nobody ever cut a throat that didn't take. 'Til you." },
		{ "PD_ODR3_Arthur_Wound_Shoulder_L", "Dug your bullet out with a bowie knife. Here, have it back." }
	};

	[LocTable("taunt.wound")]
	private static readonly Dictionary<string, string> WoundBoasts = new Dictionary<string, string>
	{
		{ "lung", "You put a bullet through my lung, and I lived!" },
		{ "liver", "Your bullet went clean through my gut. Didn't take." },
		{ "stomach", "Ate your lead and kept it down. Still hungry." },
		{ "intestines", "Spent a month holdin' my guts in. Thinkin' of you the whole time." },
		{ "kidney", "Pissed blood for a month 'cause of you." },
		{ "ribs", "Broke my ribs. I'm still breathin'. You won't be." },
		{ "sternum", "Cracked my chest open and I'm still standin' here." },
		{ "scapula", "Shot me in the back. Coward's bullet. Didn't even kill me." },
		{ "femur", "Walked here on the leg you broke." },
		{ "knee", "Knee's full of lead now. Still walked all the way here." },
		{ "tibia", "Limped every mile of the way to you. Worth it." },
		{ "femoral", "Nearly bled out from my leg. Nearly." },
		{ "humerus", "Shot my arm to pieces. Still works fine for this." },
		{ "forearm", "Shot my arm to pieces. Still works fine for this." },
		{ "hand", "Took two fingers off. Only need one for the trigger." },
		{ "carotid", "Bullet through the throat. Still got the voice to tell you you're dead." },
		{ "windpipe", "Bullet through the throat. Still got the voice to tell you you're dead." },
		{ "jaw", "Jaw's wired, but I can still say it: you're dead." },
		{ "skull", "Your bullet bounced off my skull. Aim's the problem, not me." },
		{ "pelvis", "My hip grinds every step. Every step, I think of you." },
		{ "spine", "Doc said I'd never walk again. Doc was wrong." }
	};

	private static readonly string[] AntagonizeReplies = new string[3] { "Keep talkin', friend. I buried you once already.", "That mouth's gonna get you killed. Again.", "Say that one more time." };

	private static readonly string[] GreetReplies = new string[3] { "Polite. Won't save you.", "Howdy yourself. Now draw.", "Don't you 'evenin'' me." };

	private static readonly string[] EscalateReplies = new string[3] { "You brought a gun to a fistfight? Fine.", "So that's how it is. Have it your way.", "Coward's move. Now we do this proper." };

	private static readonly string[] CampAlarms = new string[5] { "We got company! Get him!", "It's Morgan! Kill him!", "Stranger in camp! Light him up!", "You walked into the wrong camp, friend.", "Boys! Grab your irons!" };

	private static readonly string[] ParalyzedLines = new string[5] { "Look at me. Look what you did. Go on, look.", "Can't feel my legs. Still feel the hate, though.", "Doc says I'll never walk again. Says it like it's news.", "Finish it, or get out of my sight.", "Came to admire your work?" };

	public static string EnragedReply => Loc.T("taunt.enraged", "That's it. No more talkin'.");

	public static string Ambush(NemesisRecord rec, bool returningFromDead, Random rng, Func<Gang, NemesisRecord, string> leaderSaidBy = null)
	{
		List<string> list = new List<string>();
		bool flag = NemesisMod.Fem(rec);
		if (returningFromDead)
		{
			list.Add(Loc.T("taunt.ambush.you_left_me_for_dead", "You left me for dead in {place}. Shoulda checked.", ("place", rec.LastDefeatLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.gonna_take_moren_that_to", "Gonna take more'n that to put me in the ground.", ("@f", flag)));
			if (rec.Limp)
			{
				list.Add(Loc.T("taunt.ambush.i_walk_with_a_limp", "I walk with a limp 'cause of you. Ain't gonna need to run.", ("@f", flag)));
			}
			Scar scar = rec.Scars.LastOrDefault();
			string value2;
			if (scar != null && scar.Wound != null && WoundBoasts.TryGetValue(WoundKeys.Base(scar.Wound), out var value))
			{
				list.Add(Loc.Row("taunt.wound." + Loc.KeyPart(WoundKeys.Base(scar.Wound)), value, ("@f", flag)));
			}
			else if (scar != null && ScarBoasts.TryGetValue(scar.DamagePack, out value2))
			{
				list.Add(Loc.Row("taunt.scar." + Loc.KeyPart(scar.DamagePack), value2, ("@f", flag)));
			}
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Insulted)
		{
			list.Add(Loc.T("taunt.ambush.shoulda_kept_your_mouth_shut", "Shoulda kept your mouth shut in {place}.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.still_got_somethin_to_say", "Still got somethin' to say? Said plenty in {place}.", ("place", rec.KillLocation), ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Greeted)
		{
			list.Add(Loc.T("taunt.ambush.tipped_your_hat_to_me", "Tipped your hat to me in {place}. Manners won't save you twice.", ("place", rec.KillLocation), ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.GangMember)
		{
			Gang gang = Gangs.ById(rec.Gang);
			string text = ((leaderSaidBy != null) ? leaderSaidBy(gang, rec) : (gang?.LeaderName ?? Loc.T("taunt.ambush.the_boss", "The boss", ("@f", flag))));
			if (text != null)
			{
				list.Add(Loc.T("taunt.ambush.sends_his_regards", "{leader} sends his regards.", ("leader", text)));
			}
			list.Add(Loc.T("taunt.ambush.youre_one_of_dutchs_aint", "You're one of Dutch's, ain't ya? Thought so.", ("@f", flag)));
			list.Add((gang != null) ? Loc.T("taunt.ambush.never_forget", "The {gang} never forget a Van der Linde.", ("gang", gang.Name), ("@f", flag)) : Loc.T("taunt.ambush.boys_never_forget", "The boys never forget a Van der Linde.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Wounded)
		{
			list.Add(Loc.T("taunt.ambush.you_shot_me_in_and", "You shot me in {place} and didn't finish the job. I will.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.still_carry_your_bullet_came", "Still carry your bullet. Came to give it back.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Slashed)
		{
			list.Add(Loc.T("taunt.ambush.you_opened_me_up_in", "You opened me up in {place}. Stitches held. Let's see if yours do.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.still_got_that_blade_i", "Still got that blade? I got somethin' that reaches farther.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.HorseKilled)
		{
			list.Add(Loc.T("taunt.ambush.you_killed_my_horse_in", "You killed my horse in {place}. Best friend I ever had.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.raised_that_horse_from_a", "Raised that horse from a foal. You're gonna pay for every year.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Kidnapped)
		{
			list.Add(Loc.T("taunt.ambush.hogtied_me_like_a_calf", "Hogtied me like a calf in {place}. Rope burns ain't healed.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.took_me_hours_to_chew", "Took me hours to chew through that rope. Plenty of time to think about you.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Robbed)
		{
			list.Add(Loc.T("taunt.ambush.robbed_me_blind_in_came", "Robbed me blind in {place}. Came to collect, with interest.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.you_took_everything_i_had", "You took everything I had. Now I take everything you got.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.KnockedOut)
		{
			list.Add(Loc.T("taunt.ambush.woke_up_face_down_in", "Woke up face-down in the mud in {place}. Your turn to sleep.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.last_time_you_put_me", "Last time you put me to sleep. This time I'm returnin' the favor. Permanent.", ("@f", flag)));
		}
		else if (rec.TimesAmbushed == 0 && rec.Origin == GrudgeOrigin.Beaten)
		{
			list.Add(Loc.T("taunt.ambush.you_beat_me_like_a", "You beat me like a dog in {place}. I been practicin'.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.still_got_them_fists_i", "Still got them fists? I brought somethin' better.", ("@f", flag)));
		}
		else if (rec.TimesAntagonized > 0)
		{
			list.Add(Loc.T("taunt.ambush.all_that_big_talk_in", "All that big talk in {place}... let's finish it.", ("place", rec.KillLocation), ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.you_still_got_that_smart", "You still got that smart mouth? Let's hear it.", ("@f", flag)));
		}
		else if (rec.TimesKilledPlayer > 1)
		{
			list.Add(Loc.T("taunt.ambush.ive_put_you_in_the", "I've put you in the dirt {n} times, boy.", ("n", rec.TimesKilledPlayer), ("@n", rec.TimesKilledPlayer), ("@f", flag)));
		}
		else if (rec.TimesKilledPlayer == 0)
		{
			list.Add(Loc.T("taunt.ambush.we_aint_done_you_and", "We ain't done, you and me.", ("@f", flag)));
			list.Add(Loc.T("taunt.ambush.thought_id_forget_i_dont", "Thought I'd forget {place}? I don't forget nothin'.", ("place", rec.KillLocation), ("@f", flag)));
		}
		else
		{
			list.Add(Loc.T("taunt.ambush.remember_i_dont_miss_twice", "Remember {place}? I don't miss twice.", ("place", rec.KillLocation), ("@f", flag)));
		}
		if (!returningFromDead && rec.HateTier == HateTier.Resentful)
		{
			list.Add(Loc.T("taunt.ambush.aint_gonna_waste_a_bullet", "Ain't gonna waste a bullet on you. These'll do.", ("@f", flag)));
		}
		else if (!returningFromDead && rec.HateTier == HateTier.Vengeful)
		{
			list.Add(Loc.T("taunt.ambush.brought_somethin_sharp_thought_of", "Brought somethin' sharp. Thought of you while I honed it.", ("@f", flag)));
		}
		if (rec.Rank >= 5)
		{
			list.Add(Loc.T("taunt.ambush.they_tell_stories_about_me", "They tell stories about me from here to Blackwater. All of 'em end with you dead.", ("@f", flag)));
		}
		return list[rng.Next(list.Count)];
	}

	public static string EscalateReply(Random rng)
	{
		return Loc.Pick("taunt.escalate", rng, EscalateReplies);
	}

	public static string AntagonizeReply(Random rng)
	{
		return Loc.Pick("taunt.antagonize", rng, AntagonizeReplies);
	}

	public static string CampAlarm(NemesisRecord boss, Random rng)
	{
		if (boss.TimesAmbushed <= 0 && boss.TimesKilledPlayer <= 0)
		{
			return Loc.Pick("taunt.camp_alarm", rng, CampAlarms);
		}
		return Loc.T("taunt.camp_again", "You again? Here? You got a death wish!");
	}

	public static string GreetReply(Random rng)
	{
		return Loc.Pick("taunt.greet", rng, GreetReplies);
	}

	public static string Paralyzed(NemesisRecord rec, Random rng)
	{
		return Loc.Pick("taunt.paralyzed", rng, ParalyzedLines);
	}
}
