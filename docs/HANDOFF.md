# RDR2 Alive: handoff (15 Dec 2026, 20:45 Athens)

**Repo (public):** https://github.com/mikekathetogr/rdr2-alive
**Owner/player:** Mike. Single-player RDR2, ScriptHookRDR2 .NET mods (C#, .NET Framework 4.8), Windows PC with 16 GB RAM.

## 1. What this is
Ten mods that make the RDR2 world feel alive: enemies with names and grudges, surrender and captives, a body and wound model, the law, your own crew and camp. The source in `src/` was decompiled from the built DLLs and has been edited in place since, so it reads like decompiled code. Every fix lives in its own dated file (for example `TeamGrit0161.cs` = Hostage 0.6.161).

| Mod | Owns | Live version |
|---|---|---|
| NemesisMod | names, identity, grudges, enemy memory, encounters | 1.0.4.6 |
| Hostage | surrender, captives, solo grit, team grit, enemy retreat | 0.6.161 |
| Wounds | body: wounds, bleeding, healing, alive or dead | 0.9.9.125 |
| Downed | the law, wanted, bounty; the player going down | 0.1.36 |
| Outfit | your crew, camp, turf, menus, jobs, raids | 0.7.540 |
| Favors | favour jobs | 0.1.18 |
| BugMark | F12 in-game bug marker | 0.1.2 |
| Heat, Honor, StrictLaw, TestBench | smaller systems / test harness | unchanged |

## 2. The one architecture rule (docs/OWNERSHIP.md)
Each job has ONE owner mod. Other mods ask the owner through AppDomain buses (`AppDomain.CurrentDomain.SetData("Mod.v1.Name", Func<...>)`), never keep their own copy. Bugs kept coming back because two mods each decided the same thing (for example who is a captive, or whether a man is dead). Main buses: `HostageMod.v1.IsCaptive`, `HostageMod.v1.TeamGrit`, `NemesisMod.v1.IsLeader`, `WoundsMod.v1.BodyState`, `WoundsMod.v1.ApplyTreatmentBy`. Rule checkers log `[INVARIANT]` when an owner rule is broken.

## 3. State right now
- **Installed 14 Dec:** stability step 1 (log caps, session report), rule checkers, owner rewrite (names, captives, alive/dead), enemy retreat v1, no-knockback.
- **Installed 15 Dec 20:17:** team grit. Each side (every gang and the player's crew) shares one nerve: 100 at start, a man down costs 55/men, a dead man 80/men, the boss down 20, outnumbered 2:1 costs 10 and 3:1 costs 20; it regains 1/s after 15 s with no loss. It breaks at 40 (hard men 15). On a break, a coward within 30 m gives up, the toughest 1 to 2 cover for 20 s, and the rest run; they regroup once if they recover. The crew uses the same numbers and falls back to the player. Mike's rule: "don't make everyone cowards, they are cowboys and killers."
- **Not yet tested in game:** all of the above.
- **Open problem:** the first session after the install ran at 9 to 23 fps (normally 41 to 71). Every mod's tick cost rose evenly, which suggests the PC rather than one feature, but the session lasted under 3 minutes. Mike restarted the PC. Next: compare the next session's PerfLog; team grit rollback backups are ready (`rdr2\backup-pre-stage-*-20261215-2017xx`).

## 4. Next on the roadmap (docs/ROADMAP-20261214.md)
1. Confirm the fps after the restart; roll back only if it is still slow.
2. Retreat part 2: enemies carry wounded or dead, revive, come back with reinforcements.
3. Many more contested points, timed or limited-time (section 3b).
4. A random events list for Mike to pick from.
5. Stability steps 4 to 6, then older wishes in docs/IDEAS.md.

## 5. Hard rules (Mike's, do not break)
- Check RDR2.exe is not running before any build (16 GB RAM).
- Stage only. Install only when Mike himself says "install": full backup, each stage's install.ps1, verify live hashes.
- Never edit live mod files or ini files directly.
- Never change vanilla gun damage, ammo or prices. Never bind K or F6.
- Every change has a kill switch in its ini.
- If Mike says STOP, stop instantly.
- Never invent hashes, versions or results; say UNKNOWN.
- Every fix goes through the owner mod; never take a feature away.
- Design rules: hidden boss names, no law in gang wars, the camp is safe, dead is final.
- Talk to Mike in short a/b/c options, not walls of text. Reports are files (.md + .pdf).

## 6. How to work (Mike's PC)
- Workspace `C:\Users\mikef\modder`. Source `src\decomp\<Mod>-live`, stages `rdr2\stage-*`, game scripts in `C:\Program Files\Rockstar Games\Red Dead Redemption 2\scripts`.
- Build: `tools\build-low.ps1 <csproj>` (runs the ownership guard). Stage: `tools\stage-one.ps1`. Check: `tools\ownership-postbuild.ps1`.
- After a play session: read `bugmarks\BUGMARKS.log`, then run `tools\session-report.ps1 -Since '<time>'` (did each feature fire, which logs went silent, PerfLog fps).
- After every build: `tools\sync-repo.ps1` pushes the code and docs to GitHub.

## 7. Where to look in the repo
README.md, then docs/OWNERSHIP.md, docs/ROADMAP-20261214.md, docs/STABILITY-PLAN-20261214.md, docs/BUGS.md (full log, newest at the bottom), docs/IDEAS.md. The biggest files are `src/Outfit-live/OutfitMod/OutfitScript.cs` and `src/Nemesis-live/NemesisSystem/NemesisMod.cs` (about 100k lines each).
