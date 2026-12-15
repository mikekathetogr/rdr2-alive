using System;
using System.Collections.Generic;
using System.Linq;

namespace Storyteller.Core;

internal sealed class Beat
{
    public string Kind, Gang, Cause;
    public int Tension;
}

internal static class Director
{
    public static uint Roll(string value)
    {
        uint hash = 2166136261;
        foreach (char c in value) hash = unchecked((hash ^ c) * 16777619);
        return hash;
    }

    public static Beat Decide(string seed, string town, int day, string control, string influence,
        string wars, string assault, bool camp, Func<string,bool> enabled)
    {
        if (string.IsNullOrWhiteSpace(seed) || day < 0 || string.IsNullOrEmpty(control) ||
            wars == null || assault != "off" || string.IsNullOrEmpty(influence)) return null;
        var row = new Dictionary<string,int>();
        foreach (var part in influence.Split(','))
        {
            var f = part.Trim().Split(':');
            if (f.Length != 2 || f[0].Length == 0 || !int.TryParse(f[1],out var n) || n < 0 || n > 100 || row.ContainsKey(f[0])) return null;
            row.Add(f[0],n);
        }
        if (!row.ContainsKey(control)) return null;
        var enemies = new HashSet<string>();
        foreach (var line in wars.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
        {
            var f = line.Split('|');
            if (f.Length != 4 || f[0] != "W" || !int.TryParse(f[2],out _) || !int.TryParse(f[3],out var end)) return null;
            if (end >= day) enemies.Add(f[1]);
        }
        var rival = row.Where(p=>p.Key!="vdl" && Models.ForGang(p.Key).Length>0 && p.Value>0)
            .OrderByDescending(p=>p.Value).ThenBy(p=>p.Key,StringComparer.Ordinal).FirstOrDefault();
        if (rival.Key == null) return null;
        row.TryGetValue("vdl",out var own);
        bool war = enemies.Contains(rival.Key);
        int tension = Math.Min(100, Math.Min(own,rival.Value) + rival.Value / 2 + (war ? 35 : 0));
        var choices = new List<Beat>();
        void Add(string kind, string cause) {
            if (enabled(kind)) choices.Add(new Beat {Kind=kind,Gang=rival.Key,Tension=tension,Cause=cause});
        }
        if (camp && war && tension >= 50) Add("Raid","A wartime rival found your nearby camp.");
        if (own > 0 && rival.Value >= 12 && control != rival.Key) Add("Scouts","Rival scouts are casing a district they do not hold.");
        if (war && own > rival.Value) Add("Deserters","An outmatched rival fighter is deserting the war.");
        if (control=="vdl" && own>=35) Add("Wagon","Your foothold has drawn a supply wagon onto the district road.");
        if (choices.Count==0) return null;
        var index = Roll(seed+"|"+town+"|"+day) % (uint)choices.Count;
        return choices[(int)index];
    }
}
