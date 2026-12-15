# After-action report: playtest of 14 Dec 2026, 01:44–02:58 (Athens)

Nothing is installed. Everything below is built and staged, waiting for you to say "install".
Staged: Wounds 0.9.9.125, Outfit 0.7.539, Hostage 0.6.160, Favors 0.1.18, Nemesis 1.0.4.5, Downed 0.1.36, BugMark 0.1.2. Ownership guard and post-build check passed, and every stage hash checks out.
Every finding comes from the game logs and your screenshots. Each fix has its own on/off switch in the ini. Fixes are built but not yet tested in the game.

## Your messages, each with its answer

**#2 01:48** "laramies attacked idk why but anyway we killed them and i got a wanted level... let the law stay well away from gang vs gang, EVEN IF I START IT."
- **Intended?** No.
- **Fix:** Gang against gang never gives you a bounty or a wanted level, even when you start it (Downed 0.1.36).

**#3 01:49** "EVERY TIME I CHECK A GUY WHO BLED OUT, SOMETIMES... HE WILL [SHOW] DEAD, BUT I SAW HIM BLEED OUT A MIN AGO AND THEN HE IS BACK AT NO PULSE."
- **Intended?** No. A dead man must stay dead.
- **Fix:** Death now sticks. A dead man shows "Dead." with no pulse rows and no revive countdown (Wounds 0.9.9.125).

**#4 01:55** "ALSO NONE OF THE LAST 30 CPRS WORKED I THINK"
- **Intended?** No. A corpse guard was cancelling every CPR step.
- **Fix:** CPR works on a man whose heart just stopped (Wounds 0.9.9.125).

**#6 02:01** "I SAID LETS KEEP THE NAMES OF THE BOSSES AND UNDERBOSSES UNDISCOVERED UNTIL WE DISCOVER THEM, REMEMBER?"
- **Intended?** No.
- **Fix:** Not in this build. Next build: boss and underboss names stay hidden until you earn them.

**#7 02:02** "THE F12 MENU SHOULD LOCK THE KEYBOARD UNTIL I FINISH THE REPORTS."
- **Intended?** No.
- **Fix:** While the note box is open, the other mods ignore your keys (BugMark 0.1.2).

**#9 02:03** "WHY IS OUR ARMORY STILL ALWAYS EMPTY? DO MY MEN TAKE GUNS WHEN I TELL THEM TO LOOT?..."
- **Intended?** No.
- **Fix:** Looting takes guns from bodies, and your men bring them to the camp stockpile (Outfit 0.7.539).

**#10 02:04** "F12 SHOULDNT HAVE A LIMITATION ON WORDS"
- **Intended?** No.
- **Fix:** Notes can now be up to 1000 characters (BugMark 0.1.2).

**02:08** Lorenzo Norwood's tag said "Isaiah Crabtree / Stranger - Witness".
- **Intended?** No.
- **Fix:** Tags use the same name as the menu, caged men get a "Your captive" tag, and captives are never witnesses (Nemesis 1.0.4.5, Outfit 0.7.539).

**02:13** "when my guys hold up someone they should take him back to base when out of combat, not leave them there."
- **Intended?** No.
- **Fix:** When the fight is over, your men take the men they held up back to camp (Outfit 0.7.539).

**02:21** "the kneel animation is not continuous, they dont stay kneeling, they get back up."
- **Intended?** No.
- **Fix:** A man you order to kneel stays down until you say Stand up (Hostage 0.6.160).

**02:22** "i think one of my guys is disappeared on the ground"
- **Intended?** No. It was the captive Jonah Mims, not one of your men. His body was let go and the game removed it.
- **Fix:** A live captive's body is never let go (Hostage 0.6.160).

**#11 02:23** "i tell them to take the hostages to camp and something weird happens they tie untie and idk what else"
- **Intended?** No. Tie-all was standing up the men who were already kneeling while the escort started.
- **Fix:** Tie-all skips men who are already held (Outfit 0.7.539).

**02:26** "i dont wanna make this game too easy. the enemies arent retarded. if they walk into us straight in the open they know what they are getting on. also if they are defending their camp they will fight with more grit."
- **Intended?** Design request.
- **Fix:** Plan only, for you to approve. See "Plans for you to approve" below.

**02:28** "this guy also has a different name on his head than the nemesis menu"
- **Intended?** No. The tag gave Herbert Linville a new name after he was caught.
- **Fix:** The tag reads the same name list as the menu (Nemesis 1.0.4.5).

**02:31** "take the execute away from the prisoner menu, not needed."
- **Intended?** Yes, you asked for it.
- **Fix:** Execute is gone from both prisoner menus (Hostage 0.6.160).

**02:36** "after clicking and reading a report or note, it moves me to the middle of the list, the new gets taken out but then after a while it pops back in"
- **Intended?** No. The list held 20 letters, and the same letters kept getting re-sent, so read ones came back as new. A letter even came from your captive Herbert Linville.
- **Fix:** A letter you already have is never added again, and captives can't send you informant letters (Outfit 0.7.539).

**02:37** "id like if i could see whos asking or looking out for me for favours on the map... i cant find them otherwise."
- **Intended?** No.
- **Fix:** A person offering a favour shows on the map while the offer is open (Favors 0.1.18).

**02:39** "wtf is going on with this guy" / **02:40** "this guy is bugged as fuck. marked hostage, then not hostage, then kneeling, then running to me and fighting. idk wtf going on. fix it"
- **Intended?** No. When your man picked Moses Hatch up to carry him to camp, the hostage mod let go of him. A second later it treated him as a new surrender, made him kneel, and he got up and fought. The pickup then failed with "state 0".
- **Fix:** A man being carried or walked to camp stays a captive. If he can't be picked up, your man ties him and walks him instead, and the raw "state 0" text is gone (Outfit 0.7.539).

