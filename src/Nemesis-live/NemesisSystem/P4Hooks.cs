using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4Hooks
{
	private static bool _announced;

	internal static void NemesisMod_BuildTalkOptions(NemesisMod self, NemesisMod.Convo c)
	{
		self.BuildTalkOptions__orig(c);
		try
		{
			P4Ride.AddOption(self, c);
		}
		catch (Exception ex)
		{
			P4Log.Err("ride option", ex);
		}
		try
		{
			P4Informants.AddTalkRow(self, c);
		}
		catch (Exception ex2)
		{
			P4Log.Err("turnhim talk row", ex2);
		}
	}

	internal static void NemesisMod_ChooseTalk(NemesisMod self, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		bool flag = false;
		try
		{
			flag = P4Informants.ChooseTalk(self, c, o);
		}
		catch (Exception ex)
		{
			P4Log.Err("turnhim talk", ex);
			flag = o != null && o.Key == "p4turn";
		}
		if (flag)
		{
			return;
		}
		try
		{
			flag = P4Ride.Choose(self, c, o);
		}
		catch (Exception ex2)
		{
			P4Log.Err("ride choose", ex2);
			flag = o != null && o.Key == "ride";
		}
		if (!flag)
		{
			self.ChooseTalk__orig(c, o);
		}
		try
		{
			if (c != null)
			{
				c.Line = P4Leads.Scrub(c.Line);
			}
		}
		catch (Exception ex3)
		{
			P4Log.Err("leadcap talk", ex3);
		}
	}

	internal static void NemesisMod_DrawConvo(NemesisMod self, NemesisMod.Convo c)
	{
		bool inConvo = false;
		try
		{
			inConvo = P4TalkStyle.On();
		}
		catch (Exception ex)
		{
			P4Log.Err("talkstyle gate", ex);
		}
		P4TalkStyle.InConvo = inConvo;
		try
		{
			P4InterroLayout.Begin(c);
		}
		catch (Exception ex2)
		{
			P4Log.Err("interro layout begin", ex2);
		}
		try
		{
			P4InterroOpaque.Begin(c);
		}
		catch (Exception ex3)
		{
			P4Log.Err("interro opaque begin", ex3);
		}
		try
		{
			self.DrawConvo__orig(c);
		}
		finally
		{
			try
			{
				P4InterroOpaque.End();
			}
			catch (Exception ex4)
			{
				P4Log.Err("interro opaque end", ex4);
			}
			try
			{
				P4InterroLayout.End();
			}
			catch (Exception ex5)
			{
				P4Log.Err("interro layout end", ex5);
			}
			P4TalkStyle.InConvo = false;
		}
	}

	internal static void Theme_Brush(float x, float y, float w, float h, int alpha)
	{
		try
		{
			P4InterroLayout.Brush(ref x, ref y, ref w, ref h, ref alpha);
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout brush", ex);
		}
		try
		{
			if (P4InterroOpaque.get_Active())
			{
				P4InterroOpaque.DrawSolid(x, y, w, h);
				return;
			}
		}
		catch (Exception ex2)
		{
			P4Log.Err("interro opaque brush", ex2);
		}
		try
		{
			P4InterroOpaque.NoteOtherBrush();
		}
		catch (Exception ex3)
		{
			P4Log.Err("interro opaque note", ex3);
		}
		if (P4TalkStyle.InConvo)
		{
			P4TalkStyle.Box(x, y, w, h, alpha);
		}
		else
		{
			Theme.Brush__orig(x, y, w, h, alpha);
		}
	}

	internal static void Theme_SelectBox(float x, float y, float w, float h, int alpha)
	{
		try
		{
			y = P4InterroLayout.Y(y);
			h = P4InterroLayout.SelH(h);
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout sel", ex);
		}
		if (P4TalkStyle.InConvo)
		{
			P4TalkStyle.Sel(x, y, w, h);
		}
		else
		{
			Theme.SelectBox__orig(x, y, w, h, alpha);
		}
	}

	internal static float Theme_Glyph(string key, float x, float y)
	{
		try
		{
			y = P4InterroLayout.Y(y);
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout glyph", ex);
		}
		if (P4TalkStyle.InConvo && P4TalkStyleRules.IsRowNumber(key))
		{
			return 0f;
		}
		return Theme.Glyph__orig(key, x, y);
	}

	internal static void UiDraw_TextFont(string text, string font, float x, float y, float scale, int r, int g, int b, int a, bool underline, bool asIs)
	{
		try
		{
			y = P4InterroLayout.Y(y);
			P4InterroLayout.Note(text, y);
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout textfont", ex);
		}
		if (P4TalkStyle.InConvo && P4TalkStyle.NoBg())
		{
			try
			{
				UiDraw.TextFont__orig(text, font, x + 0.0012f, y + 0.002f, scale, 0, 0, 0, P4TalkStyleRules.ShadowAlpha(a), underline, asIs);
			}
			catch
			{
			}
		}
		try
		{
			if (P4GreenTagsRules.Green(text, P4GreenTags.InCards, P4GreenTags.get_NameOn(), P4GreenTags.get_TitleOn(), P4GreenTags.CrewNames))
			{
				r = 110;
				g = 200;
				b = 120;
			}
		}
		catch
		{
		}
		UiDraw.TextFont__orig(text, font, x, y, scale, r, g, b, a, underline, asIs);
	}

	internal static void NemesisMod_DrawNameCards(NemesisMod self, Ped player)
	{
		bool flag = false;
		try
		{
			flag = P4MenuCards.Hide();
		}
		catch (Exception ex)
		{
			P4Log.Err("name cards gate", ex);
		}
		if (flag)
		{
			return;
		}
		try
		{
			P4CrewTags.Apply(self);
		}
		catch (Exception ex2)
		{
			P4Log.Err("crew tags", ex2);
		}
		try
		{
			P4GreenTags.Collect(self);
		}
		catch (Exception ex3)
		{
			P4Log.Err("green tags", ex3);
		}
		P4GreenTags.InCards = true;
		try
		{
			P4MarkName.Apply(self);
		}
		catch (Exception ex4)
		{
			P4Log.Err("mark name", ex4);
		}
		try
		{
			self.DrawNameCards__orig(player);
		}
		finally
		{
			P4GreenTags.InCards = false;
			try
			{
				P4MarkName.Restore();
			}
			catch (Exception ex5)
			{
				P4Log.Err("mark name restore", ex5);
			}
		}
	}

	internal static void OutfitGang_NemTick(NemesisMod mod)
	{
		OutfitGang.NemTick__orig(mod);
		try
		{
			if (!_announced)
			{
				_announced = true;
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Phase4.Version", "Nemesis 2.68 (ground notice direction: \"The X are gaining ground\" / \"losing their grip\" is judged against the control value just before the change, not the last value told or the lore share - kill switch [Territory] GroundByPrevious; includes Nemesis 2.67 (turn stand-ins: Turn him now shows for any conscious man of a known gang you hold or talk to, even one Nemesis kept no record on - choosing it puts him on file as a real gang man first (the steps Nemesis already uses), then the normal Turn him roll runs; yes makes him an informant with letters and a place in YOUR INFORMANTS, no keeps his record so said-no-today and grudges work; never crew, children, unconscious or dead men; words only, no numbers - kill switch [Informants] TurnStandIns, [Informants] TurnStandInTalk for the talk menu only; includes 2.66 (camps bus: publishes NemesisMod.v1.Camps, a read-only list of every camp site with its owner, whether you know it and whether it is a hideout, for Outfit's F2 Camps tab and kidnap holding camps - switch [Bus] Camps; includes 2.65 (pool guard: when the game already has [Spawn] PoolGuardMax people loaded - townsfolk, horses, animals and bodies share a pool of 150 - an optional ambient Nemesis spawn (town regulars, camp and patrol men, saloon men, sightings, aftermath) is held for now; encounters, rivals, bounty hunters, hit squads, army crew, crew companions and anything while a nemesis is out for you are never held and nobody is ever removed - kill switch [Spawn] PoolGuard; includes 2.64 (leads within 1.5 km, kill switch [Leads] MaxDistEnabled) and 2.63 (Turn him: talk or interrogate a conscious gang man and turn him into your informant - low loyalty and dim turn easily but get found out sooner, sharp and loyal rarely; he sends letters through the rats path, his gang finds out only through the 2.55 dice; YOUR INFORMANTS words only for Outfit F2 Reports (bus NemesisMod.v1.Informants); crew betrayal: a disloyal crew rat can set up an ambush with his gang and turn his gun on you, warnings first; rat letters stored, bus NemesisMod.v1.RatLetters - kill switches [Informants] Enabled / TurnOption / CrewBetrayal, [Letters] StoreRatLetters; includes 2.62 (letter jobs on site: a known job whose window passes during a respawn, sleep or fast travel is held once, a cattle job brings a small vanilla herd, lock on to the leader to Ride with you or Back off, one words-only news line when it ends, told lies can be a real trap, letters almost never lie - kill switches [LetterEvents] Enabled / Cattle / HoldOnTimeJump / Join / LieTraps, [Intel] Enabled / LetterLieChance / ToldLieChance; 2.61 aftermath within 1 km, kill switch [Aftermath] Enabled; includes 2.60 (death report: every time you die, a file in C:\\Users\\mikef\\modder\\deathreports listing what you lost - hostages, crew, cash and guns, turf, rats, who saw it - kill switch [DeathReport] Enabled; 2.59 crew-rat gone check matches the \"crew:\" id prefix, kill switch [Rats] CrewIdFix; 2.58 publishes Nemesis.v1.ComingForYou for Outfit's warnings: squads, assassins, known rats, wars, letters, switch [Bus] ComingForYou; 2.57 crew-rat blips, switch [Spotting] CrewRatBlips; 2.56 GangWar2 war link, kill switch [CrewThreat] WarLinkFix; 2.55 rats both ways + spotting, kill switch [Rats] Enabled; 2.54 early red minimap dots, kill switch [Danger] Enabled; 2.53 threat-based hit-squad size, kill switch [CrewThreat] Enabled; 2.52 held captive never slips away; 2.46 solid interrogate menu; 2.45 isolation gate; 2.39 Favors mark name, kill switch [NameCards] FavorsMarkName))))");
				P4Log.Line("loaded Nemesis 2.68 (ground notice direction: \"The X are gaining ground\" / \"losing their grip\" is judged against the control value just before the change, not the last value told or the lore share - kill switch [Territory] GroundByPrevious; includes Nemesis 2.67 (turn stand-ins: Turn him now shows for any conscious man of a known gang you hold or talk to, even one Nemesis kept no record on - choosing it puts him on file as a real gang man first (the steps Nemesis already uses), then the normal Turn him roll runs; yes makes him an informant with letters and a place in YOUR INFORMANTS, no keeps his record so said-no-today and grudges work; never crew, children, unconscious or dead men; words only, no numbers - kill switch [Informants] TurnStandIns, [Informants] TurnStandInTalk for the talk menu only; includes 2.66 (camps bus: publishes NemesisMod.v1.Camps, a read-only list of every camp site with its owner, whether you know it and whether it is a hideout, for Outfit's F2 Camps tab and kidnap holding camps - switch [Bus] Camps; includes 2.65 (pool guard: when the game already has [Spawn] PoolGuardMax people loaded - townsfolk, horses, animals and bodies share a pool of 150 - an optional ambient Nemesis spawn (town regulars, camp and patrol men, saloon men, sightings, aftermath) is held for now; encounters, rivals, bounty hunters, hit squads, army crew, crew companions and anything while a nemesis is out for you are never held and nobody is ever removed - kill switch [Spawn] PoolGuard; includes 2.64 (leads within 1.5 km, kill switch [Leads] MaxDistEnabled) and 2.63 (Turn him: talk or interrogate a conscious gang man and turn him into your informant - low loyalty and dim turn easily but get found out sooner, sharp and loyal rarely; he sends letters through the rats path, his gang finds out only through the 2.55 dice; YOUR INFORMANTS words only for Outfit F2 Reports (bus NemesisMod.v1.Informants); crew betrayal: a disloyal crew rat can set up an ambush with his gang and turn his gun on you, warnings first; rat letters stored, bus NemesisMod.v1.RatLetters - kill switches [Informants] Enabled / TurnOption / CrewBetrayal, [Letters] StoreRatLetters; includes 2.62 (letter jobs on site: a known job whose window passes during a respawn, sleep or fast travel is held once, a cattle job brings a small vanilla herd, lock on to the leader to Ride with you or Back off, one words-only news line when it ends, told lies can be a real trap, letters almost never lie - kill switches [LetterEvents] Enabled / Cattle / HoldOnTimeJump / Join / LieTraps, [Intel] Enabled / LetterLieChance / ToldLieChance; 2.61 aftermath within 1 km, kill switch [Aftermath] Enabled; includes 2.60 (death report: every time you die, a file in C:\\Users\\mikef\\modder\\deathreports listing what you lost - hostages, crew, cash and guns, turf, rats, who saw it - kill switch [DeathReport] Enabled; 2.59 crew-rat gone check matches the \"crew:\" id prefix, kill switch [Rats] CrewIdFix; 2.58 publishes Nemesis.v1.ComingForYou for Outfit's warnings: squads, assassins, known rats, wars, letters, switch [Bus] ComingForYou; 2.57 crew-rat blips, switch [Spotting] CrewRatBlips; 2.56 GangWar2 war link, kill switch [CrewThreat] WarLinkFix; 2.55 rats both ways + spotting, kill switch [Rats] Enabled; 2.54 early red minimap dots, kill switch [Danger] Enabled; 2.53 threat-based hit-squad size, kill switch [CrewThreat] Enabled; 2.52 held captive never slips away; 2.46 solid interrogate menu; 2.45 isolation gate; 2.39 Favors mark name, kill switch [NameCards] FavorsMarkName))))");
				P4Log.Line("Nemesis 2.68b (1.0.2.0) crew-safe names: [Town] SkipCrewRecords, [NameCards] OneIdentityCrewSafe / FavorsNoRecord");
			}
			P4Ride.Tick(mod);
			try
			{
				P4Isolation.Tick(mod);
			}
			catch (Exception ex)
			{
				P4Log.Err("isolation tick", ex);
			}
			try
			{
				P4Identity.Tick(mod);
			}
			catch (Exception ex2)
			{
				P4Log.Err("identity sweep", ex2);
			}
			try
			{
				P4CrewSafe.Tick(mod);
			}
			catch (Exception ex3)
			{
				P4Log.Err("crewsafe sweep", ex3);
			}
			try
			{
				P4KoCount.Tick(mod);
			}
			catch (Exception ex4)
			{
				P4Log.Err("kocount sweep", ex4);
			}
			try
			{
				P4OutcomeFix.Tick(mod);
			}
			catch (Exception ex5)
			{
				P4Log.Err("outcome sweep", ex5);
			}
			P4Squad.Mod = mod;
			P4Squad.Register();
			P4SentAway.Tick(mod);
			P4Release.Tick(mod);
			P4Callout.Tick(mod);
			P4TestBench.Tick(mod);
			try
			{
				P4Danger.Tick(mod);
			}
			catch (Exception ex6)
			{
				P4Log.Err("danger tick", ex6);
			}
			try
			{
				P4ComingBus.Tick(mod);
			}
			catch (Exception ex7)
			{
				P4Log.Err("cfbus tick", ex7);
			}
			try
			{
				P4Camps.Tick(mod);
			}
			catch (Exception ex8)
			{
				P4Log.Err("campsbus tick", ex8);
			}
			try
			{
				P4WorldBus.Tick(mod);
			}
			catch (Exception exWb)
			{
				P4Log.Err("worldbus tick", exWb);
			}
			try
			{
				P4DeathReport.Tick(mod);
			}
			catch (Exception ex9)
			{
				P4Log.Err("deathreport tick", ex9);
			}
			try
			{
				P4Informants.Tick(mod);
			}
			catch (Exception ex10)
			{
				P4Log.Err("informants tick", ex10);
			}
		}
		catch (Exception ex11)
		{
			P4Log.Err("tick", ex11);
		}
	}

	internal static bool OutfitGang_PageKey(Keys key)
	{
		int num = 0;
		try
		{
			num = P4Post.Key((int)key);
		}
		catch (Exception ex)
		{
			P4Log.Err("post key", ex);
			P4Post.Close();
			num = 0;
		}
		if (num == 1)
		{
			return true;
		}
		return OutfitGang.PageKey__orig(key);
	}

	internal static void OutfitGang_DrawDetail()
	{
		bool flag = false;
		try
		{
			flag = P4Post.get_IsOpen() && OutfitGang.Page && !OutfitGang.Territory;
		}
		catch
		{
			flag = false;
		}
		if (!flag)
		{
			OutfitGang.DrawDetail__orig();
		}
	}

	internal static bool OutfitGang_PageDraw()
	{
		bool flag = OutfitGang.PageDraw__orig();
		if (flag)
		{
			try
			{
				P4Post.Draw();
			}
			catch (Exception ex)
			{
				P4Log.Err("post draw", ex);
				P4Post.Close();
			}
		}
		else if (P4Post.get_IsOpen())
		{
			P4Post.Close();
		}
		return flag;
	}

	internal static void OutfitGang_Pull()
	{
		int nextPull = OutfitGang._nextPull;
		OutfitGang.Pull__orig();
		try
		{
			P4Kidnap.AfterPull(nextPull);
		}
		catch (Exception ex)
		{
			P4Log.Err("kidnap pull", ex);
		}
	}

	internal static string OutfitGang_StateWord(string s)
	{
		return P4Kidnap.Word(s, OutfitGang.StateWord__orig(s));
	}

	internal static void NemesisHeadsUp_Spawned(NemesisMod m, NemesisRecord rec, int kind, bool attack)
	{
		P4Squad.Spawned(m, rec, kind, attack);
	}

	internal static string NemesisMod_Says(string who, string line)
	{
		return NemesisMod.Says__orig(P4Squad.Who(who), line);
	}

	internal static string NemesisRecord_get_GrudgeSummary(NemesisRecord self)
	{
		string grudgeSummary__orig = self.get_GrudgeSummary__orig();
		try
		{
			string text = P4SentAwayRules.Summary(self.Id);
			if (text != null)
			{
				return text;
			}
		}
		catch
		{
		}
		return grudgeSummary__orig;
	}

	internal static void NemesisMod_UpdateTension(NemesisMod self, Ped player, bool canAmbush)
	{
		bool fighting = false;
		bool hadOurs = false;
		try
		{
			fighting = self._tensionFighting;
			hadOurs = self._fightHadOurs;
		}
		catch
		{
		}
		self.UpdateTension__orig(player, canAmbush);
		try
		{
			P4KillTension.After(self, player, fighting, hadOurs);
		}
		catch (Exception ex)
		{
			P4Log.Err("kill tension", ex);
		}
		try
		{
			P4Rats.TensionAfter(self);
		}
		catch (Exception ex2)
		{
			P4Log.Err("rats tension", ex2);
		}
	}

	internal static void NemesisMod_Guard(NemesisMod self, string what, Action a)
	{
		bool flag = false;
		if (what == "active nemesis")
		{
			try
			{
				flag = P4Death.DeferActive(self);
			}
			catch (Exception ex)
			{
				P4Log.Err("dead nemesis (active)", ex);
			}
		}
		if (!flag)
		{
			self.Guard__orig(what, a);
		}
	}

	internal static void NemesisMod_UpdateWorldNemeses(NemesisMod self, Ped player)
	{
		List<KeyValuePair<int, NemesisRecord>> held = null;
		try
		{
			held = P4Death.HoldWorld(self);
		}
		catch (Exception ex)
		{
			P4Log.Err("dead nemesis (world)", ex);
		}
		try
		{
			self.UpdateWorldNemeses__orig(player);
		}
		finally
		{
			try
			{
				P4Death.PutBackWorld(self, held);
			}
			catch (Exception ex2)
			{
				P4Log.Err("dead nemesis (world put back)", ex2);
			}
		}
	}

	internal static bool NemesisMod_LooksKnockedOut(Ped ped)
	{
		bool flag = NemesisMod.LooksKnockedOut__orig(ped);
		if (flag)
		{
			try
			{
				if (P4Death.Confirmed(ped))
				{
					return false;
				}
			}
			catch
			{
			}
		}
		return flag;
	}

	internal static void NemesisMod_ResolveNemesisDeath(NemesisMod self, Ped ped, NemesisRecord rec, bool executed)
	{
		self.ResolveNemesisDeath__orig(ped, rec, executed);
		try
		{
			P4Death.AfterDeath(self, ped, rec);
		}
		catch (Exception ex)
		{
			P4Log.Err("dead nemesis (after death)", ex);
		}
	}

	internal static void NemesisMod_UndoRestore(NemesisMod self)
	{
		try
		{
			P4Undo.Before(self);
		}
		catch (Exception ex)
		{
			P4Log.Err("undo", ex);
		}
		self.UndoRestore__orig();
	}

	internal static void NemesisMod_ShowNotification(NemesisMod self, string text)
	{
		try
		{
			text = P4Undo.Rewrite(text);
		}
		catch
		{
		}
		try
		{
			text = P4Leads.Scrub(text);
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap notice", ex);
		}
		self.ShowNotification__orig(text);
	}

	internal static void UiDraw_Text(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		try
		{
			y = P4InterroLayout.Y(y);
			P4InterroLayout.Note(text, y);
			P4InterroLayout.EnterShift();
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout text", ex);
		}
		try
		{
			UiDraw.Text__orig(text, x, y, scale, r, g, b, a);
		}
		finally
		{
			try
			{
				P4InterroLayout.LeaveShift();
			}
			catch
			{
			}
		}
	}

	internal static void UiDraw_Rect(float x, float y, float w, float h, int r, int g, int b, int a)
	{
		try
		{
			y = P4InterroLayout.Y(y);
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout rect", ex);
		}
		UiDraw.Rect__orig(x, y, w, h, r, g, b, a);
	}

	internal static List<HistoryEntry> RosterMenu_DetailLines(RosterMenu self, NemesisRecord n, out int pastCount, out int hidden)
	{
		List<HistoryEntry> list = self.DetailLines__orig(n, out pastCount, out hidden);
		try
		{
			P4LeftForDead.Apply(n, list);
		}
		catch (Exception ex)
		{
			P4Log.Err("leftfordead", ex);
		}
		return list;
	}

	internal static bool NemesisMod_HoldHim(NemesisMod self, NemesisMod.Interrogation it, Ped player)
	{
		bool flag;
		int saved;
		int shown;
		try
		{
			flag = P4HeldDrift.Enter(self, it, out saved, out shown);
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift enter", ex);
			flag = false;
			saved = 0;
			shown = 0;
		}
		if (!flag)
		{
			return self.HoldHim__orig(it, player);
		}
		try
		{
			return self.HoldHim__orig(it, player);
		}
		finally
		{
			P4HeldDrift.Leave(it, saved, shown);
		}
	}

	internal static void NemesisMod_DriftOut(NemesisMod self, NemesisMod.Interrogation it, Ped player)
	{
		bool flag = false;
		try
		{
			flag = P4HeldDrift.DriftOutBlocked(self, it);
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift driftout", ex);
		}
		if (!flag)
		{
			self.DriftOut__orig(it, player);
		}
	}

	internal static void NemesisMod_GrudgeNotice(NemesisMod self, string text)
	{
		bool flag = false;
		try
		{
			flag = P4Isolation.HoldNotice(self, text);
		}
		catch (Exception ex)
		{
			P4Log.Err("isolation notice", ex);
		}
		if (!flag)
		{
			try
			{
				text = P4Ground.FixNotice(self, text);
			}
			catch (Exception ex2)
			{
				P4Log.Err("grounddir notice", ex2);
			}
		}
		if (!flag)
		{
			self.GrudgeNotice__orig(text);
		}
	}

	internal static void NemesisMod_AddNotoriety(NemesisMod self, Gang g, int amount, string why)
	{
		bool flag = false;
		try
		{
			flag = P4WitnessTension.Refuse(self, g, amount, why);
		}
		catch (Exception ex)
		{
			P4Log.Err("witnesstension", ex);
		}
		if (!flag)
		{
			self.AddNotoriety__orig(g, amount, why);
		}
		try
		{
			P4DeathReport.NoteNotoriety(g, amount, why, flag, P4WitnessTension.LastSeen);
		}
		catch
		{
		}
		if (!flag)
		{
			try
			{
				P4CrewThreat.Record(self, g, amount, why);
			}
			catch (Exception ex2)
			{
				P4Log.Err("crewthreat record", ex2);
			}
		}
	}

	internal static void NemesisMod_SpawnFollowers(NemesisMod self, NemesisRecord rec, Model model, Vector3 leaderPos, float heading)
	{
		P4CrewThreat.Begin(self, rec, "followers");
		try
		{
			self.SpawnFollowers__orig(rec, model, leaderPos, heading);
		}
		finally
		{
			P4CrewThreat.End();
		}
	}

	internal static void NemesisMod_SpawnArmyCrew(NemesisMod self, NemesisRecord rec, Vector3 leaderPos, float heading)
	{
		P4CrewThreat.Begin(self, rec, "army crew");
		try
		{
			self.SpawnArmyCrew__orig(rec, leaderPos, heading);
		}
		finally
		{
			P4CrewThreat.End();
		}
	}

	internal static int NemesisBossHome_CrewRoll(int n)
	{
		int num = NemesisBossHome.CrewRoll__orig(n);
		try
		{
			num = P4CrewThreat.Scale(num, 0);
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat roll", ex);
		}
		return num;
	}

	internal static int? NemesisBossHome_CrewOverride(int? v)
	{
		int? result = NemesisBossHome.CrewOverride__orig(v);
		try
		{
			if (result.HasValue)
			{
				result = P4CrewThreat.Scale(result.Value, 0);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat override", ex);
		}
		return result;
	}

	internal static int NemesisBossHome_ArmyCrew(int n, List<NemesisRecord> named)
	{
		int num = NemesisBossHome.ArmyCrew__orig(n, named);
		try
		{
			num = P4CrewThreat.Scale(num, named?.Count ?? 0);
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat army", ex);
		}
		return num;
	}

	internal static NemesisRecord NemesisBossHome_Encounter(NemesisMod m, NemesisRecord rec, EncounterCard card, bool forced)
	{
		NemesisRecord nemesisRecord = NemesisBossHome.Encounter__orig(m, rec, card, forced);
		try
		{
			if (nemesisRecord != null && P4CrewThreat.ForceActive())
			{
				NemesisBossHome._attack = true;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat force", ex);
		}
		return nemesisRecord;
	}

	internal static void NemesisMod_BuildQuestionOptions(NemesisMod self, NemesisMod.Convo c)
	{
		self.BuildQuestionOptions__orig(c);
		try
		{
			P4Ride.AddInterroOption268g(self, c);
		}
		catch (Exception exr)
		{
			P4Log.Err("ride interro row", exr);
		}
		try
		{
			P4Rats.AddRow(self, c);
		}
		catch (Exception ex)
		{
			P4Log.Err("rats row", ex);
		}
		try
		{
			P4Informants.AddInterroRow(self, c);
		}
		catch (Exception ex2)
		{
			P4Log.Err("turnhim interro row", ex2);
		}
	}

	internal static void NemesisMod_ChooseInterro(NemesisMod self, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		bool flag = false;
		bool wasInformant = false;
		try
		{
			flag = P4Informants.ChooseInterro(self, c, o);
		}
		catch (Exception ex)
		{
			P4Log.Err("turnhim interro", ex);
			flag = o != null && o.Key == "p4iturn";
		}
		if (flag)
		{
			return;
		}
		try
		{
			flag = P4Ride.ChooseInterro268g(self, c, o);
		}
		catch (Exception exr)
		{
			P4Log.Err("ride interro choose", exr);
			flag = o != null && o.Key == "iride";
		}
		if (flag)
		{
			return;
		}
		try
		{
			flag = P4Rats.ChooseBefore(self, c, o);
			wasInformant = c != null && c.It != null && c.It.Rec != null && c.It.Rec.Informant;
		}
		catch (Exception ex2)
		{
			P4Log.Err("rats choose", ex2);
			flag = o != null && o.Key == "iratpapers";
		}
		if (flag)
		{
			return;
		}
		self.ChooseInterro__orig(c, o);
		try
		{
			P4Rats.ChooseAfter(self, c, o, wasInformant);
		}
		catch (Exception ex3)
		{
			P4Log.Err("rats after", ex3);
		}
		try
		{
			if (c != null)
			{
				c.Line = P4Leads.Scrub(c.Line);
			}
		}
		catch (Exception ex4)
		{
			P4Log.Err("leadcap interro", ex4);
		}
	}

	internal static void NemesisMod_UpdateInformants(NemesisMod self)
	{
		bool flag = false;
		try
		{
			flag = P4Rats.Tick(self);
		}
		catch (Exception ex)
		{
			P4Log.Err("rats tick", ex);
			flag = false;
		}
		if (!flag)
		{
			self.UpdateInformants__orig();
		}
	}

	internal static void NemesisMod_NoteOutcome(NemesisMod self, NemesisRecord rec, string outcome)
	{
		bool flag = false;
		try
		{
			flag = P4OutcomeFix.Refuse(rec, outcome);
		}
		catch (Exception ex)
		{
			P4Log.Err("outcome refuse", ex);
		}
		if (!flag)
		{
			self.NoteOutcome__orig(rec, outcome);
		}
	}

	internal static void NemesisMod_UpdateAftermath(NemesisMod self, Ped player)
	{
		try
		{
			P4Aftermath.Scan(self, player);
		}
		catch (Exception ex)
		{
			P4Log.Err("aftermath1km", ex);
		}
		self.UpdateAftermath__orig(player);
	}

	internal static void NemesisMod_UpdatePlans(NemesisMod self, Ped player)
	{
		try
		{
			P4LetterJobs.Before(self, player);
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs before", ex);
		}
		self.UpdatePlans__orig(player);
		P4LetterJobs.After(self);
	}

	internal static bool NemesisMod_PlayPlan(NemesisMod self, Plan p, Ped player)
	{
		bool flag = self.PlayPlan__orig(p, player);
		try
		{
			P4LetterJobs.Played(self, p, player, flag);
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs played", ex);
		}
		return flag;
	}

	internal static void NemesisMod_ResolvePlan(NemesisMod self, Plan p, Ped player)
	{
		bool flag = false;
		try
		{
			flag = P4LetterJobs.Resolve(self, p, player);
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs resolve", ex);
		}
		if (!flag)
		{
			self.ResolvePlan__orig(p, player);
		}
	}

	internal static int NemesisMod_LieChance(NemesisMod self, NemesisMod.Interrogation it, QuestionRow q, out string why)
	{
		int num = self.LieChance__orig(it, q, out why);
		try
		{
			P4LetterCfg cfg = P4LetterJobs.get_Cfg();
			int num2 = P4LetterRules.ToldCap(cfg.IntelEnabled, num, cfg.ToldLieChance);
			if (num2 != num)
			{
				why = ((why == null || why == "") ? "" : (why + ", ")) + "capped at " + num2 + " ([Intel] ToldLieChance)";
				num = num2;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("intel liechance", ex);
		}
		return num;
	}

	internal static void NemesisMod_RefreshPlanBlips(NemesisMod self)
	{
		List<Plan> hid = null;
		try
		{
			hid = P4Leads.HideFar(self);
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap plans", ex);
		}
		try
		{
			self.RefreshPlanBlips__orig();
		}
		finally
		{
			P4Leads.PutBack(hid);
		}
	}

	internal static void NemesisMod_RevealCamp(NemesisMod self, NemesisRecord boss, bool found)
	{
		bool flag = false;
		try
		{
			flag = P4Leads.SkipReveal(self, boss, found);
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap camp", ex);
		}
		if (!flag)
		{
			self.RevealCamp__orig(boss, found);
		}
	}

	internal static void NemesisMod_AnswerNemesis(NemesisMod self, Telegram t, NemesisRecord r)
	{
		self.AnswerNemesis__orig(t, r);
		try
		{
			if (t != null)
			{
				t.Reply = P4Leads.Scrub(t.Reply);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("leadcap wire", ex);
		}
	}

	internal static Ped NemesisMod_SpawnPed(PedHash model, Vector3 pos, float heading, bool byHomeOk)
	{
		bool flag = false;
		try
		{
			flag = P4PoolGuard.Hold();
		}
		catch (Exception ex)
		{
			P4Log.Err("poolguard", ex);
		}
		if (flag)
		{
			return null;
		}
		return NemesisMod.SpawnPed__orig(model, pos, heading, byHomeOk);
	}

	internal static bool NemesisMod_TrySpawnRegular(NemesisMod self, Ped player, string town, bool force)
	{
		List<Acquaintance> hidden = P4CrewSafe.HideCrew(self);
		try
		{
			return self.TrySpawnRegular__orig(player, town, force);
		}
		finally
		{
			P4CrewSafe.Restore(hidden);
		}
	}

	internal static void NemesisMod_ShiftControl(NemesisMod self, District d, Gang g, int delta, string why)
	{
		try
		{
			P4Ground.Begin(self, d, g);
		}
		catch (Exception ex)
		{
			P4Log.Err("grounddir begin", ex);
		}
		try
		{
			self.ShiftControl__orig(d, g, delta, why);
		}
		finally
		{
			try
			{
				P4Ground.End();
			}
			catch
			{
			}
		}
	}
}
