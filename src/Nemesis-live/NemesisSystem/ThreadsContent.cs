using System.Collections.Generic;

namespace NemesisSystem;

public class ThreadsContent
{
	public string About { get; set; } = "Threads: cause and effect in people's lives (Threads.cs). A thread is opened by an event (OpenedBy: lives.json / world_life.json row ids, or hooks like you:spared) and its steps come one after another; each step offers reactions and the man picks one by who he is. Reactions: the reaction types (Reactions) say who leans to each - lean words: a temper, trait or quirk (hothead:40, family_man:30), fear>=50:20, goal=Settle:40, chose=revenge:30, or a facet (anger*0.6 = (anger-50) x 0.6). Hooks: life:<world_life.json id> (an everyday event), past:<lives.json id> (or the bare id), you:<what you did> (robbed, talked, knockedout, hogtied, givenup, spared, killedkin, askedabout - word reached him you asked about him in town, or the grudge he swore: beaten, insulted...), nemesis:leftfordead / crippled / promoted / bossfell, wire:<his answer to your telegram> (peace_no, payoff_yes, threat_angry, distrust_yes...). Other: stranger / woman / you / kin / friend / boss / keep / none. Words for When: also man, woman, outfit, loner, kin, friend, officer, scarred, widower, you, huntedby, by=you, chose=<type>, won=1. Text tokens: {n} him, {o} the other man, {t} the place, {k} his kin, {f} his friend, {b} his boss, {g} his outfit, {h} the nemesis out for you. Texts: more ways to tell the same outcome (one is picked, one he hasn't had yet); Wires: more telegrams for Wire. What he's been through: again (he's had this kind of loose end before), before=<type> (and reacted that way then) - a reaction he chose the last time leans away by itself. Effects: rest:H fear:N hate:N scar:beat|blade|claw marry single widow child quirk:x unquirk:x wealth:up|down stress:N facet:Anger+10 remember:Anger:60 goal:Avenge|Settle|Rise|Prove|Rich jail:H quit die wire known newhabits (his habits in the thread's town go elsewhere) move (he moves to another town: this step and the rest of the thread happen there, his habits follow). Then: a step id, close, or open:<thread id>. Opens: <thread id> on him, or kin:/friend:/other:<thread id> - his life goes on. Chance: % an event or a deed opens it; LinkChance: % another thread's step that leads into it does (100 unless said).";


	public List<ReactionType> Reactions { get; set; } = new List<ReactionType>();


	public List<ThreadDef> Threads { get; set; } = new List<ThreadDef>();


	public List<string> Removed { get; set; } = new List<string>();

}
