# OWNERSHIP - one owner per job (Mike's rule, 13 Dec 2026)

Mike, 13 Dec 2026 00:56 Athens: "every time ask yourself what makes sense in a way in which the rest of the game wont be broken and serving the master per category framework".
Mike, 13 Dec 2026 03:47 Athens: "GO. WE KNEW IT A MONTH AGO."

Every job below has exactly ONE owner mod. Every other mod only CALLS the owner (AppDomain bus). No second copy of the logic anywhere.
`tools\ownership-guard.ps1` runs before every build and fails it if a non-owner does the owner's job. `tools\ownership-postbuild.ps1` checks the built DLLs after. In game, each owner logs `[OWNERCHECK]` lines when it sees a violation.

| Job | Owner | Bus other mods call | What nobody else may do |
|---|---|---|---|
| Names / identity (who a man is) | **Nemesis** | `NemesisMod.v1.NameOf(ped)`, `NemesisMod.v1.Register(ped, name, source)`, `NemesisMod.v1.NewName(faction)` | Pick a name from their own list. Rename a man who already has one. |
| Captive lifecycle | **Hostage** | `HostageMod.v1.CaptiveState(id, ped, name, state, where)` | Drop a captive without telling Hostage. |
| Law, wanted, bounty | **Downed** | `DownedMod.v1.ClearLaw(why)` | Call CLEAR_WANTED_SCORE, CLEAR_PLAYER_WANTED_LEVEL, SET_BOUNTY, CLEAR_BOUNTY, past crimes, or bounty-hunter clears. |
| Body: wounds, bleeding, healing, hunger, drugs | **Wounds** | Wounds treat / BodyState buses | Set health or bleeding as a "wound". |
| Crew, camp, turf, F2 menus | **Outfit** | `OutfitMod.v1.*` (TurfShareHere, IsMember, ...) | Spawn crew, own camp slots, draw F2. |
| Gang grudge squads | Heat (fed by `Heat.v1.RecordKill`) | | |
| Honor | Honor | | |

## Names (Nemesis)
- One registry keyed by ped handle. The FIRST name a man gets is his name for life; a later different name is logged `[NAMEMISMATCH]` and refused.
- Everyone asks `NameOf` first. A mod that spawns a man it must name (cage respawn, escort, recruit) asks `NewName` and then `Register`s it, so every tag, card, cage, escort and death header reads the same name.
- A local name list may exist only as a fallback inside a function marked `// OWNER-FALLBACK names` that already asked Nemesis; using it logs `[ONENAME] WARN`.
- Known drift this fixes: Lorenzo Norwood escorted as "Cy Coyle"; Hiram Brannan / Elijah Compton; Wounds `[DEADNAME]` making its own header names.

## Captives (Hostage)
- States: `captured` -> `bound` -> `escorted` -> `caged` | `released` | `escaped` | `dead`.
- A captive is never silently dropped. Every change is reported to Hostage. A captive that disappears without a state change is logged `[CAPTIVELOST]` and Mike is told.
- A failed escort retries and tells Mike ("<man> lost <captive> at <place> - going back for him").
- F2 lists every captive and where he is.

## Law (Downed)
- One routine: `ClearLawVerified(why)` clears wanted level, wanted score, bounty, bounty-hunter pursuit, then re-checks at +2 s and +10 s and clears again if anything came back. Log shows the real state.
- 60 s of safety after any wake (80% health, can't be downed, no wanted) - ends if Mike attacks.
- Give up with a crew man alive and no lawman on top of Mike = the crew pick him up and take him to camp, no cost.
- Released away from towns where a hostile gang has men posted.
- No law in towns where Mike holds more than 30%.
- Wanted ends when every responding lawman is dead or none has seen Mike for 20 s.
- Surrender to the law always means arrest (Hostage hands it to Downed).

## Hard rules (unchanged)
Game closed before any build (16 GB RAM). Stage only; install only on Mike's word "install" (full backup, install.ps1, verify hashes). Never edit live mod files or ini. Never change vanilla gun damage, ammo or prices. Never bind K or F6. A kill switch per change. If Mike says STOP, stop.
