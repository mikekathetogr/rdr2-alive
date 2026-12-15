# Why the same bugs keep coming back, and how to stop it

14 Dec 2026. I only read and measured the code for this. Nothing was built or changed.

## What I found

The mods add up to about 520,000 lines of code. Two files alone are over 100,000 lines each (Outfit's main file and Nemesis' main file). There are 241 separate patch files, one added for each fix, and about 1,400 on/off switches. The mods talk to each other through 161 shared channels, and they scan every person in the world 152 times in different places.

None of that is broken on its own. Together, though, it produces the same five kinds of bug again and again.

1. **Several mods each keep their own idea of the same man.** Nemesis has his name, Outfit has its own name for guards, and Hostage has its own label. Hostage tracks his captive state, but so do Outfit, Wounds and the game itself. Each mod checks the others every few seconds, and they disagree. That is the root of:
   - two names on one man (Herbert Linville, Isaiah Crabtree on Norwood, Moses Hatch twice)
   - captives flipping between hostage, free and fighting (Moses Hatch: Outfit let go of him and Hostage took him as a new surrender a second later)
   - dead men showing "no pulse" again
2. **Fixes get stacked on top instead of changing the one place.** A fix adds a new override, and the old path keeps running underneath it. Automatic kneeling kept firing after the kneel fix. The law kept adding bounties after the pardon fix. A double-cross still removed a captive silently.
3. **Nothing checks that a feature actually works.** Gun looting never fired once (0 lines in the log) for days, and we only found out because you saw an empty armory. The health log quietly stopped writing at 02:29 tonight because it hit a line limit.
4. **The files are too big to see.** When several places in a 100,000-line file can change a captive's state, a fix in one place misses the others.
5. **There's a lot of repeated work.** All those separate scans of everyone in the world cost frame time and RAM on a 16 GB machine.

## The plan, best value and lowest risk first

1. **A rule checker that fixes problems itself** (low risk, big gain, about 1 build). Every second it checks the rules you've set:
   - a tied captive is never fighting
   - a dead man has no tag and no revive rows
   - a name tag matches the menu
   - a captive is never a witness
   - no bounty comes from a gang fight
   - your camp is safe

   When a rule breaks, it fixes it right away and logs who broke it. Bugs that used to slip by silently show up named in the log, and you see far fewer of them in game.
2. **A "did it fire?" report after each session** (low risk, about half a build). Every feature logs when it actually works. At the end of a session I list any feature that never fired, like gun loot did, before you have to notice it. No log can quietly stop writing either.
3. **One owner for each fact about a man** (medium risk, biggest gain, 3 builds, one fact at a time):
   - Nemesis owns who he is and his name.
   - Hostage owns whether he's free, given up, tied, carried or caged.
   - Wounds owns whether he's alive or dead.
   - Downed owns anything to do with the law.

   Every other mod asks the owner and never keeps its own copy. That ends name splits, captive flipping and dead men coming back, instead of patching each one again.
4. **Test scenes before each install** (low risk, ongoing). TestBench acts out the situations that broke before, then I read the logs before staging:
   - hogtie a man with lawmen nearby
   - carry a captive to camp
   - a man bleeds out
   - guns on the ground get looted
   - a ransom double-cross while you're in camp
5. **One shared list of nearby people** (low risk). The mods share a single list of nearby people, built once per frame, instead of scanning the world 152 separate times. That means smoother frames and less RAM.
6. **Clean-up** (medium risk, only after steps 1 to 4). Fold the 241 patch files back into their proper places, and delete dead switches and old code paths so nothing old keeps running underneath.

## What I need from you

1. **Tonight's build:** install it now, as tested, or hold it until step 1 is in? My suggestion is to install it now, since it fixes a lot of what bugged you tonight.
2. **New features:** can I pause new features for about 3 to 4 builds while I do steps 1, 2, 5 and then 3? You can keep reporting bugs as usual, and P1 bugs still get fixed straight away.
3. **Testing:** is a 10-minute test before each install OK? TestBench runs the scenes and I check the logs. You'd play only after it passes.

Nothing starts until you say go.
