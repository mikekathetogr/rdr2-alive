# ROADMAP — RDR2 Alive
Owner: ideator. Rebuilt 9 Dec 2026 by Claude from Grok's board ("RDR2 Alive: Bottom-Up Build Roadmap", exported 2 Dec) plus everything built since. Full board with every per-mod feature table, test plan and bug history: `docs\grok-board\RDR2-Alive-Bottom-Up-Build-Roadmap.md`. Other Grok pages (storyteller vision, gang disguises, animation candidates, GTA 6 physics ideas): `docs\grok-board\`.
Statuses: CONFIRMED / INSTALLED-UNTESTED / STAGED / BUILDING / KNOWN-BROKEN / ROADMAP-ONLY.


## UPDATE 16 Dec 00:15: ChatGPT installed Outfit 0.7.547, Hostage 0.6.164, NemesisMod 1.0.4.11, Wounds 0.9.9.129, Heat 0.1.4 at 23:24-23:39 (INSTALLED-UNTESTED; Mike playing them since 23:42). Many KNOWN-BROKEN items below claim fixes there; retest before trusting. Insert crash still open.

## CURRENT STATE (15 Dec 2026 22:20 Athens; supersedes the 11 Dec block below)
Rule from Mike 15 Dec 21:34: "dont build anything today ill let chatgpt build it." ChatGPT builds from the public repo https://github.com/mikekathetogr/rdr2-alive (start `docs/HANDOFF.md`; bugs `docs/BUGS.md`, pushed 22:18 commit abe8be6). Owner rule: `OWNERSHIP.md`. Fuller plan: `ROADMAP-20261214.md`.
Installed 14 Dec (INSTALLED-UNTESTED unless noted): Wounds 0.9.9.125, Downed 0.1.36, Favors 0.1.18, BugMark 0.1.2, enemy retreat v1, owner rewrite.
Installed 15 Dec 20:17 (hash MATCH): team grit = Hostage 0.6.161, Outfit 0.7.540, NemesisMod 1.0.4.6. Backups `rdr2\backup-pre-stage-*-20261215-2017xx`.
Test session log 15 Dec: 20:33-20:36 quit at ~20 fps (PerfLog 9-23 vs 41-71 normally, every mod slower evenly, likely PC; restarted). 20:48-22:08 played on the builds above; ended in a crash when Insert (script reload) was pressed - game died re-starting NemesisMod; every mod saved at 22:08 first.
Seen working 15 Dec (not CONFIRMED until Mike says so): enemy retreats and team grit (5 breaks, 2 regroups), auto war on the Laramies (21:23), crew carrying guns to the armory.
KNOWN-BROKEN found 15 Dec (details and fix ideas in BUGS.md, entries 15 Dec 21:00 onwards):
- Name split Outfit vs Nemesis: captives "no record - a stand-in" (boss chain fails), recruit "Moses Mullins" vs "Nathaniel Dunlap", vendetta rows show raw ids. Owner: Nemesis.
- Auto-escort to camp mid-fight (fires in retreat lulls) and auto-recage of a man let out for interrogation. Owner: Hostage/Outfit.
- Interrogation silently "not-started"; Q "Make him kneel" re-fires on a kneeling man; empty informant tip text. Owner: Nemesis/Hostage.
- Released Del Lobo snitched to the law. Owner: Downed/Hostage.
- Laramie men spawn inside the Valentine store / ghost markers (turf owner split Outfit vs Nemesis + indoor spawns). Owner: Nemesis/Outfit.
- War: enemy has no moves of its own (no rescue raids, ambushes, counterattacks); camp raids end as silent stand-offs 77-104 m away. Owner: GangWar2/Outfit.
- Economy: ~$30 unlogged between 20:53 and 21:40; transfers mixed into the ledger; gun fence $56 for 14 guns. Owner: Outfit.
- First aid stops "too far from him" while the follow task moves the man (Moses bled out). Owner: Wounds/Outfit.
- Bartender lie never crossed out in Intel; Insert reload crash in NemesisMod.
ROADMAP-ONLY (Mike's wishes, 15 Dec): war explainer + gang economy screen + war strength in F2/HUD; empty camp raises breakout/raid odds; interrogation approaches (talk/bribe/coerce/intimidate/assault by temper and loyalty); bigger F3 loot radius with full summary; asking a faction (the Army) for work; mass grave / body display; crew personalities and conversations; per-town posted vs limit; plain wording for "boiling", "word has caught up" and refused assaults.
Still open from before: Favours lived-in (`FAVOURS-LIVED-IN-PLAN.md`), wagons (Caravans, DLL only), decompile Caravans/Funerals/GiftCash/Intel/PerfLog into the repo.
## CURRENT STATE (RDR2 Alive set-up, 11 Dec 2026 23:50 Athens; supersedes the 9 Dec tables below)
Live (hash + FileVersion checked 23:45, matches the 21:20 install): Hostage 0.6.141, Outfit 0.7.445, Wounds 0.9.9.85, NemesisMod 1.0.2.2 (2.68e), BugMark 0.1.1, TestBench 0.1.90, GangWar2 2.0.4, DistrictLife 0.1.2, Chronicle 0.1.3, Storyteller 0.1.0, Favors 0.1.13.2, Caravans 0.1.6.1, Heat 0.1.3, Honor 0.1.2, PerfLog 0.1.1, WorldSim 0.1.1, StrictLaw 0.1.0, Funerals 0.1.1, Intel 0.1.1, GiftCash 1.0.1. All INSTALLED-UNTESTED. `scripts\` = 123 files. Last backup: `backups\scripts-pre-install-20261211-20261211-211953`.
STAGED heads (cumulative, install only these; every build UNPROVEN in game, own kill switch):
| Head | Stage | SHA | Folds in |
|---|---|---|---|
| Outfit 0.7.461 + TestBench 0.1.95 | stage-outfit-07461-carrycap | 774CDD8C / 37056C2B | 0.7.446–0.7.460: lived-in favours (hideout, message, roadblock, robbery, rat meet), rescue find, crew gun loot + carry cap 5, unique names, guards don't join, heal target, break/make camp F2, any campfire, My camp tab, hideout visible |
| Hostage 0.6.149 | stage-hostage-06149-bravefight | 132B40B9 | 0.6.142–0.6.148: rob tied, hold fire, grace hold, respawn calm, taken panel, disarm to hands, pickup first, brave fight-back |
| Wounds 0.9.9.100 | stage-wounds-099100-doctorvisit | 151DE7E2 | 0.9.9.86–0.9.9.99: melee disarm, keep holstered, punch placement, med loot, graze knockdown, food, stamina items, drugs (effects, clock, realism, habit, overdose), faint, 9 doctor drugs, doctor visit |
| NemesisMod 1.0.2.6 (2.68i) | stage-nemesis-268i-territoryskirmish | DA5E3DFB | 2.68f–2.68h: no ghost skirmish, gunpoint ride, home ground, territory skirmish uneven sides |
Not installed by choice: Downed 0.1.29 (Mike "we will see"). Next new bug number: BUG-99 (BUGS.md only reaches BUG-81 on file; 82–98 live in session reports, reconcile before numbering).

## Mike's priority line (9 Dec)
Test what's live before stacking more builds: DistrictLife, Chronicle, GangWar2, Storyteller in game. Then decide installs of the staged Wounds 0.9.9.55 and Hostage 0.6.126 + TestBench 0.1.78. Then the queue below.

## Live now (hash-checked 9 Dec 2026, scripts\ read-only)
| Mod | Version | Status | Stage it came from | Evidence |
|---|---|---|---|---|
| Hostage | 0.6.124 | INSTALLED-UNTESTED | stage-hostage-0124-liveground | hash 36D30860… |
| Outfit | 0.7.384 | INSTALLED-UNTESTED | stage-outfit-07384-chronicle | hash 3DF4903C… |
| GangWar2 | 2.0.0 | INSTALLED-UNTESTED | stage-gangwar2-200-chest-notask | hash DF76E6C6… |
| Chronicle | 0.1.1 | INSTALLED-UNTESTED | stage-chronicle-011 | hash ABA6E924… |
| DistrictLife | 0.1.0 | INSTALLED-UNTESTED (loads; demo rows never run) | stage-districtlife-010 | hash F1A4819E…, log start 3 Dec |
| Wounds | 0.9.9.54 | INSTALLED-UNTESTED (`smallentry` PASS 3 Dec) | stage-wounds-09954-koclip2 | hash 61541BAA…, log v0.9.9.54 |
| Storyteller | 0.1.0 (cloud build) | INSTALLED-UNTESTED (`storycore` gates PASS x2, 3 Dec) | stage-storyteller-0100-testbench-0177-cloud | hash 90936E70… |
| TestBench | 0.1.77 (cloud build, 213 rows) | INSTALLED-UNTESTED | stage-storyteller-0100-testbench-0177-cloud | hash 7225C763…, log v0.1.77 |
| NemesisMod | 0.9.8.7 (Nemesis 2.36) | INSTALLED-UNTESTED | stage-nemesis-236-green | hash 5014A3DD… |
| WorldSim | 0.1.1 | INSTALLED-UNTESTED | stage-wave1-bugfixes | hash 8BF5D73A… |
Others live and unchanged since the board: Caravans, Favors, Funerals, GiftCash, Heat, Honor, Intel, StrictLaw (see board sections).

## Staged, not installed (needs Mike's "install <build>")
| Build | What it does | Kill switch | Notes |
|---|---|---|---|
| Wounds 0.9.9.55 + Nemesis bridge (`stage-wounds-09955-bugsession`) | Heart shot no longer instant death (bleeds ~45 s); no fake fall injuries; first spinal hit = stagger not 8–12 s ragdoll; new H health card; Wounds yields H during Nemesis interrogation; `[IMPACT]` rifle-knockback logs | `[Realism] HeartShotKills`, `[Falls] VerifiedContact=false`, `[HMenu] RefreshedCard=false`, `[HMenu] YieldExternalMenus=false`, `[Impact] Diagnostics=false` | Installs Wounds.dll AND NemesisMod.dll together |
| Hostage 0.6.126 (`stage-hostage-0126-persistclean`, includes staged 0.6.125 grit-log) | On load, adopts leftover saved hostages instead of duplicating; makes invisible ones visible; deletes proven extras (BUG-79/80) | `[PersistClean] Enabled=false` | Accepts live 0.6.121–0.6.125 |
| TestBench 0.1.78 (`stage-testbench-0178-persistclean`) | `persistclean` row on top of TestBench 0.1.77 *hmenuoverlap* | — | WARNING: three different builds are called 0.1.77. 0.1.78 is built on `testbench-0177-hmenuoverlap`, not on the live cloud 0.1.77, so installing it would likely drop the live Storyteller rows (`storycore` etc.). Needs a rebuild on the live tree first |
| Storyteller 0.1.0 core-alt (`stage-storyteller-core-010-testbench-0177`) | Alternate Storyteller (scouts + deserters only) | — | SUPERSEDED by the live cloud build; do not install |

## Since the board export (2 Dec → 9 Dec)
- Installed 2 Dec 19:45: Hostage 0.6.124, Outfit 0.7.384, GangWar2 2.0.0, Chronicle 0.1.1, TestBench 0.1.70.
- Installed 3 Dec: DistrictLife 0.1.0 + TestBench 0.1.71; then Wounds 0.9.9.54 + TestBench 0.1.76; then Storyteller 0.1.0 + TestBench 0.1.77 (cloud). Played 3 Dec ~04:54 and ~05:44 Athens.
- Storyteller 0.1.0 (cloud) shipped: rival scouts, supply wagon, deserter, camp raid. Deferred: scarred survivor returns, mid-war truce (missing APIs).
- DistrictLife 0.1.0 = roadmap step 3 "District visuals". Left out: shop closing, road patrols, Turf screen line (needs an Outfit build reading `DistrictLife.v1.Why`).

## Next up (queue, priority order, from CLAUDE.md §7)
1. Mike's in-game test of the live builds (TestBench rows: `distlife`, `distlifecap`, `distlifeoff`, `chronself`, `chronhostage`, `chronnew`, `gw2chest`, `gw2notask`, `gw2probe`, `kopunch`, `kopunchfree`, `kopunchcuff`, `gbench`, `dsprun`, `dsppick`, `dspself`).
2. Install decisions on the staged builds above.
3. Remove the TestBench rows for features Mike already confirmed (staged TestBench build).
4. MOD-318: read-only trace of `NpcWeaponDamageMult` in Wounds (`dmg-multiplier-trace-20261202.md`).
5. MOD-289 ROE rename; 292 SpawnWithHorse toggle; 298 crew auto-drop for downed armed enemies; 301 captive bleed-out / crew heal stop / downed check / wagon anim; 304 invisible-ped diagnostic (BUG-60); 309 bugs 54, 55, 57; 311 crew hogtie anim + captive auto-heal; 312 Moses Bryce kneel clip; 313 second invisible man; 314 dead-card header name; 317 animation logger + PoleShift spawn logging; 319 TestBench animation player; 321 spawn-my-squad option; 334 player stuck in animation (BUG-71).
6. Outfit build that shows DistrictLife's "why" line on the Turf screen.
7. Storyteller: scarred survivor returns + mid-war truce (need Wounds identity API and GangWar2 end-war command, see `storyteller-core-20261203\API-CONTRACTS.md`).
8. Then the big roadmap: memory + returning enemies → stakes realism flag → remaining events in batches. Random ambushes stay off until the forced ambush test passes. No RedM server unless Mike says so.

---
# From Grok's board (verbatim, as of 2 Dec)
### Status legend and agreed test order

| Status | Meaning |
|---|---|
| CONFIRMED | Mike tested it in game and said it works. Never retest. Hidden from TestBench. Marked only where his own words are on record. |
| INSTALLED-UNTESTED | Live on Mike's PC, not confirmed by Mike in game. |
| STAGED | Built and staged, not installed. Install needs Mike's explicit go. |
| BUILDING | Modder is building it now (stage only). |
| KNOWN-BROKEN | Mike or the logs showed it failing, and it is not fixed in a live build. |
| ROADMAP-ONLY | Design or idea. Nothing built. |

Test order Mike agreed (dependency order):

| Step | What Mike tests |
|---|---|
| 1 | Riders (TestBench rows 1, 5, 10: test riders as real gang members): DONE, CONFIRMED |
| 2 | Headshot drop (Wounds 0.9.9.46 kill path): DONE, CONFIRMED. Crew-kill animation is still untested |
| 3 | Hogtie: basic crew hogtie / crew tie CONFIRMED by Mike 1 Dec ~23:30 (pipeline). The 1-in-10 failure (MOD-222) stays OPEN / KNOWN-BROKEN. |
| 4 | Simple surrender / manual gunpoint hold-up (yes/no with progress bar; aim or approach with weapon drawn): CONFIRMED by Mike ~23:30 (pipeline) and ~23:33 (gunpoint works). Fake surrender and the frozen hands-up pose are separate rows, not automatically resolved. Grit-surrender timing bugs stay OPEN. |
| 5 | ROE (3 modes; 0.7.363 names installed 00:11, live in 0.7.368). NEXT among remaining agreed-order items. Testlist rows looked done on a screenshot, but BUG-54 shows ROE FAIL (TAKE THEM ALIVE). Not CONFIRMED. |



### Pending decisions (Mike call)

| Decision | Status | Note |
|---|---|---|
| Lead to camp versus 'tell him to follow me' | DECIDED: remove 'Lie down' and 'Lead him to camp' from the Hostage G panel (MOD-281, now LIVE in Hostage 0.6.104.0, installed 22:50) | Mike 1 Dec ~21:47: they are functionally the same for him (lead to camp works, CONFIRMED; follow-me later degraded). Mike asked at 22:11 for both rows to come out of the G panel. Staged in Hostage 0.6.103 (23:05), live since the 0.6.104.0 install of 1 Dec 22:50 (verified by SHA, untested); test 2.2 (Lie down, one fall) can no longer run |
| Lawmen excluded from crew tie, heal and hostage | DECIDED YES: allow lawmen (MOD-274, MOD-280 installed 1 Dec 22:50, untested) | Mike said YES on 1 Dec (relayed by modder 22:01). Collapsed captive stays captive: Mike also said YES. Both are INSTALLED 1 Dec 22:50 (Hostage 0.6.104.0, Outfit 0.7.362.0), not tested Update 2 Dec: see the new 'Loma excluded from crew tie' decision row (wording recorded as spoken; allow-lawmen feature not reversed). |
| Loma excluded from crew tie | DECIDED YES (2 Dec, Mike, on a call) | 2 Dec, on a call, Mike: 'Loma excluded from crew tie' decided YES. No row on this Page is named Loma. Closest item is Lawman/Lawmen excluded from crew tie, heal and hostage, which was DECIDED YES on 1 Dec as ALLOW lawmen (MOD-280 A, installed 22:50, still INSTALLED-UNTESTED). Voice may have said Lawman. The 2 Dec wording is recorded here as spoken. The installed allow-lawmen feature is not reversed, because a clear restatement that lawmen should now be excluded was not given. |
| Limb / kneecap hits ([LimbHit]) | INSTALLED, awaiting Mike confirm | Built as Wounds 0.9.9.47, live in 0.9.9.48. TestBench PASS 02:28:39 on retest. Not CONFIRMED (no relayed words from Mike saying it works). Log PASS (not words from Mike, not CONFIRMED): leg shot 02:28:34 (same retest as TestBench PASS 02:28:39 / BUG-53 closed). Not CONFIRMED. 2 Dec, on a call: Mike thinks they work, probably working, not yet fully confirmed. Status stays INSTALLED-UNTESTED on the feature row. Not CONFIRMED. |
| Our own event system (staged gang shootouts) | INSTALLED, default OFF, awaiting test | Live in Hostage 0.6.108.0 [Events] as of 2 Dec ~02:12. Default [Events] Enabled=false. Not proven in game. Not CONFIRMED. Log PASS (not words from Mike, not CONFIRMED): forced ambush, 3 armed men at 70 m, 02:33:21. Events still default OFF. Not CONFIRMED. Not CONFIRMED. 2 Dec, on a call: Mike is trying it now. Feature row stays INSTALLED-UNTESTED (already live). Not moved to STAGED. |
| Crew proc the same auto gun-drop as Mike's injured hold-up (MOD-298, [CrewDrop]) | INSTALLED, awaiting test | Live inside Hostage 0.6.108 (from 0.6.105). Not CONFIRMED. Log PASS (not words from Mike, not CONFIRMED): CREWDROP FORCE DROP 02:17:01 and 02:21:35. Not CONFIRMED. |
| NpcWeaponDamageMult = 1.3 in Wounds.ini (NPC-fired guns only) | AWAITING MIKE'S DECISION | AWAITING MIKE'S DECISION. Live Wounds.ini [Player] NpcWeaponDamageMult = 1.3 raises damage from NPC-fired guns (not Mike's). Proven in the file, not new in 0.9.9.48. Hard drops seen were LimbHit leg shots by design. Listed as an open decision 2 Dec ~02:50. |
| Fix for BUG-59 (HoldWalkGuard cannot stop a dismounted runner) | DECIDED it is a bug; fix proposed, not yet approved or built | Mike 2 Dec: a dismounted held man who runs (Elmo Ivey) is a bug. Cause: HoldWalkGuard soft path cannot stop a dismounted runner. No go to build the fix yet. |
| Revenge squad from fled men (part of Hostage 0.6.111 Build C) | DECIDED YES, design (2 Dec); build is BUILDING, not installed | Mike approved a revenge squad from fled men. Build C is not installed; modder installs A, B, C only after building and verifying, game closed, backup first. |
| Builds A/B/C (Hostage 0.6.109-0.6.111) | INSTALLED 03:04, awaiting test, flee UNPROVEN | Installed on Mike's go as the C stage (live 0.6.111 / 0.1.46). Not CONFIRMED. Flee stays UNPROVEN until seen in play. |
| [VisDiag] read-only diagnostic for BUG-60 / BUG-65 | STAGED, waiting on Mike's yes | Not installed. The 03:04 install did not include it. Mike has not said yes. |
| Install staged StayPut 0.6.112, leftover-rider 0.1.48, ArrestSnap 0.6.113, PostFightCheck 0.7.369 | INSTALLED 13:18 inside the live 0.6.115 / 0.1.57 / 0.7.372 set, awaiting test | Per bugreporter. Those staged fixes are now in the live heads. Not CONFIRMED. |



### Events (research done, nothing built; needs Mike's go)

| Feature | Status | Evidence / note |
|---|---|---|
| Our own event system (staged gang shootouts) | INSTALLED-UNTESTED | ROADMAP-ONLY, research done 1 Dec 2026 by modder, nothing started, build waits on Mike's go. PROVEN vs inference kept. (1) Rockstar: events are authored, not procedural (Rob Nelson, GamesBeat: in-world events 'have to be scripted'). Community decompile (JayKoZa 1311.12) shows about 120 beat_* scripts (e.g. beat_pickpocket, beat_hostage_rescue), 31 ambush_* scripts by faction/layout (e.g. ambush_odr_road_robbery), 11 hideout_* scripts. A data table in init_all_sp.c registers each beat with script name, distance (30-90 seen) and flags; beats take a global one-at-a-time lock via GET/SET_RANDOM_EVENT_FLAG. So: authored scripts chosen by a data table plus a lock (partly inference). (2) Reach: confirmed natives for spawning/AI (CREATE_PED, relationship groups, TASK_COMBAT_PED, SET_PED_AS_GROUP_MEMBER), event lock flag, ADD_POP_MULTIPLIER_AREA, scenario enable/disable, law dispatch (_SET_LAW_DISABLED, _CREATE_LAW_DISPATCH_RESPONSE_FOR_COORDS). NOT found: any public way to launch vanilla beat_, ambush_ or hideout_ scripts or edit the table; script-launch from ScriptHook unknown. Existing mods (Random Events Mod, Random World Encounters, Ambient Gang II) use timer plus chance roll plus spawn near the player, with mission/camp/town checks and distance despawn. (3) Replicable as our own event system: small event classes (preconditions, layout, roles, end rules, cleanup), trigger loop with chance, a single-event lock, blocked in missions/camps/wanted and about 90 s after a fight, cleanup by distance. Already have TestBench SpawnCore/SpreadCore, Outfit SpawnPointNear/relationship groups/TASK_COMBAT_PED, Hostage surrender/hogtie. Gaps: no event table, lock or trigger loop. Risks: ped pool limits, fighting vanilla law/ambient peds, spawn reliability. Next step if Mike agrees: prototype one ambush plus one hostage scene behind a kill switch (features ship ON with an ini kill switch; the prototype switch default is for Mike to decide). Cross-links: Attacks on enemy camps, rival routines revealed by intel, Heat hit squads, GangWar / GangWar2, Outfit investigations. INSTALLED-UNTESTED 2 Dec in live Hostage 0.6.108.0 [Events] (SHA 0B56B3C4...FE30BF, 1265 tests). DEFAULT OFF: [Events] Enabled=false. Prototype: one authored ambush_gang (3-5 men, 70 m ahead), timer 120 s, chance 25%, single-event lock, blockers (mission, camp, law fighting you, crowd, 90 s after a fight, 10 min cooldown), cleanup by distance. TestBench 0.1.43 has a Forced gang ambush row. Not proven in game. History: ROADMAP-ONLY research 1 Dec, needs Mike's go; staged then installed ~02:12 inside 0.6.108. Not CONFIRMED. Log PASS (not words from Mike, not CONFIRMED): forced ambush, 3 armed men at 70 m, 02:33:21. Events still default OFF. Not CONFIRMED. 2 Dec, on a call: Mike is trying the event system now. Status stays INSTALLED-UNTESTED (already live inside Hostage 0.6.108 / 0.6.111, default [Events] Enabled=false). Not moved back to STAGED, because that would drop the install history. Not marked CONFIRMED. |



### Living world / storyteller (Chronicle 0.1.0 STAGED, not installed; rest ROADMAP-ONLY; vision Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87)

| Feature | Status | Evidence / note |
|---|---|---|
| Chronicle journal built from existing event logs (build first) | STAGED | ROADMAP-ONLY, not built. Mike 2 Dec ~18:17: more interactivity, a lived-in feel, RimWorld storytelling. Build this first: a plain written chronicle journal built from the event logs that already exist, so the stories the hostage and wound systems create are recorded.  Guardrails (Mike's standing rules): ship ON with an ini kill switch, ped caps so the game stays at 60+ fps, gang bosses stay at their bases, Valentine is never safe. Nothing built. Update 2 Dec ~18:49: Mike confirmed the chronicle / journal like RimWorld's log is wanted, and it stays first in the build order. Full vision Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87. Update 2 Dec ~19:13 (modder): STAGED, not installed, not played in game. Chronicle 0.1.0.0 (SHA 3686B80FF8EF69B6EBDA2CEFDC79581BB970BC6AAA3515065C1F076D6EA90A6E), stage-chronicle-010, plus Outfit 0.7.384.0 (SHA 3DF4903CE408FB114D65CB862172C6967DF1ED2EBFD2C337F3BD12905F40BCA1, stage-outfit-07384-chronicle, cumulative over 0.7.383/382) and TestBench 0.1.69.0 (SHA 6DBA40C69F8F73513C4731F9E2A59A4F53EA407DAFF840AA266F42FDBF7284E9, stage-testbench-0169-chronicle, cumulative over 0.1.68). PC re-hash matched. A readable journal saved with the game (Chronicle.save.json, 500 entries rolling, 3 backups). It opens as a new Chronicle tab in the Outfit F2 menu (right arrow pages to it), no new hotkey. Entries look like 'Day 4, 21:40, Valentine: ...'. Covers hostages tied, let go, escaped, recaptured, executed, died or questioned; player and crew serious wounds, deaths and revives; GangWar2 wars declared, burned out or surrendered with terms; other WorldSim.v1.Note streams (Caravans, Funerals, Heat, Favors...); and Outfit money lines. Kill switch [Chronicle] Enabled=false; Outfit [Chronicle] Tab=false and Feed=false = exactly 0.7.383. NOT covered: GangWar2 assault results and tribute payments, Hostage released-by-api / despawned / hogtie events, strangers' deaths, per-item camp ledger lines, crew joined or left. Permadeath and Iron Man are not built (still open decisions). WorldSim is already live and has its own Ctrl+F8 chronicle (WorldSim.Chronicle.txt); Chronicle never takes over WorldSim.v1.Note, it only listens. Tests: Chronicle 132 pass; Outfit 8172/8173 (the one fail is the old RangeRaise test, same on 0.7.382/383); TestBench 3441 pass. Unproven in game. This row moves from ROADMAP-ONLY to STAGED. Awaiting Mike's install word, game closed, backup first, for: Outfit 0.7.384, GangWar2 2.0.0, Chronicle 0.1.0, TestBench 0.1.69, Hostage 0.6.124. |
| District state visuals: lookouts, patrols, markers, fewer civilians, shops closing, reason shown on the Turf screen | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike 2 Dec ~18:17: he wants to see a gang's effect on a place. District state visuals: lookouts and patrols, campfires and markers, fewer civilians, shops that close, and the reason shown on the Turf screen.  Guardrails (Mike's standing rules): ship ON with an ini kill switch, ped caps so the game stays at 60+ fps, gang bosses stay at their bases, Valentine is never safe. Nothing built. Update 2 Dec ~18:49: the fuller vision adds kids and mothers walking the streets (currently missing) and keeps lookouts, patrols, markers, shop closings and the Turf-screen reason. See the new 'District liveliness' row. Full vision Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87. |
| Storyteller director: tension-paced events from world state, about six starters (camp raid, scouts, supply wagon, ransom, spared man returns, family revenge, rival takes a building) | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike 2 Dec ~18:17: RimWorld-style storytelling. A storyteller director that picks one tension-paced event at a time from the current world state. About six starter events: a camp raid, scouts casing a district, a supply wagon, a ransom offer for a tied man, a spared man returns, revenge from a killed man's family, a rival takes a building.  Guardrails (Mike's standing rules): ship ON with an ini kill switch, ped caps so the game stays at 60+ fps, gang bosses stay at their bases, Valentine is never safe. Nothing built. Update 2 Dec ~18:49: the starter list is kept; 19 new events (including gang infighting and building takeovers) are on a new row and on the vision Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87. |
| Persistent grudges and returning enemies who carry scars and limps; crew injuries and loyalty | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike 2 Dec ~18:17: the game should feel lived in. Persistent grudges and returning enemies who still carry their scars and limps; crew injuries, grudges and loyalty from the same events.  Guardrails (Mike's standing rules): ship ON with an ini kill switch, ped caps so the game stays at 60+ fps, gang bosses stay at their bases, Valentine is never safe. Nothing built. Update 2 Dec ~18:49: people remembering what you did is confirmed and is already partly on Nemesis. Full vision Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87. |
| Campaign variance is the core principle: no two saves or runs are the same | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike dictated a fuller storyteller / world-layer vision on a call 2 Dec ~18:49. Full Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87 (tagged as staged roadmap input, nothing to install). Core principle: no two saves or runs are the same. Campaign variance is the seed of the storyteller layer (gang temperaments and starting conditions differ per run; the seed is shown in the chronicle). Nothing to install. |
| Permadeath option, permadeath-vs-normal save choice, and Iron Man mode | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike dictated a fuller storyteller / world-layer vision on a call 2 Dec ~18:49. Full Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87 (tagged as staged roadmap input, nothing to install). At the start of a save you choose: normal save, permadeath save, or Iron Man. Permadeath is an option under conditions. Those conditions are open for Mike to set (candidates on the vision Page: a lethal Wounds state with no help in time, an execution after capture, or death while hogtied). Iron Man: nothing comes back (no reload, no resurrection, one overwritten save, ended on death). Enforceability is open: how Iron Man can stop reloads without a risky change to Wounds or the save files, to check with modder before design. Nothing to install. |
| District liveliness: more civilians, kids and mothers on the streets (currently missing) | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike dictated a fuller storyteller / world-layer vision on a call 2 Dec ~18:49. Full Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87 (tagged as staged roadmap input, nothing to install). District liveliness: more civilians in the streets, including kids and mothers walking (these are currently missing), plus lookouts and patrols, campfires and markers, fewer civilians and closing shops when a gang is losing, with the Turf screen telling you why. Related earlier row 'District state visuals' (18:17) is kept. Ped caps for 60+ fps. Nothing to install. |
| Stakes-based realism: shooting is realistic only when something is at stake | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike dictated a fuller storyteller / world-layer vision on a call 2 Dec ~18:49. Full Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87 (tagged as staged roadmap input, nothing to install). Stakes-based realism: shooting only needs to be realistic when something is at stake, for example protecting a family from a home invasion, or breaking in on someone who owes you money; otherwise treat it as a game. The storyteller would flag a stakes moment and Wounds would read the flag. Wounds stays the sole master of body state; guns stay vanilla. Nothing to install. |
| Expanded storyteller events: 19 new, including gang infighting and building takeovers | ROADMAP-ONLY | ROADMAP-ONLY, not built. Mike dictated a fuller storyteller / world-layer vision on a call 2 Dec ~18:49. Full Page: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/fd3cbd1a-ee99-449c-b423-9538dd472e87 (tagged as staged roadmap input, nothing to install). Nineteen new storyteller events on top of the seven already named on the earlier storyteller-director row (which is kept). The 19: gang infighting; building takeover; lieutenant's coup; deserters on the road; protection racket; home invasion; debtor's hideout; crew man taken; the scar comes back; funeral; truce offer mid-war; tip from a spared man; arson on a shop; caravan crossing; lawmen sweep; hurt crew man; loyalty crisis; bounty hunters; quiet season. Infighting and building takeovers are included. Full write-up of each event is on the vision Page. Nothing to install. |



### Roadmap only: design and future (nothing built)

| Feature | Status | Evidence / note |
|---|---|---|
| Living targets: mission targets, hostages and captured men get daily-life activities | ROADMAP-ONLY | Favor targets are in Favors 0.1.9 (above); the rest is design only |
| Elusive bosses: very hard to track, always with bodyguards, Mike must be sneaky or disguised | ROADMAP-ONLY | Design only, not started |
| Disguises and outfit-based wanted (GTA 6 style): dress as a gang, change your look for less heat | ROADMAP-ONLY | Design only. Research: https://cursor.com/canvas/store-ae441b85-6500-411d-9050-0a5e48585336/08040eb1-31f6-4b68-91a5-522d897a0daf . Open idea (Mike 03:01, undecided): act as an assassin, e.g. dress as a gang to get close to a guarded boss. Not decided, not building |
| Rival routines revealed by intel (schedule-based rides Mike can ambush) | ROADMAP-ONLY | Pending feature Cross-link 1 Dec: see the new Events section, 'Our own event system (staged gang shootouts)'. |
| Snow seasons (map-wide snow is possible; snow-free peaks are not) | ROADMAP-ONLY | Pending feature Note 1 Dec: No weather mod exists (never built, staged or installed). Only these exist: the unbuilt Valentine-snow / snow-seasons ideas, Outfit 0.7.223 read-only snow effects, and the TestBench 'Make it snow' / 'Weather back to normal' rows (note only, no status change). |
| Attacks on enemy camps | ROADMAP-ONLY | Pending feature Cross-link 1 Dec: see the new Events section, 'Our own event system (staged gang shootouts)' (ROADMAP-ONLY, research done, needs Mike's go). |
| Marston cosmetics: Patek Philippe watch | ROADMAP-ONLY | Not started |
| Heat tab in F2; organ X-ray; hostage group talk | ROADMAP-ONLY | See their lanes above |
| Escort (needs the CaravanEscort mod), live fights for hunts and waves, horse gun storage, SPEC-05 locked interiors, cage props, transfer wagons | ROADMAP-ONLY | Not built |
| Long-term reset of honor, power and all of Mike's stuff | ROADMAP-ONLY | Future, not now |
| N = buy supplies at ANY vendor (medical, guns for the armory, bullets for men) | ROADMAP-ONLY | Future, do not build now |
| Finite ammo for everyone | ROADMAP-ONLY | Future, do not build now |
| Per-man crew inventory page (guns, ammo, take back, hand over) | ROADMAP-ONLY | Future, do not build now |
| Nuanced per-personality grit thresholds (brave about 45, coward about 60) | ROADMAP-ONLY | Idea; Hostage 0.6.84 layered grit partly covers it |
| RedM live server in the Arma Antistasi style (a later separate rewrite project) | ROADMAP-ONLY | ROADMAP-ONLY: start with one system on a test server after the single-player build is verified |
| Recruit wounded men; faction identification; more idle animations; outpost place names; locking onto crew gives vanilla stranger dialogue | ROADMAP-ONLY | Deferred, low |


### Staged mods on IDEATOR's box (none installed) and parked mods

| Feature | Status | Evidence / note |
|---|---|---|
| Further cosmetic labels build (beyond live 0.7.368 CrewLabel) | BUILDING | BUILDING at modder as of 2 Dec. The already-live 0.7.368 [CrewLabel] A rider patched up / You patched up text is INSTALLED-UNTESTED and is a separate row. Two-phase gate and surrender tuning are done (live 0.7.367 and 0.6.106). |
| GangWar (10v10, F3 assault order, slot 22) | STAGED | Staged; needs an Outfit hook |
| GangWar2 (timed multi-squad wars, surrender terms, slot 28) | STAGED | Staged; Outfit and Wounds hooks held Update 2 Dec 17:58: Mike said GO ('build the next big build'). GangWar2 2.0.0 hooks are now BUILDING (tribute into the camp chest via AddCampCash; no re-tasking while assaulting). Staged only, nothing installed. This row was STAGED (hooks held); it is not installed and is not CONFIRMED. Update 2 Dec ~18:01 (modder): GangWar2 2.0.0 hooks remain BUILDING, staged only, nothing installed. Update 2 Dec ~18:19 (modder): hooks are built and this row moves from BUILDING to STAGED. GangWar2 2.0.0 SHA DF76E6C6...CF1E32BA with Outfit 0.7.383 hooks (AddCampCash and NoRetask). Staged only, nothing installed, nothing played in game. Mike has not said install. |
| GangWar2 2.0.0 [ChestNoTask] (SHA DF76E6C6...CF1E32BA): tribute to camp chest, no re-task; fresh staged install, 65 tests | STAGED | STAGED only, not installed, not played in game, 2 Dec ~18:19 per modder. Mike has not said install. GangWar2 2.0.0 (SHA DF76E6C6051D1CCFC317017A50708A44155EF4066266A15B511B5ABFCF1E32BA), stage-gangwar2-200-chest-notask. Fresh install (no GangWar2 is live on the PC). 65 tests pass. No KatHub or Newtonsoft. [Terms] TributeToChest=true (wallet fallback if the chest refuses), [Assault] NoRetask=true, publishes IsAssaulting. History: previously STAGED without these Outfit hooks, then hooks BUILDING after Mike's 17:58 go, now STAGED with the hooks. Nothing installed. |
| Hideout (holding cell; doctor paid from the Purse, slots 23 and 27) | STAGED | Staged; Purse payment needs an Outfit hook |
| GangLaw (law towns, Straw Boss, slot 24) | STAGED | Staged; beatdown, captivity and ransom not in this build |
| ParleyAlly (3-day pact with a rival boss, slot 26) | STAGED | Staged; ally only adds strength in a war |
| CaravanEscort (named squad guards sent caravans, slot 29) | STAGED | Staged; needs the Outfit raid hook |
| AliveTalk step 1 (typed subtitles, slot 25) | STAGED | Staged. Voice steps 2 and 3 were cut by Mike (29 Nov) |
| Downed, Needs, EnemyBlips | ROADMAP-ONLY | Parked; stay uninstalled unless Mike asks |
| Catalogue bisect step 0 (stage-diag-catalogue-step0) | STAGED | Needs Mike's go on his PC; removes the ScriptHookRDR2 1.9 Tester files for one vanilla run |



### Test plan: NO ROW YET, seen working, not built

NO ROW YET (needs a TestBench row, a log check or an ini line): 1.13, 1.14, 1.15, 1.16 (log), 2.1, 2.20, 2.23, 2.24, 3.14, 3.16 (camp menu itself), 3.17, 3.18, 3.21, 3.22, 4.6 (law-in-fight part), 4.9 (buy-back), 4.12, 4.23, 4.24, 4.26; also 0.1, 0.3, 0.4 are log/ini checks, not rows.

Seen working already, left off the plan: WORKS-SEEN-BY-MIKE per IDEATOR's roadmap (29 CONFIRMED): soft ragdoll, shotgun behaviour, headshot drop, H card look and hold-H, tap-H HUD, one dressing per limb, gun under a body, N shop at the doctor, riders, cut loose, Interrogate/Pick up, release from cage, Lie down stays down, Lead to camp, Silas escort, surrender of regular enemies, F3 look and Go there ring, tie-all prompt visible, turf reasons, posting men turf share, Nemesis name tags / ride-with-me / dead nemesis, StrictLaw bribe, Caravans smooth, Funerals overlay. Also seen this evening (not retested): F3 "Take hostages to camp" (22:20 and 22:28), the 12-hostage cap message.

Not built (nothing to test): Gravity blood drips (code off by default), posture patch, exit-hole control, organ X-ray, dismemberment, hostage group talk, held people in real structures, daily life for held crew, guard man, Heat tab in F2, visible vest, double cup step 2, Patek watch, outposts (installed disabled), crew medics at camp, performance build, per-man kit, GangWar, GangWar2, Hideout, GangLaw, ParleyAlly, CaravanEscort, AliveTalk, Downed/Needs/EnemyBlips, living targets, elusive bosses, disguises, rival routines, snow seasons, attacks on enemy camps, N-buy at any vendor, finite ammo, crew inventory page, per-personality grit, RedM server, long-term reset; plus the bugs with no fix yet: frozen tied pose, sit poses, cage crouch, invisible NPC, combat grit log (0.1.33), split ROE rows (0.1.34), hogonly forced surrender.

NEEDED TEST (1 Dec ~23:30, observation, not a pass/fail yet): a real-kill Loot test. Arms stockpile was 0/40 while the gun chest was 12/12 (separate Outfit lists). BagGuns found '0 gun objects seen' after 4 fights, so nothing was bagged. Cause UNPROVEN. Related test-plan items: 3.3 (bagguns status) and 3.12 (riders bag dead men's guns).



### Observations (to investigate, not bugs)

These are observations to investigate, not bugs. They are not counted in the Table A totals.

| When | Observation | Note |
|---|---|---|
| 1 Dec ~23:17, grit grid (cgrit33) | Lawmen ragdoll after every shot (Mike calls it interesting) | Lawmen ragdoll after every shot (Mike calls it interesting). Found ~23:17, grit grid test (cgrit33). Live: Hostage 0.6.104, Outfit 0.7.362, TestBench 0.1.34, Wounds 0.9.9.46 (all INSTALLED-UNTESTED). Context: vanilla Valentine lawmen arrived mid-test (Outfit 23:15:57 'law in the fight - 1 lawman shooting, not gang business'; Mike hurt then killed a lawman 23:16:25 to 23:16:29, heat 11.9, Marked) and interfered with the tie sequence. Mike decided earlier (1 Dec) that crew may tie, heal and take lawmen hostage (MOD-280). Cause UNPROVEN: could be a Wounds 0.9.9.46 effect on lawman peds or a vanilla lawman reaction; logs not yet read for it. Related: MOD-274, MOD-280. Nothing changed. Tag OBSERVATION, to investigate, NOT a bug, not counted in bug totals. |
| 1 Dec ~23:22, screenshot | Abel could not bring Mose back; F3 Take hostages to camp greyed by design (no free pole); ROE still on old words | Observation 1 Dec ~23:22 (Mike's screenshot, to investigate, NOT a bug, not counted). Toast: 'Abel [Test rider] couldn't bring Mose [Test rider] back. Wounds has him.' while '[Hold H] Check wounds - Mose (Test rider)' is showing (Mose wounded or being treated; Outfit logs 'Wounds (being treated) let go' hand-backs). Same screen: F3 'Take hostages to camp' is greyed (log 23:21:30 'no free pole, cage or wagon', an Outfit gate, not Hostage) and the ROE row still uses the old words 'ROE: Go straight for them (9 = next: Ignore them, keep fighting)' because live Outfit is 0.7.362 (0.7.363 ROE names are only staged). FYI: Mose (test rider) died of blood loss at 23:21:17 after being the patient. |
| 1 Dec ~23:22, combat 13 | Mike says he got insta-killed; logs show no rider died; enemy E1 dropped fast, no death logged | UNCONFIRMED observation 1 Dec ~23:22 (NOT a bug, not counted). In the 1-enemy vs 3-riders grit test (combat 13, 23:22:22) Mike says 'he got insta-killed'. Logs show NO rider died (summary at 5 s: 3 fighting, 0 down, 0 dead). The man who dropped fast is the enemy (TestBench 'E1 down t=2 s'). Wounds logged a HeavyRevolver stomach hit (liver, spine, lung, 0% blood lost) at 23:22:24, then a spine body shot and 'DOWN, conscious (spinal cord)' at 23:22:53; no death is logged for him. Not a headshot in the log. Who Mike meant is UNPROVEN. UPDATE: UPDATE 1 Dec ~23:32, per modder's log read (replaces the earlier unconfirmed 'he got insta-killed' note): FOUND. Combat 13 at 23:30:19: test rider R3 Hollis (ped 6278914) died instantly at 23:30:24.401 from one HeavyRevolver hit (E=320 ft-lb) through the left side of the chest, exit right lower back, organs Lung/Heart/Spine; Wounds verdict 'heart destroyed (gunshot through the heart)', method=geometry, blood 100, hp 1966, downed=True. Shooter = the enemy ped 6279426 (Thaddeus Crump, he surrendered at t=10 s). Not a headshot. This is a Wounds 0.9.9.46 organ kill path (heart), not the limb/ragdoll logic. The earlier 23:22 and 23:23 1v3 runs had no rider deaths. The 23:22 report (enemy E1 dropped fast, no rider death in that run) stays as history. Not counted as a new bug: this is the live organ kill path doing what it does. |
| 1 Dec ~23:24 | The trigger thing works (Mike's words; feature unassigned) | Unassigned confirmation 1 Dec ~23:24: Mike said 'The trigger thing works' during grit testing (relayed by modder). The exact trigger was not named. Modder's guess (unconfirmed) is the surrender or give-up trigger in the grit rows. Recorded as Mike's wording only; no specific feature row is marked CONFIRMED for it until Mike says which. |
| 1 Dec ~23:32 | They run almost always (flee); logs show fled=0 | Observation 1 Dec ~23:32 (not a bug, not counted): Mike says in grit grid tests 'they run almost always' (enemies flee instead of surrendering). Logs do NOT show it: TestBench-grit.log has fled = 0 in every run since the 23:11 relaunch. Runs: combat 33 #1 (23:13): 1 surrendered, 2 died fighting, 0 fled; combat 33 #2 (23:15): 3 surrendered (8/9/19 s), 0 fled; combat 13 (1v3) 23:22: down at 2 s, no surrender; 23:23: died fighting; 23:30: 1 surrendered at t=10 s, 0 fled; combat 51 (5v1) 23:30: 5 'still fighting or gone' after 6 s. The 'still fighting or gone' bucket could hide runners. Flee is not a separate trigger in the grit threshold: grit threshold 50 only decides give-up; Wounds' pain phase (fight/flee/beg) adds grit points (PainFlee 10, PainBeg 20) and otherwise running is vanilla AI. UNPROVEN whether Mike saw runners in a run the log counted as 'gone'. Cross-linked to the surrender-threshold family. Nothing changed. |
| 1 Dec ~23:32 | Insta-killed rider FOUND: Hollis, heart shot (replaces unconfirmed 23:22 note) | UPDATE 1 Dec ~23:32, per modder's log read (replaces the earlier unconfirmed 'he got insta-killed' note): FOUND. Combat 13 at 23:30:19: test rider R3 Hollis (ped 6278914) died instantly at 23:30:24.401 from one HeavyRevolver hit (E=320 ft-lb) through the left side of the chest, exit right lower back, organs Lung/Heart/Spine; Wounds verdict 'heart destroyed (gunshot through the heart)', method=geometry, blood 100, hp 1966, downed=True. Shooter = the enemy ped 6279426 (Thaddeus Crump, he surrendered at t=10 s). Not a headshot. This is a Wounds 0.9.9.46 organ kill path (heart), not the limb/ragdoll logic. The earlier 23:22 and 23:23 1v3 runs had no rider deaths. The 23:22 report (enemy E1 dropped fast, no rider death in that run) stays as history. Not counted as a new bug: this is the live organ kill path doing what it does. |
| 1 Dec ~23:30 | Camp props spawned; Proper cell is a stat upgrade with no new prop (wish: visible cell) | Visible change when buying the 'Proper cell' camp upgrade. Unproven wish, 1 Dec ~23:30. Camp props already spawn (log 'camp up: 9/9 props poles=2 cage=True wagon=True captives=8'). The 'Proper cell' upgrade bought at 23:28:41 is a stat upgrade (escape -5%) and spawns no new prop. Mike expected a visible cell and did not see one (the cage is 8.5 m from camp centre, not in his screenshot). ROADMAP-ONLY, not built. |
| 1 Dec ~23:30 | Arms stockpile 0/40 vs gun chest 12/12; BagGuns saw 0 guns; needs a real-kill Loot test | Observation 1 Dec ~23:30 (not a bug, not counted): Arms stockpile 0/40 while the gun chest is 12/12. They are separate Outfit lists. BagGuns found '0 gun objects seen' after 4 fights, so nothing was bagged. Cause UNPROVEN. Needs a real-kill Loot test (added to the test plan as a needed test). |
| 1 Dec ~23:30 | Prison wagon holding captives with name tags | Note 1 Dec ~23:30: a screenshot at the camp shows the prison wagon holding captives with name tags. |
| 1 Dec ~23:36 | Enemies never give up until shot; log check SUPPORTED (11/11 after hits, min 2 wounds) | Observation 1 Dec ~23:36 (not a bug, not counted). Mike: in grit grid tests enemies 'never give up' until shot; he suspects the threshold is only reachable in low-pressure moments. Reinforces the surrender-threshold / flee-rate family (cross-link, no duplicate). LOG CHECK per modder (TestBench-grit.log since the 23:11 relaunch): first surrender per enemy, 11 enemies, always AFTER being hit: wounds at surrender = 4, 5, 2, 3, 7, 3, 4, 5, 9, 11, 5 (min 2). No enemy surrendered with 0 wounds, so Mike's 'only after being shot' is SUPPORTED. They surrendered MID-FIGHT (t=8 to 48 s while other enemies were still in the scene), not after combat ended, and never fled (0 'fled' in all summaries). Pressure was 0/3 in 7 of the 11 surrenders (test riders excluded from pressure), so the grit bar (threshold 50) rather than pressure decided those. Caveat: 'surrendered' counts are the log's own; modder did not time how long each enemy fought before his first hit. Scene table is in the test-session notes. |
| 2 Dec | NpcWeaponDamageMult = 1.3 raises NPC-fired gun damage (not new in 0.9.9.48) | Observation, not a bug: live Wounds.ini [Player] NpcWeaponDamageMult = 1.3 raises damage from NPC-fired guns (not Mike's). Proven from ini plus source (SET_AI_WEAPON_DAMAGE_MODIFIER every 10 s); not new in 0.9.9.48 (ini written 30 Nov 14:26). No log line announces it, so 'is it active this session' is unproven from the log alone. Hard drops seen in the 2 Dec session were LimbHit leg shots by design, not a Winchester one-shot (no Winchester named in the log; see LIVE-BUGS). Mike's standing rule: no gun/ammo/price changes in builds. |
| 2 Dec ~02:38 | Invisible enemy Wade Belcher (BUG-60); also LimbHit hard drops are by design | OPEN, bugreporter BUG-60, area Other (cross-cutting Outfit / Hostage / Wounds). Cause UNPROVEN. Live 0.7.368 / 0.6.108 / 0.9.9.48. Mike's live call ~02:38 and screenshots t183u / t185u. Ped 9779971, O'Driscoll Stranger 'Wade Belcher' (not crew Wade, ped 588036), armed and alive at 02:37:06 (Ezra POSSE targeted him at 75 m), killed by Mike 02:37:42 (Cattleman head shot; Wounds 'died ped 9779971 brain destroyed'; 'corpse near you: carriable=0 ... mission=yes dead=yes'). Corpse not drawn but name label, read-only Wounds card 'WADE BELCHER - DEAD - cause: head, 2 m', loot prompts and blood pool present. Mike: 'that's an invisible enemy, if I get killed from one of those I'll be pissed.' Suspect (UNPROVEN): alpha/draw flag after the 02:34:21 'ragdoll, awake' state, or the mission flag. Context: 02:37:09 Wade and Ezra HEAL jobs to Stranger both ended 02:37:10 DOWNCHECK 'armed hostile came within range'; armed Strangers ped 9779971 and ped 376324 (PARLEY refused 02:37:13, 02:37:39); Wounds SHOT on ped 967940 at 02:37:10. Screenshots: c95f467706b68f8268f21ab5ad4307a9cd77d8dd410b94e89fd4a4d503a67ca5.png and a6033a529449ac9bf594fe1b6c02a4c7edc3db90169bf10e5831550fe06e034e.png in the bugreporter attachments dir. Nothing changed. |



### Live, staged and building by mod

| Mod | LIVE (installed, untested) | STAGED, not installed | BUILDING |
|---|---|---|---|
| Wounds | 0.9.9.52.0 [HostageKoClip] (SHA 799B798F...1717405B; INSTALLED 14:41 per modder via bugreporter, Mike unconfirmed; includes 0.9.9.47-0.9.9.51; does not include VisDiag 0.9.9.49) | [VisDiag] / Wounds 0.9.9.49 STAGED only, waiting on Mike's yes | Further cosmetic labels are BUILDING at modder (Outfit side). NpcWeaponDamageMult = 1.3 awaits Mike's decision |
| Hostage | 0.6.121.0 [UnarmedWeights] (SHA AD8B2284...DAF5EFC1; INSTALLED 14:41 per modder via bugreporter, Mike unconfirmed; cumulative 0.6.109-0.6.120 including EscortLetGo 0.6.116) | Hostage 0.6.122-0.6.124 STAGED only, not installed (0.6.124 contains 0.6.122/0.6.123; BUG-72 live ground check). Independent of the GangWar2 install set. | None |
| Outfit | 0.7.381.0 [SurrenderGuard] (SHA 9DFFA1C2...DD9DBDA9; INSTALLED 14:41 per modder via bugreporter, Mike unconfirmed; cumulative 0.7.363-0.7.380 including WitnessRescan 0.7.374 and WitnessReact 0.7.375 default OFF) | Outfit 0.7.382 [SubdueAttackers], 0.7.383 [GangWar2Hooks] and 0.7.384 [Chronicle] STAGED only, not installed. 0.7.384 is cumulative (includes 0.7.383/382). Mike has not said install. | Further cosmetic labels |
| TestBench | 0.1.64.0 [HostageRows] (SHA 2973AB39...B0BE01B5; INSTALLED 14:41 per modder via bugreporter, Mike unconfirmed; includes 0.1.35-0.1.63, including SquadCount 0.1.58) | TestBench 0.1.65-0.1.69 STAGED only, not installed (lim7/lim8, hostage30, subdue, GangWar2 hook rows, chronicle rows). 0.1.69 is cumulative (includes 0.1.68). Mike has not said install. | None |
| Chronicle | None (not installed) | Chronicle 0.1.0.0 STAGED only, not installed, not played (SHA 3686B80F...6EA90A6E, stage-chronicle-010). Awaiting Mike's install word. | None |
| Nemesis | 2.36 (DLL 0.9.8.7) | None | None |
| Honor | 0.1.0 | None | None |
| Favors / GiftCash | Favors 0.1.10 and GiftCash 1.0.1 test hooks (still live, to roll back) | None | None |
| Heat | 0.1.1 | None | None |
| LML | No Bullet Trails pack 2.0.0 | None | None |
| Diagnostic | None | Catalogue bisect step 0 | None |




## Favours that feel lived in (Mike 11 Dec 21:20) - BUILDING
Plan: FAVOURS-LIVED-IN-PLAN.md. Scenes built from game scenarios + props + wagons we already use. Order: 0.7.446 scene kit + Robbery in progress; .447 Hideout lived in; .448 Escort road; .449 Message target in his life; .450 Rat meet; later Stolen wagon, Debt collection. Kill switch [Favours] LivedIn=false. Cap 6 men + 12 props per scene, cleanup at 300 m.

## Installed 11 Dec 21:20 (INSTALLED-UNTESTED)
Hostage 0.6.141, Outfit 0.7.445, Wounds 0.9.9.85, Nemesis 2.68e, BugMark 0.1.1.

## Player downed / taken hostage (Mike 11 Dec 00:05) - ROADMAP-ONLY
Downed 0.1.29 staged (stage-Downed-ready), Mike: 'we will see'.

## STAGED 16 Dec 2026 ~01:11 Athens (Claude, on top of ChatGPT's 00:25 round; waiting on Mike's "install")
- STAGED Outfit 0.7.550 (`stage-outfit-07550-letterwriter-20261216-010801`): cash books + CashWatch (0.7.549), letter writer label (0.7.550).
- STAGED NemesisMod 1.0.4.14 (`stage-nemesis-10414-rumourcheck-20261216-010553`): captive questioned on his own record (1.0.4.13), Intel boss rumour check every session (1.0.4.14).
- STAGED Wounds 0.9.9.130 (`stage-wounds-099130-treathold-20261216-011032`): patient stands still while treated.
- Follow-up: why Nemesis minted a second roster man with the same name (Clifton Logan x2).

## STAGED 16 Dec 2026 ~01:37 Athens (Claude, on top of ChatGPT's 00:25 install) - waiting for Mike's "install"
- Outfit 0.7.557 (one install, includes 0.7.549-0.7.556): cash books, letter sender, raid real men only (Valentine store), fence 25% of gunsmith price,
  GangWar2 replies shown at once in plain words, plain rescue-raid odds (was "boiling"), empty camp odds, release no-snitch window, war-aware rescue raids.
  rdr2\stage-outfit-07557-warraids-20261216-013615  SHA256 3E3E1ED99E30965B2E2F81424CE267B3833C83F9B94D04F65EC36AC38C451508
- Nemesis 1.0.4.14 (captive questioned on his own record, Intel rumour check always on). rdr2\stage-nemesis-10414-rumourcheck-20261216-010553
- Wounds 0.9.9.130 (patient holds still while treated). rdr2\stage-wounds-099130-treathold-20261216-011032
- Already live from ChatGPT: vendetta names (Heat 0.1.5).
All unproven in game. Every fix has its own ini kill switch (see each stage's INI-SWITCHES.txt).
