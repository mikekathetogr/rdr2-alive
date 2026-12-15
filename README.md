# RDR2 Alive - review pack (15 Dec 2026)

A set of ScriptHookRDR2 .NET mods (C#, .NET Framework 4.8) for single-player Red Dead Redemption 2, made for one player.
The C# source was decompiled from the built DLLs and has been edited in place since, so it reads like decompiled code: long files, and every fix sits in its own dated file or block with a comment quoting the player's request.

## Start here
0. `docs/HANDOFF.md`: the current state, rules and next steps in one page.
1. `docs/ROADMAP-20261214.md`: what is installed, what is next.
2. `docs/OWNERSHIP.md`: the main architecture rule. Each job has one owner mod, and other mods call it through AppDomain "buses" (`AppDomain.CurrentDomain.SetData("Mod.v1.Name", Func<...>)`).
3. `docs/STABILITY-PLAN-20261214.md`: why bugs kept coming back, and the plan in progress.
4. `docs/PATCH-NOTES-20261214.md`, `docs/after-action-20261214.md`: the latest changes.
5. `docs/BUGS.md` (full bug log) and `docs/IDEAS.md`.

## The mods (src/)
| Folder | Job (owner of) |
|---|---|
| Nemesis-live | names and identity, grudges, enemy memory, encounters |
| Hostage-live | surrender, captives, solo grit and team grit, retreat |
| Wounds-live | body: wounds, bleeding, healing, alive or dead |
| Downed-live | the law, wanted level, bounty; the player going down |
| Outfit-live | the player's crew, camp, turf, menus, jobs, raids |
| Favors, Heat, Honor, StrictLaw | smaller systems |
| TestBench-live | an in-game test harness |
| BugMark-live | F12 in-game bug marker |
| Chronicle-live | world chronicle / history |
| DistrictLife-live | town district life |
| GangWar2-live | gang wars |
| WorldSim-live | background world simulation |
| Storyteller-live | storyteller events |

Still to add (installed, but only the DLL exists, so they will be decompiled): Caravans, Funerals, GiftCash, Intel, PerfLog.

The biggest files are `Outfit-live/OutfitMod/OutfitScript.cs` and `Nemesis-live/NemesisSystem/NemesisMod.cs`, about 100k lines each.

## Useful questions for a reviewer
- Where does state get duplicated across mods, against OWNERSHIP.md?
- Which per-tick world scans (`World.GetAllPeds`) could share one list?
- Is the team grit and retreat logic (`Hostage-live/HostageMod/TeamGrit0161.cs`, `Retreat0160.cs`) sound and balanced?
- What would you refactor first to stop regressions?

Not included: build outputs, the game's own files, logs, and saves.