**02:42** "do I get respect or something bro?"
- **Intended?** No. The favour paid out, but the message only told the story.
- **Fix:** A finished favour says what you earned, with town standing and reward (Favors 0.1.18). The empty F2 Leads page is for next build: questioning men on the spot doesn't feed Leads yet.

**02:44** "since im on sight with the laramies shouldnt they be shooting me right now?"
- **Intended?** No. They were guards at a tip site, frozen in place.
- **Fix:** Guards open fire when you come within 25 m (Outfit 0.7.539).

**02:45** "this must be part of a report. however i opened the chest without them shooting, they saw me and didnt give a fuck, the chest also was empty and all in all idk what even the purpose of this is."
- **Intended?** No.
- **Fix:** The letter now says what to do: "Ride there, kill the guards and their strongbox money is yours." The guards fight, and clearing the site pays $60 to $150 (Outfit 0.7.539).

**02:46** "also im suffering from withdrawals but idk WHAT withdrawals and the hp menu is still the same. i requested change 30 times."
- **Intended?** No. I'm sorry this took so long.
- **Fix:** The withdrawal message names the drug, its symptoms and the cure. Your health card shows a Withdrawal line first. The card is tidied: First aid is row 1 as one button, there are no duplicate blood lines, at most 4 status lines, and a dead man just says "Dead." (Wounds 0.9.9.125).

**02:47** "the kneeling animation on hostages is broken they keep standing and breaking it and also sometimes they trigger it at random."
- **Intended?** No. A man who dropped his gun was being made to kneel by himself.
- **Fix:** Kneeling only starts when you order it and holds until Stand up (Hostage 0.6.160).

**02:48** "so when i tell my men to take them to camp (take the hostages to camp) the hostages get untied and they follow my gang and my gang follows me instead of going to the camp wtf. they wont go away from me even if i say go home"
- **Intended?** No. The four escorts got stuck near you for up to 2 minutes. "Go home" was refused while "Red alert" was picked.
- **Fix:** After 20 seconds, an escort 20 m or more away finishes the trip to camp. Go home works during red alert (Outfit 0.7.539). A walking captive still has free hands. A tied-hands walk is for next build.

**02:49** "i should be able to upgrade the cellars to hold more people and also maybe the more they stay on the cellar the more broken they are over time and easier to interrogate"
- **Intended?** Design request.
- **Fix:** Plan only, for you to approve. See below.

**02:50** "look how many guns are down yet my guys say no guns around is this intended"
- **Intended?** No. Dropped guns are invisible to the loot scan, which found 0.
- **Fix:** Loot also takes the guns of every enemy who fell within 30 m (Outfit 0.7.539).

**02:51** "like the guys who protect camps should be fucking ruthless and same for the assassins and goon squads/ hit squads. also we gotta figure how we will approach the downed state enemies who give up and how they will be tied and taken care of to be hostaged. without breaking the game. reverse engineer it, maybe rewrite the code if we need so."
- **Intended?** Design request.
- **Fix:** Plan only, for you to approve. See below.

**02:53** "the cops fucking killed a hogtied laramie i hogtied"
- **Intended?** No. He gave up at 02:52:33, you hogtied him at 02:52:52, and lawmen shot him dead by 02:53:05.
- **Fix:** A tied man who gave up to you, or is your captive, can only be hurt by you. No lawman, gang member or stray bullet kills him (Hostage 0.6.160).

**02:54** Men who bled out kept their name tag, and checking them said "no pulse, 30 seconds to death". The H prompt named Moses Hatch while you looked at Martin Moffett. A message said "told them what you did to Stranger".
- **Intended?** No.
- **Fix:** Death sticks (see #3). The message now says "one of their men" instead of "Stranger". The wrong name on the H prompt is UNKNOWN: the health log had stopped writing at 02:29, so it has no record of it. The log limit is raised so next time we can see it. Next build: a name is never reused for a new man while the first one is still your captive.

**02:58** "this guy knocked back when shot in head, and ive seen some of them in general knock back. i wanna remove all knockback from the game."
- **Intended?** Your call.
- **Fix:** Bullets no longer throw men back. Damage, ammo and deaths are unchanged, and your own character is untouched. Switch: Wounds.ini [Reactions] NoKnockback (Wounds 0.9.9.125).

**03:01** "wtf is this" (the Laramies "sprung Philo Knowles" while you stood in camp)
- **Intended?** No. Philo really was your captive: he was walked to the pole at 02:47 and you set a $25 ransom at 02:55. At 03:01 the deal rolled a double-cross and he disappeared without a fight.
- **Fix:** If they double-cross while you're within 150 m of camp, they ride in and attack, and your men can fight them off. The captive stays unless they win (Outfit 0.7.539).

## Plans for you to approve (not built)

1. **Surrender grit.** Men who charged you in the open, or are defending their own camp, rarely give up. Camp guards, assassins and hit squads never surrender and fight to the end.
2. **One clean pipeline for men who give up while downed.** He goes down, gives up, gets tied, then is carried to camp. Only the hostage mod decides his state, and the other mods just read it. This stops the flipping you saw with Moses Hatch.
3. **Cellar upgrades and breaking.** Pay to hold more captives. Every day a man is held, he gets easier to interrogate.
4. **Next build fixes:** hidden boss names, Leads fed by your interrogations, tied-hands walking, and post names never reused while the first man is your captive.

## To install

Say "install". I'll make a full backup, run each stage's install script and check every file's hash. Nothing gets installed while the game is running.
