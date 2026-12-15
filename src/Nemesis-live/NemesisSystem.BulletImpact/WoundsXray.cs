using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem.BulletImpact;

public static class WoundsXray
{
	public const string Version = "nemesis-xray 2.7 (2.6 + Stranger recruit API)";

	private static readonly object _lock = new object();

	private static readonly List<WoundsXrayEvent> _inbox = new List<WoundsXrayEvent>();

	private static readonly List<WoundsXrayEvent> _work = new List<WoundsXrayEvent>();

	private static readonly HashSet<object> _claimed = new HashSet<object>();

	private static readonly Dictionary<string, WoundsXrayRec> _parsed = new Dictionary<string, WoundsXrayRec>();

	private static readonly Dictionary<string, FieldInfo> _fi = new Dictionary<string, FieldInfo>();

	private static object _subscribedTo;

	private static int _nextSubTry;

	private static object _queryDelegate;

	private static FieldInfo _fInstance;

	private static FieldInfo _fPatients;

	private static string _logPath;

	private static int _logLines;

	private static int _errs;

	private static bool _announced;

	private static readonly Dictionary<int, int> _woundsDead = new Dictionary<int, int>();

	private static readonly HashSet<int> _koLogged = new HashSet<int>();

	private static int _itemsPed;

	private static bool _shapesLogged;

	private static int _robLogAt;

	private static int _robLogged;

	private static void OnBus(string kind, int ped, string detail)
	{
		try
		{
			int num;
			switch (kind)
			{
			default:
				return;
			case "wounded":
				num = 0;
				break;
			case "died":
				num = 1;
				break;
			case "revived":
				num = 2;
				break;
			}
			if (ped == 0)
			{
				return;
			}
			if (num == 2)
			{
				lock (_lock)
				{
					_woundsDead.Remove(ped);
					_koLogged.Remove(ped);
				}
			}
			if (num == 1 && !IsExternal(detail))
			{
				lock (_lock)
				{
					if (_woundsDead.Count > 256)
					{
						_woundsDead.Clear();
					}
					_woundsDead[ped] = Environment.TickCount;
				}
			}
			WoundsXrayEvent woundsXrayEvent = new WoundsXrayEvent();
			woundsXrayEvent.Kind = num;
			woundsXrayEvent.Ped = ped;
			woundsXrayEvent.Detail = detail ?? "";
			woundsXrayEvent.At = DateTime.Now;
			woundsXrayEvent.Tick = Environment.TickCount;
			lock (_lock)
			{
				if (_inbox.Count < 256)
				{
					_inbox.Add(woundsXrayEvent);
				}
			}
		}
		catch
		{
		}
	}

	public static bool WoundsKilled(int handle)
	{
		if (handle == 0)
		{
			return false;
		}
		lock (_lock)
		{
			if (!_woundsDead.TryGetValue(handle, out var value))
			{
				return false;
			}
			if (Environment.TickCount - value > 600000)
			{
				_woundsDead.Remove(handle);
				return false;
			}
			return true;
		}
	}

	public static bool OrWoundsKilled(int handle, bool finished)
	{
		if (finished)
		{
			return true;
		}
		try
		{
			if (WoundsKilled(handle))
			{
				if (_koLogged.Add(handle))
				{
					Log("ped " + handle + " is DEAD per Wounds (not a knockout, whatever the last blow was)");
				}
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string RowLabel(string s, XRayEntry e)
	{
		try
		{
			WoundsXrayRec woundsXrayRec = RecOf(e);
			if (woundsXrayRec == null)
			{
				return s;
			}
			string text = null;
			float num = -1f;
			for (int i = 0; i < woundsXrayRec.W.Count; i++)
			{
				WoundsXrayWound woundsXrayWound = woundsXrayRec.W[i];
				if (!woundsXrayWound.Held && woundsXrayWound.Track.Length != 0)
				{
					float num2 = BleedWeight(woundsXrayWound);
					if (num2 > num)
					{
						num = num2;
						text = woundsXrayWound.Track;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = woundsXrayRec.Track;
			}
			if (string.IsNullOrEmpty(text) || !text.StartsWith("Entered "))
			{
				return s;
			}
			string text2 = text.Substring(8);
			int num3 = text2.IndexOf(". ", StringComparison.Ordinal);
			if (num3 >= 0)
			{
				text2 = text2.Substring(0, num3);
			}
			text2 = text2.Trim().TrimEnd('.');
			if (text2.Length == 0)
			{
				return s;
			}
			return text2.Replace("the front of the ", "").Replace("the ", "");
		}
		catch (Exception ex)
		{
			Err("row", ex);
			return s;
		}
	}

	private static void EnsureSub(int now)
	{
		if (now - _nextSubTry >= 0)
		{
			_nextSubTry = now + 2000;
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.Subscribe") is Action<Action<string, int, string>> action))
			{
				_subscribedTo = null;
			}
			else if (action != _subscribedTo)
			{
				action(OnBus);
				_subscribedTo = action;
				_queryDelegate = null;
				Log("subscribed to Wounds bus (nemesis-xray 2.7 (2.6 + Stranger recruit API))");
			}
		}
	}

	private static object PatientOf(int ped)
	{
		object data = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query");
		if (!(data is Delegate @delegate))
		{
			return null;
		}
		if (data != _queryDelegate)
		{
			_queryDelegate = data;
			_fInstance = null;
			_fPatients = null;
			Assembly assembly = @delegate.Method.DeclaringType.Assembly;
			Type type = assembly.GetType("WoundsMod.Api.Runtime");
			if (type != null)
			{
				_fInstance = type.GetField("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
			Type type2 = assembly.GetType("WoundsMod.WoundsScript");
			if (type2 != null)
			{
				_fPatients = type2.GetField("Patients", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			Log("Wounds found: " + assembly.GetName().Name + " " + assembly.GetName().Version?.ToString() + ((_fInstance != null && _fPatients != null) ? "" : " (patients not readable - X-ray keeps its own trace)"));
		}
		if (_fInstance == null || _fPatients == null)
		{
			return null;
		}
		object value = _fInstance.GetValue(null);
		if (value == null)
		{
			return null;
		}
		if (!(_fPatients.GetValue(value) is IDictionary dictionary) || !dictionary.Contains(ped))
		{
			return null;
		}
		return dictionary[ped];
	}

	private static object Get(object o, string name)
	{
		if (o == null)
		{
			return null;
		}
		Type type = o.GetType();
		string key = type.FullName + "." + name;
		if (!_fi.TryGetValue(key, out var value))
		{
			value = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			_fi[key] = value;
		}
		if (!(value == null))
		{
			return value.GetValue(o);
		}
		return null;
	}

	private static string S(object o, string name)
	{
		object obj = Get(o, name);
		if (obj != null)
		{
			return obj.ToString();
		}
		return "";
	}

	private static bool B(object o, string name)
	{
		object obj = Get(o, name);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	private static float F(object o, string name)
	{
		object obj = Get(o, name);
		if (obj is float)
		{
			return (float)obj;
		}
		return 0f;
	}

	public static bool Tick(List<XRayEntry> entries)
	{
		try
		{
			return TickCore(entries);
		}
		catch (Exception ex)
		{
			Err("tick", ex);
			return false;
		}
	}

	private static bool TickCore(List<XRayEntry> entries)
	{
		int tickCount = Environment.TickCount;
		EnsureSub(tickCount);
		lock (_lock)
		{
			if (_inbox.Count > 0)
			{
				_work.AddRange(_inbox);
				_inbox.Clear();
			}
		}
		if (_work.Count == 0 || entries == null)
		{
			return false;
		}
		bool result = false;
		DateTime now = DateTime.Now;
		for (int i = 0; i < _work.Count; i++)
		{
			WoundsXrayEvent woundsXrayEvent = _work[i];
			if (woundsXrayEvent.Done || woundsXrayEvent.Kind != 0)
			{
				continue;
			}
			if (woundsXrayEvent.Rec == null)
			{
				woundsXrayEvent.Rec = Capture(woundsXrayEvent);
				if (woundsXrayEvent.Rec == null)
				{
					if (++woundsXrayEvent.Tries > 3)
					{
						woundsXrayEvent.Done = true;
					}
					continue;
				}
			}
			XRayEntry xRayEntry = null;
			double num = 1.6;
			bool flag = false;
			int num2 = 0;
			int num3 = entries.Count - 1;
			while (num3 >= 0 && num2 < 80)
			{
				XRayEntry xRayEntry2 = entries[num3];
				if (xRayEntry2 != null)
				{
					if ((now - xRayEntry2.Time).TotalSeconds > 60.0)
					{
						break;
					}
					if (xRayEntry2.PedHandle == woundsXrayEvent.Ped && !xRayEntry2.Animal && (xRayEntry2.WeaponClass != WeaponClass.Blunt || IsBluntOnly(woundsXrayEvent.Detail)))
					{
						double num4 = Math.Abs((xRayEntry2.Time - woundsXrayEvent.At).TotalSeconds);
						if (!(num4 > 1.6))
						{
							bool flag2 = xRayEntry2.Wounds == null;
							if (flag2 && !flag)
							{
								xRayEntry = xRayEntry2;
								num = num4;
								flag = true;
							}
							else if (flag2 == flag && num4 < num)
							{
								xRayEntry = xRayEntry2;
								num = num4;
							}
						}
					}
				}
				num3--;
				num2++;
			}
			if (xRayEntry != null && !flag && tickCount - woundsXrayEvent.Tick < 600)
			{
				continue;
			}
			if (xRayEntry != null && num <= 1.6)
			{
				if (xRayEntry.Wounds == null)
				{
					xRayEntry.Wounds = woundsXrayEvent.Rec;
					Log("matched ped " + woundsXrayEvent.Ped + " -> X-ray #" + xRayEntry.Id + " " + xRayEntry.Victim + " (" + Flat(woundsXrayEvent.Rec) + ")");
				}
				else
				{
					xRayEntry.Wounds = Merge(xRayEntry.Wounds, woundsXrayEvent.Rec);
					Log("merged ped " + woundsXrayEvent.Ped + " -> X-ray #" + xRayEntry.Id + " (" + Flat(woundsXrayEvent.Rec) + ")");
				}
				woundsXrayEvent.Done = true;
				result = true;
			}
			else
			{
				if (tickCount - woundsXrayEvent.Tick <= (IsBluntOnly(woundsXrayEvent.Detail) ? 400 : 4000))
				{
					continue;
				}
				bool flag3 = false;
				if (IsBluntOnly(woundsXrayEvent.Detail))
				{
					for (int num5 = entries.Count - 1; num5 >= 0; num5--)
					{
						XRayEntry xRayEntry3 = entries[num5];
						if (xRayEntry3 != null)
						{
							if ((now - xRayEntry3.Time).TotalMinutes > 10.0)
							{
								break;
							}
							if (xRayEntry3.PedHandle == woundsXrayEvent.Ped && !xRayEntry3.Animal)
							{
								xRayEntry3.Wounds = ((xRayEntry3.Wounds == null) ? woundsXrayEvent.Rec : Merge(xRayEntry3.Wounds, woundsXrayEvent.Rec));
								Log("blunt ped " + woundsXrayEvent.Ped + " -> X-ray #" + xRayEntry3.Id + " (" + Flat(woundsXrayEvent.Rec) + ")");
								result = true;
								flag3 = true;
								break;
							}
						}
					}
				}
				if (!flag3)
				{
					MakeWoundsEntry(entries, woundsXrayEvent, woundsXrayEvent.Rec, dead: false, woundsXrayEvent.Detail);
					result = true;
				}
				woundsXrayEvent.Done = true;
			}
		}
		for (int j = 0; j < _work.Count; j++)
		{
			WoundsXrayEvent woundsXrayEvent2 = _work[j];
			if (!woundsXrayEvent2.Done && woundsXrayEvent2.Kind == 1 && tickCount - woundsXrayEvent2.Tick >= 2500 && (!HasPendingWounded(woundsXrayEvent2.Ped) || tickCount - woundsXrayEvent2.Tick >= 6000))
			{
				if (ApplyDeath(entries, woundsXrayEvent2, now))
				{
					result = true;
				}
				woundsXrayEvent2.Done = true;
			}
		}
		for (int k = 0; k < _work.Count; k++)
		{
			WoundsXrayEvent woundsXrayEvent3 = _work[k];
			if (!woundsXrayEvent3.Done && woundsXrayEvent3.Kind == 2)
			{
				if (ApplyRevive(entries, woundsXrayEvent3, now))
				{
					result = true;
				}
				woundsXrayEvent3.Done = true;
			}
		}
		for (int num6 = _work.Count - 1; num6 >= 0; num6--)
		{
			if (_work[num6].Done)
			{
				_work.RemoveAt(num6);
			}
		}
		if (_work.Count > 400)
		{
			_work.RemoveRange(0, _work.Count - 400);
		}
		if (_claimed.Count > 4000)
		{
			_claimed.Clear();
		}
		return result;
	}

	private static bool HasPendingWounded(int ped)
	{
		for (int i = 0; i < _work.Count; i++)
		{
			WoundsXrayEvent woundsXrayEvent = _work[i];
			if (!woundsXrayEvent.Done && woundsXrayEvent.Kind == 0 && woundsXrayEvent.Ped == ped)
			{
				return true;
			}
		}
		return false;
	}

	private static string Clean(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		return s.Replace('\n', ' ').Replace('\r', ' ').Replace('|', '/');
	}

	private static string Flat(string rec)
	{
		return (rec ?? "").Replace("\n", "; ");
	}

	private static string PartFromText(string t)
	{
		t = (t ?? "").Trim().ToLowerInvariant();
		return t switch
		{
			"left upper arm" => "LUpperArm", 
			"right upper arm" => "RUpperArm", 
			"left forearm" => "LForearm", 
			"right forearm" => "RForearm", 
			"left hand" => "LHand", 
			"right hand" => "RHand", 
			"left thigh" => "LThigh", 
			"right thigh" => "RThigh", 
			"left calf" => "LCalf", 
			"right calf" => "RCalf", 
			"left foot" => "LFoot", 
			"right foot" => "RFoot", 
			"torso" => "Torso", 
			"neck" => "Neck", 
			"head" => "Head", 
			_ => null, 
		};
	}

	private static bool IsLimb(string part)
	{
		if (part.Length > 1 && (part[0] == 'L' || part[0] == 'R'))
		{
			return char.IsUpper(part[1]);
		}
		return false;
	}

	private static void Tokens(string detail, List<string> types, List<string> parts)
	{
		string[] array = (detail ?? "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = text.IndexOf(' ');
			if (text.IndexOf('@') > 0)
			{
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('@');
				types.Add(text.Substring(0, num2));
				string text2 = text.Substring(num2 + 1);
				parts.Add(IsLimb(text2) ? text2 : null);
				continue;
			}
			int num3 = text.IndexOf('(');
			if (num3 > 0 && text.EndsWith(")"))
			{
				types.Add(text.Substring(0, num3));
				parts.Add(PartFromText(text.Substring(num3 + 1, text.Length - num3 - 2)));
			}
			else if (text.Length > 0)
			{
				types.Add(text);
				parts.Add(null);
			}
		}
	}

	private static string Capture(WoundsXrayEvent ev)
	{
		object obj = PatientOf(ev.Ped);
		if (obj == null)
		{
			return null;
		}
		if (!(Get(obj, "Wounds") is IList list))
		{
			return null;
		}
		object[] array = new object[list.Count];
		list.CopyTo(array, 0);
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		Tokens(ev.Detail, list2, list3);
		bool flag = false;
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] != "Bruise" && list2[i] != "Concussion")
			{
				flag = true;
			}
		}
		StringBuilder stringBuilder = new StringBuilder("W1\n");
		int num = 0;
		bool[] array2 = new bool[list2.Count];
		foreach (object obj2 in array)
		{
			if (obj2 == null)
			{
				continue;
			}
			string text = S(obj2, "Type");
			string text2 = S(obj2, "Part");
			bool flag2 = false;
			for (int k = 0; k < list2.Count; k++)
			{
				if (!(list2[k] != text) && ((list3[k] == null) ? (!IsLimb(text2)) : (list3[k] == text2)))
				{
					flag2 = true;
					array2[k] = true;
				}
			}
			bool flag3 = (text == "Fracture" && (text2 == "Torso" || text2 == "Head")) || text == "Concussion" || (text == "Flesh" && text2 == "Head") || text == "Head" || (text == "Spine" && text2 == "Neck");
			bool flag4 = F(obj2, "AgeSec") <= 1f && flag3 && !_claimed.Contains(obj2);
			if (flag2 || flag4)
			{
				_claimed.Add(obj2);
				stringBuilder.Append("w=").Append(text).Append('|')
					.Append(text2)
					.Append('|')
					.Append(F(obj2, "Severity").ToString("0.00", CultureInfo.InvariantCulture))
					.Append('|')
					.Append(Clean(S(obj2, "Bone")))
					.Append('|')
					.Append(B(obj2, "Shattered") ? "1" : "0")
					.Append('|')
					.Append(B(obj2, "Lodged") ? "1" : "0")
					.Append("|0|")
					.Append(Clean(S(obj2, "TrackText")))
					.Append('\n');
				num++;
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			if (!array2[l] && !(list2[l] != "Fracture") && list3[l] != null)
			{
				stringBuilder.Append("w=Fracture|").Append(list3[l]).Append("|1.00||0|0|1|\n");
				num++;
			}
		}
		if (num == 0)
		{
			return null;
		}
		if (flag)
		{
			string text3 = ((AppDomain.CurrentDomain.GetData("WoundsMod.v1.Path") is Func<int, string> func) ? func(ev.Ped) : null);
			if (!string.IsNullOrEmpty(text3))
			{
				int num2 = text3.LastIndexOf('|');
				if (num2 > 0 && int.TryParse(text3.Substring(num2 + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 0 && result < 5000)
				{
					stringBuilder.Append("path=").Append(text3.Substring(0, num2)).Append('\n');
				}
			}
		}
		string text4 = S(obj, "LastTrack");
		if (text4.Length > 0)
		{
			stringBuilder.Append("track=").Append(Clean(text4)).Append('\n');
		}
		return stringBuilder.ToString();
	}

	private static string Merge(string a, string b)
	{
		StringBuilder stringBuilder = new StringBuilder(a);
		string[] array = b.Split('\n');
		foreach (string text in array)
		{
			if (text.StartsWith("w=") && a.IndexOf(text + "\n", StringComparison.Ordinal) < 0)
			{
				stringBuilder.Append(text).Append('\n');
			}
		}
		return stringBuilder.ToString();
	}

	private static int NextXrayId(List<XRayEntry> entries)
	{
		int num = 1;
		if (entries == null)
		{
			return num;
		}
		for (int i = 0; i < entries.Count; i++)
		{
			XRayEntry xRayEntry = entries[i];
			if (xRayEntry != null && xRayEntry.Id >= num)
			{
				num = xRayEntry.Id + 1;
			}
		}
		return num;
	}

	private static XRayEntry MakeWoundsEntry(List<XRayEntry> entries, WoundsXrayEvent ev, string rec, bool dead, string cause)
	{
		XRayEntry xRayEntry = new XRayEntry();
		xRayEntry.Id = NextXrayId(entries);
		xRayEntry.Time = ev.At;
		xRayEntry.PedHandle = ev.Ped;
		xRayEntry.Wounds = rec ?? "W1\n";
		xRayEntry.WeaponClass = WeaponClass.Blunt;
		xRayEntry.WeaponName = (IsBluntOnly(ev.Detail) ? "melee / pistol-whip" : "Wounds");
		xRayEntry.ImpactOnVictim = true;
		xRayEntry.Bones = new List<BonePoint>();
		for (int num = entries.Count - 1; num >= 0; num--)
		{
			XRayEntry xRayEntry2 = entries[num];
			if (xRayEntry2 != null && xRayEntry2.PedHandle == ev.Ped)
			{
				xRayEntry.Victim = xRayEntry2.Victim;
				xRayEntry.VictimModel = xRayEntry2.VictimModel;
				xRayEntry.VictimId = xRayEntry2.VictimId;
				xRayEntry.NemesisId = xRayEntry2.NemesisId;
				xRayEntry.NemesisName = xRayEntry2.NemesisName;
				xRayEntry.FollowerOf = xRayEntry2.FollowerOf;
				xRayEntry.Location = xRayEntry2.Location;
				xRayEntry.ShootoutId = xRayEntry2.ShootoutId;
				xRayEntry.Animal = xRayEntry2.Animal;
				CopyBones(xRayEntry2, xRayEntry);
				break;
			}
		}
		xRayEntry.Victim = NemesisHeld.RowName(ev.Ped, xRayEntry.Victim);
		if (xRayEntry.Bones.Count == 0)
		{
			CaptureBones(ev.Ped, xRayEntry);
		}
		if (xRayEntry.RecordedBoneId == 0)
		{
			xRayEntry.RecordedBoneId = BoneOfRec(xRayEntry.Wounds);
		}
		if (dead && xRayEntry.Wounds.IndexOf("\ndead=1", StringComparison.Ordinal) < 0)
		{
			xRayEntry.Wounds = xRayEntry.Wounds + "dead=1\ncause=" + Clean(cause) + "\nkill=1\n";
		}
		entries.Add(xRayEntry);
		Log("Wounds-only entry X-ray #" + xRayEntry.Id + " ped " + ev.Ped + " bones " + xRayEntry.Bones.Count + " (" + Flat(xRayEntry.Wounds) + ")");
		return xRayEntry;
	}

	private static bool ApplyDeath(List<XRayEntry> entries, WoundsXrayEvent ev, DateTime dnow)
	{
		string text = (ev.Detail ?? "").Trim();
		List<XRayEntry> list = new List<XRayEntry>();
		int num = entries.Count - 1;
		while (num >= 0 && list.Count < 40)
		{
			XRayEntry xRayEntry = entries[num];
			if (xRayEntry != null)
			{
				if ((dnow - xRayEntry.Time).TotalMinutes > 30.0)
				{
					break;
				}
				if (xRayEntry.PedHandle == ev.Ped && xRayEntry.Wounds != null && !xRayEntry.Animal)
				{
					list.Insert(0, xRayEntry);
				}
			}
			num--;
		}
		if (list.Count == 0)
		{
			if (ev.Rec == null)
			{
				ev.Rec = Capture(ev);
			}
			string text2 = ev.Rec;
			if (text2 == null)
			{
				text2 = "W1\n";
			}
			XRayEntry xRayEntry2 = MakeWoundsEntry(entries, ev, text2, dead: true, text);
			Log("death ped " + ev.Ped + " cause '" + text + "' -> new X-ray #" + xRayEntry2.Id + " (no prior shot row)");
			return true;
		}
		bool flag = IsExternal(text);
		XRayEntry xRayEntry3 = (flag ? null : PickKill(list, text));
		bool result = false;
		for (int i = 0; i < list.Count; i++)
		{
			XRayEntry xRayEntry4 = list[i];
			if (xRayEntry4.Wounds.IndexOf("\ndead=1", StringComparison.Ordinal) < 0)
			{
				xRayEntry4.Wounds = xRayEntry4.Wounds + "dead=1\ncause=" + Clean(text) + "\n" + ((xRayEntry4 == xRayEntry3) ? "kill=1\n" : "");
				result = true;
			}
		}
		Log("death ped " + ev.Ped + " cause '" + text + "'" + ((xRayEntry3 != null) ? (" -> killing shot X-ray #" + xRayEntry3.Id) : (flag ? " (game/external kill - Nemesis' own verdict stands)" : "")));
		return result;
	}

	private static bool IsExternal(string cause)
	{
		string text = (cause ?? "").ToLowerInvariant();
		if (text.Length != 0 && !(text == "external") && !(text == "unknown"))
		{
			return text.StartsWith("revive");
		}
		return true;
	}

	private static string CauseType(string cause)
	{
		string text = (cause ?? "").ToLowerInvariant();
		if (text.StartsWith("blood loss"))
		{
			int num = text.IndexOf(" - ", StringComparison.Ordinal);
			if (num < 0)
			{
				return null;
			}
			text = text.Substring(num + 3).Trim();
			if (text.StartsWith("gut"))
			{
				return "Gut";
			}
			if (text.StartsWith("vena cava"))
			{
				return "VenaCava";
			}
		}
		if (text.StartsWith("brain") || text == "head")
		{
			return "Head";
		}
		if (text.StartsWith("high spinal"))
		{
			return "Spine";
		}
		if (text.IndexOf("lung") >= 0)
		{
			return "Lung";
		}
		if (text.StartsWith("heart"))
		{
			return "Heart";
		}
		if (text.StartsWith("aorta"))
		{
			return "Aorta";
		}
		if (text.StartsWith("neck artery"))
		{
			return "NeckArtery";
		}
		if (text.StartsWith("femoral"))
		{
			return "FemoralArtery";
		}
		if (text.StartsWith("brachial"))
		{
			return "BrachialArtery";
		}
		if (text.StartsWith("liver"))
		{
			return "Liver";
		}
		if (text.StartsWith("spleen"))
		{
			return "Spleen";
		}
		if (text.StartsWith("vena cava"))
		{
			return "VenaCava";
		}
		if (text.StartsWith("kidney"))
		{
			return "Kidney";
		}
		if (text.StartsWith("stomach"))
		{
			return "Stomach";
		}
		if (text.StartsWith("bladder"))
		{
			return "Bladder";
		}
		if (text.StartsWith("intestines"))
		{
			return "Gut";
		}
		if (text.StartsWith("flesh"))
		{
			return "Flesh";
		}
		if (text.StartsWith("broken") || text.StartsWith("fracture"))
		{
			return "Fracture";
		}
		if (text.StartsWith("gut"))
		{
			return "Gut";
		}
		if (text.StartsWith("spine"))
		{
			return "Spine";
		}
		return null;
	}

	private static float BleedWeight(WoundsXrayWound w)
	{
		if (w.Held)
		{
			return 0.5f;
		}
		return w.Type switch
		{
			"Head" => 200f, 
			"Heart" => 100f, 
			"Aorta" => 90f, 
			"NeckArtery" => 80f, 
			"FemoralArtery" => 70f, 
			"Lung" => 60f, 
			"Liver" => 55f, 
			"VenaCava" => 55f, 
			"Spleen" => 50f, 
			"Bladder" => 20f, 
			"BrachialArtery" => 45f, 
			"Kidney" => 40f, 
			"Spine" => 30f, 
			"Stomach" => 30f, 
			"Gut" => 25f, 
			"Fracture" => w.Shattered ? 20f : 15f, 
			"Flesh" => 10f, 
			_ => 1f, 
		} * Math.Max(0.25f, w.Sev);
	}

	private static XRayEntry PickKill(List<XRayEntry> mine, string cause)
	{
		string text = CauseType(cause);
		XRayEntry xRayEntry = null;
		float num = -1f;
		for (int i = 0; i < mine.Count; i++)
		{
			WoundsXrayRec woundsXrayRec = Parse(mine[i].Wounds);
			if (woundsXrayRec == null)
			{
				continue;
			}
			for (int j = 0; j < woundsXrayRec.W.Count; j++)
			{
				WoundsXrayWound woundsXrayWound = woundsXrayRec.W[j];
				float num2 = ((text == null) ? BleedWeight(woundsXrayWound) : ((woundsXrayWound.Type == text && !woundsXrayWound.Held) ? ((text == "Spine" && woundsXrayWound.Part == "Neck") ? 2f : 1f) : (-1f)));
				if (num2 >= 0f && num2 >= num)
				{
					num = num2;
					xRayEntry = mine[i];
				}
			}
		}
		return xRayEntry ?? mine[mine.Count - 1];
	}

	public static WoundsXrayRec Parse(string s)
	{
		if (string.IsNullOrEmpty(s) || !s.StartsWith("W1"))
		{
			return null;
		}
		if (_parsed.TryGetValue(s, out var value))
		{
			return value;
		}
		value = new WoundsXrayRec();
		string[] array = s.Split('\n');
		for (int i = 1; i < array.Length; i++)
		{
			string text = array[i];
			if (text.StartsWith("w="))
			{
				string[] array2 = text.Substring(2).Split('|');
				if (array2.Length >= 2)
				{
					WoundsXrayWound woundsXrayWound = new WoundsXrayWound();
					woundsXrayWound.Type = array2[0];
					woundsXrayWound.Part = array2[1];
					if (array2.Length > 2 && float.TryParse(array2[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						woundsXrayWound.Sev = result;
					}
					if (array2.Length > 3)
					{
						woundsXrayWound.Bone = array2[3];
					}
					if (array2.Length > 4)
					{
						woundsXrayWound.Shattered = array2[4] == "1";
					}
					if (array2.Length > 5)
					{
						woundsXrayWound.Lodged = array2[5] == "1";
					}
					if (array2.Length > 6)
					{
						woundsXrayWound.Held = array2[6] == "1";
					}
					if (array2.Length > 7)
					{
						woundsXrayWound.Track = array2[7];
					}
					value.W.Add(woundsXrayWound);
				}
			}
			else if (text.StartsWith("track="))
			{
				value.Track = text.Substring(6);
			}
			else if (text == "dead=1")
			{
				value.Dead = true;
			}
			else if (text == "kill=1")
			{
				value.Kill = true;
			}
			else if (text.StartsWith("cause="))
			{
				value.Cause = text.Substring(6);
			}
			else if (text.StartsWith("path="))
			{
				value.Path = text.Substring(5);
			}
			else if (text == "revived=1")
			{
				value.Revived = true;
			}
		}
		value.External = IsExternal(value.Cause);
		if (_parsed.Count > 512)
		{
			_parsed.Clear();
		}
		_parsed[s] = value;
		return value;
	}

	private static WoundsXrayRec RecOf(XRayEntry e)
	{
		if (e == null || e.Wounds == null)
		{
			return null;
		}
		return Parse(e.Wounds);
	}

	private static string Side(string part, string track)
	{
		if (IsLimb(part))
		{
			if (part[0] != 'L')
			{
				return "r";
			}
			return "l";
		}
		string text = (track ?? "").ToLowerInvariant();
		bool flag = text.IndexOf("left") >= 0;
		bool flag2 = text.IndexOf("right") >= 0;
		if (flag && !flag2)
		{
			return "l";
		}
		if (flag2 && !flag)
		{
			return "r";
		}
		return null;
	}

	private static string SideWord(string side)
	{
		if (side == "l")
		{
			return Loc.T("xray.wounds.left", "LEFT") + " ";
		}
		if (side == "r")
		{
			return Loc.T("xray.wounds.right", "RIGHT") + " ";
		}
		return "";
	}

	private static string BoneKey(WoundsXrayWound w, out bool hip)
	{
		hip = false;
		string text = (w.Bone ?? "").ToLowerInvariant();
		string text2 = w.Part ?? "";
		if (text.IndexOf("hip") >= 0)
		{
			hip = true;
			return "pelvis";
		}
		if (text.IndexOf("pelvis") >= 0)
		{
			return "pelvis";
		}
		if (text.IndexOf("skull") >= 0)
		{
			return "skull";
		}
		if (text.IndexOf("jaw") >= 0)
		{
			return "jaw";
		}
		if (text.IndexOf("rib") >= 0)
		{
			return "ribs";
		}
		if (text.IndexOf("sternum") >= 0 || text.IndexOf("breast") >= 0)
		{
			return "sternum";
		}
		if (text.IndexOf("scapula") >= 0 || text.IndexOf("shoulder") >= 0)
		{
			return "scapula";
		}
		if (text.IndexOf("clavicle") >= 0 || text.IndexOf("collar") >= 0)
		{
			return "clavicle";
		}
		if (text.IndexOf("humerus") >= 0 || text.IndexOf("upper arm") >= 0)
		{
			return "humerus";
		}
		if (text.IndexOf("radius") >= 0 || text.IndexOf("ulna") >= 0 || text.IndexOf("forearm") >= 0)
		{
			return "forearm";
		}
		if (text.IndexOf("hand") >= 0 || text.IndexOf("finger") >= 0 || text.IndexOf("carpal") >= 0)
		{
			return "hand";
		}
		if (text.IndexOf("femur") >= 0 || text.IndexOf("thigh") >= 0)
		{
			return "femur";
		}
		if (text.IndexOf("knee") >= 0 || text.IndexOf("patella") >= 0)
		{
			return "knee";
		}
		if (text.IndexOf("tibia") >= 0 || text.IndexOf("fibula") >= 0 || text.IndexOf("shin") >= 0)
		{
			return "tibia";
		}
		if (text.IndexOf("foot") >= 0 || text.IndexOf("ankle") >= 0 || text.IndexOf("tarsal") >= 0)
		{
			return "foot";
		}
		if (text.IndexOf("spine") >= 0 || text.IndexOf("vertebra") >= 0)
		{
			if (!(text2 == "Neck"))
			{
				return "spine";
			}
			return "cervical";
		}
		switch (text2)
		{
		case "Head":
			return "skull";
		case "Neck":
			return "cervical";
		case "Torso":
			return "ribs";
		default:
			if (text2.EndsWith("UpperArm"))
			{
				return "humerus";
			}
			if (text2.EndsWith("Forearm"))
			{
				return "forearm";
			}
			if (text2.EndsWith("Hand"))
			{
				return "hand";
			}
			if (text2.EndsWith("Thigh"))
			{
				return "femur";
			}
			if (text2.EndsWith("Calf"))
			{
				return "tibia";
			}
			if (text2.EndsWith("Foot"))
			{
				return "foot";
			}
			return "ribs";
		}
	}

	private static string BoneWord(string key, bool hip)
	{
		if (hip)
		{
			return Loc.T("xray.wounds.bone.hip", "HIP SOCKET");
		}
		return key switch
		{
			"skull" => Loc.T("xray.wounds.bone.skull", "SKULL"), 
			"jaw" => Loc.T("xray.wounds.bone.jaw", "JAW"), 
			"cervical" => Loc.T("xray.wounds.bone.cervical", "NECK VERTEBRAE"), 
			"spine" => Loc.T("xray.wounds.bone.spine", "SPINE"), 
			"ribs" => Loc.T("xray.wounds.bone.ribs", "RIBS"), 
			"sternum" => Loc.T("xray.wounds.bone.sternum", "STERNUM"), 
			"scapula" => Loc.T("xray.wounds.bone.scapula", "SHOULDER BLADE"), 
			"clavicle" => Loc.T("xray.wounds.bone.clavicle", "COLLARBONE"), 
			"pelvis" => Loc.T("xray.wounds.bone.pelvis", "PELVIS"), 
			"humerus" => Loc.T("xray.wounds.bone.humerus", "HUMERUS"), 
			"forearm" => Loc.T("xray.wounds.bone.forearm", "FOREARM BONES"), 
			"hand" => Loc.T("xray.wounds.bone.hand", "HAND"), 
			"femur" => Loc.T("xray.wounds.bone.femur", "FEMUR"), 
			"knee" => Loc.T("xray.wounds.bone.knee", "KNEE"), 
			"tibia" => Loc.T("xray.wounds.bone.tibia", "SHIN BONE"), 
			"foot" => Loc.T("xray.wounds.bone.foot", "FOOT"), 
			_ => key.ToUpperInvariant(), 
		};
	}

	private static Severity BoneSev(string key)
	{
		switch (key)
		{
		case "cervical":
			return Severity.Critical;
		case "skull":
		case "pelvis":
		case "femur":
		case "knee":
		case "spine":
			return Severity.Severe;
		case "hand":
		case "foot":
			return Severity.Minor;
		default:
			return Severity.Moderate;
		}
	}

	private static Severity Up(Severity s)
	{
		if (s < Severity.Critical)
		{
			return s + 1;
		}
		return s;
	}

	private static DamageItem Item(string key, string name, Severity sev, bool bone)
	{
		return new DamageItem
		{
			Key = key,
			Name = name,
			Severity = sev,
			IsBone = bone
		};
	}

	private static string Sided(string baseKey, string side)
	{
		if (side != null)
		{
			return baseKey + "_" + side;
		}
		return baseKey;
	}

	private static DamageItem ItemFor(WoundsXrayWound w, string recTrack)
	{
		string text = ((w.Track.Length > 0) ? w.Track : recTrack);
		string type = w.Type;
		switch (type)
		{
		case "Head":
			return Item("brain", Loc.T("xray.part.brain", "BRAIN DESTROYED"), Severity.Fatal, bone: false);
		case "Heart":
			return Item("heart", Loc.T("xray.part.heart", "HEART PIERCED"), Severity.Fatal, bone: false);
		case "Aorta":
			return Item("aorta", Loc.T("xray.wounds.aorta", "AORTA TORN"), Severity.Fatal, bone: false);
		case "Lung":
		{
			string text3 = LungSide(text);
			if (text3 == "l")
			{
				return Item("lung_l", Loc.T("xray.part.lung_l", "LEFT LUNG PIERCED"), Severity.Critical, bone: false);
			}
			if (text3 == "r")
			{
				return Item("lung_r", Loc.T("xray.part.lung_r", "RIGHT LUNG PIERCED"), Severity.Critical, bone: false);
			}
			return Item("lung", Loc.T("xray.wounds.lung", "LUNG PIERCED"), Severity.Critical, bone: false);
		}
		case "Liver":
			return Item("liver", Loc.T("xray.part.liver", "LIVER RUPTURED"), Severity.Severe, bone: false);
		case "Spleen":
			return Item("spleen", Loc.T("xray.part.spleen", "SPLEEN RUPTURED"), Severity.Severe, bone: false);
		case "Bladder":
			return Item("bladder", Loc.T("xray.part.bladder", "BLADDER RUPTURED"), Severity.Moderate, bone: false);
		case "VenaCava":
			return Item("vena_cava", Loc.T("xray.wounds.vena_cava", "VENA CAVA TORN"), Severity.Critical, bone: false);
		case "Kidney":
		{
			string text3 = KidneySide(text);
			if (text3 == "l")
			{
				return Item("kidney_l", Loc.T("xray.part.kidney_l", "LEFT KIDNEY DESTROYED"), Severity.Severe, bone: false);
			}
			if (text3 == "r")
			{
				return Item("kidney_r", Loc.T("xray.part.kidney_r", "RIGHT KIDNEY DESTROYED"), Severity.Severe, bone: false);
			}
			return Item("kidney", Loc.T("xray.wounds.kidney", "KIDNEY DESTROYED"), Severity.Severe, bone: false);
		}
		case "Stomach":
			return Item("stomach", Loc.T("xray.part.stomach", "STOMACH PERFORATED"), Severity.Severe, bone: false);
		case "Gut":
			return Item("intestines", Loc.T("xray.part.intestines", "INTESTINES TORN"), Severity.Severe, bone: false);
		case "Spine":
			if (w.Part == "Neck")
			{
				return Item("cervical", Loc.T("xray.wounds.cord_neck", "SPINAL CORD CUT AT THE NECK"), Severity.Critical, bone: true);
			}
			if ((text ?? "").ToLowerInvariant().IndexOf("lower back") >= 0)
			{
				return Item("spine_l", Loc.T("xray.part.spine_l", "SPINE SEVERED (LOWER BACK)"), Severity.Critical, bone: true);
			}
			return Item("spine_t", Loc.T("xray.wounds.spine", "SPINE SEVERED"), Severity.Critical, bone: true);
		case "NeckArtery":
		{
			string text3 = Side(w.Part, text);
			if (text3 == "l")
			{
				return Item("carotid_l", Loc.T("xray.part.carotid_l", "LEFT CAROTID ARTERY SEVERED"), Severity.Critical, bone: false);
			}
			if (text3 == "r")
			{
				return Item("carotid_r", Loc.T("xray.part.carotid_r", "RIGHT CAROTID ARTERY SEVERED"), Severity.Critical, bone: false);
			}
			return Item("carotid", Loc.T("xray.wounds.carotid", "NECK ARTERY SEVERED"), Severity.Critical, bone: false);
		}
		case "FemoralArtery":
		{
			string text3 = Side(w.Part, text);
			if (text3 == "r")
			{
				return Item("femoral_r", Loc.T("xray.part.femoral_r", "RIGHT FEMORAL ARTERY SEVERED"), Severity.Critical, bone: false);
			}
			return Item(Sided("femoral", text3), (text3 == "l") ? Loc.T("xray.part.femoral_l", "LEFT FEMORAL ARTERY SEVERED") : Loc.T("xray.wounds.femoral", "FEMORAL ARTERY SEVERED"), Severity.Critical, bone: false);
		}
		case "BrachialArtery":
		{
			string text3 = Side(w.Part, text);
			return Item(Sided("brachial", text3), SideWord(text3) + Loc.T("xray.wounds.brachial", "ARM ARTERY CUT"), Severity.Severe, bone: false);
		}
		case "Fracture":
		{
			bool hip;
			string text4 = BoneKey(w, out hip);
			object obj;
			switch (text4)
			{
			default:
				obj = Side(w.Part, text);
				break;
			case "skull":
			case "jaw":
			case "cervical":
			case "spine":
			case "sternum":
			case "pelvis":
				obj = null;
				break;
			}
			string text3 = (string)obj;
			if (text4 == "spine")
			{
				text4 = "spine_t";
			}
			string key = Sided(text4, text3);
			string text5 = SideWord(text3) + BoneWord((text4 == "spine_t") ? "spine" : text4, hip);
			if (w.Held)
			{
				DamageItem damageItem = Item(key, text5 + " " + Loc.T("xray.wounds.held", "HIT - BONE HELD"), Severity.Minor, bone: true);
				damageItem.Chipped = true;
				return damageItem;
			}
			Severity severity = BoneSev(text4);
			string text6;
			if (w.Shattered)
			{
				text6 = Loc.T("xray.wounds.shattered", "SHATTERED");
				severity = Up(severity);
			}
			else
			{
				switch (text4)
				{
				case "skull":
				case "sternum":
				case "scapula":
					text6 = Loc.T("xray.wounds.cracked", "CRACKED");
					break;
				default:
					text6 = Loc.T("xray.wounds.broken", "BROKEN");
					break;
				}
			}
			return Item(key, text5 + " " + text6, severity, bone: true);
		}
		case "Concussion":
			return Item("concussion", Loc.T("xray.wounds.concussion", "CONCUSSION"), Severity.Moderate, bone: false);
		default:
		{
			string text2 = PartWord(w.Part);
			if (type == "Bruise")
			{
				return Item("flesh", Loc.T("xray.wounds.bruised", "BRUISED") + ((text2.Length > 0) ? (" - " + text2) : ""), Severity.Minor, bone: false);
			}
			return Item("flesh", Loc.T("xray.part.flesh", "FLESH WOUND") + ((text2.Length > 0) ? (" - " + text2) : ""), (w.Part == "Head" || w.Part == "Neck") ? Severity.Moderate : Severity.Minor, bone: false);
		}
		}
	}

	private static string LungSide(string track)
	{
		string text = (track ?? "").ToLowerInvariant();
		bool flag = text.IndexOf("left lung") >= 0;
		bool flag2 = text.IndexOf("right lung") >= 0;
		if (flag && !flag2)
		{
			return "l";
		}
		if (flag2 && !flag)
		{
			return "r";
		}
		return null;
	}

	private static string KidneySide(string track)
	{
		string text = (track ?? "").ToLowerInvariant();
		bool flag = text.IndexOf("left kidney") >= 0;
		bool flag2 = text.IndexOf("right kidney") >= 0;
		if (flag && !flag2)
		{
			return "l";
		}
		if (flag2 && !flag)
		{
			return "r";
		}
		return null;
	}

	private static string PartWord(string p)
	{
		return p switch
		{
			"Head" => "HEAD", 
			"Neck" => "NECK", 
			"Torso" => "TORSO", 
			"LUpperArm" => "LEFT UPPER ARM", 
			"RUpperArm" => "RIGHT UPPER ARM", 
			"LForearm" => "LEFT FOREARM", 
			"RForearm" => "RIGHT FOREARM", 
			"LHand" => "LEFT HAND", 
			"RHand" => "RIGHT HAND", 
			"LThigh" => "LEFT THIGH", 
			"RThigh" => "RIGHT THIGH", 
			"LCalf" => "LEFT CALF", 
			"RCalf" => "RIGHT CALF", 
			"LFoot" => "LEFT FOOT", 
			"RFoot" => "RIGHT FOOT", 
			_ => "", 
		};
	}

	private static int BySev(DamageItem a, DamageItem b)
	{
		int value = (int)(a.Chipped ? ((Severity)(-1)) : a.Severity);
		return ((int)(b.Chipped ? ((Severity)(-1)) : b.Severity)).CompareTo(value);
	}

	private static List<DamageItem> Items(WoundsXrayRec r, bool verdict)
	{
		List<DamageItem> list = new List<DamageItem>();
		string text = ((r.Kill && !r.External) ? CauseType(r.Cause) : null);
		WoundsXrayWound woundsXrayWound = null;
		if (r.Kill && !r.External && text == null)
		{
			float num = -1f;
			for (int i = 0; i < r.W.Count; i++)
			{
				float num2 = BleedWeight(r.W[i]);
				if (num2 > num)
				{
					num = num2;
					woundsXrayWound = r.W[i];
				}
			}
		}
		for (int j = 0; j < r.W.Count; j++)
		{
			WoundsXrayWound woundsXrayWound2 = r.W[j];
			DamageItem damageItem = ItemFor(woundsXrayWound2, r.Track);
			if (_itemsPed != 0)
			{
				string text2 = TreatTag(_itemsPed, woundsXrayWound2);
				if (text2.Length > 0)
				{
					damageItem.Name = damageItem.Name + " [" + text2 + "]";
				}
			}
			if (!woundsXrayWound2.Held && ((text != null && woundsXrayWound2.Type == text) || woundsXrayWound2 == woundsXrayWound))
			{
				damageItem.Severity = Severity.Fatal;
			}
			bool flag = false;
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].Key == damageItem.Key && list[k].Name == damageItem.Name)
				{
					flag = true;
					if (damageItem.Severity > list[k].Severity)
					{
						list[k].Severity = damageItem.Severity;
					}
				}
			}
			if (!flag)
			{
				list.Add(damageItem);
			}
		}
		list.Sort(BySev);
		if (verdict && r.Dead && !r.External && r.Kill)
		{
			list.Insert(0, Item("verdict", PrettyCause(r).ToUpperInvariant(), Severity.Fatal, bone: false));
		}
		return list;
	}

	private static string TopWoundName(WoundsXrayRec r)
	{
		WoundsXrayWound woundsXrayWound = null;
		float num = -1f;
		for (int i = 0; i < r.W.Count; i++)
		{
			float num2 = BleedWeight(r.W[i]);
			if (num2 > num)
			{
				num = num2;
				woundsXrayWound = r.W[i];
			}
		}
		if (woundsXrayWound == null)
		{
			return null;
		}
		return ItemFor(woundsXrayWound, r.Track).Name;
	}

	public static string PrettyCause(WoundsXrayRec r)
	{
		string text = (r.Cause ?? "").Trim();
		string text2 = text.ToLowerInvariant();
		if (text2.StartsWith("blood loss"))
		{
			string text3 = "";
			int num = text.IndexOf('(');
			int num2 = text.IndexOf('%');
			if (num >= 0 && num2 > num)
			{
				text3 = text.Substring(num + 1, num2 - num - 1).Trim();
			}
			string text4 = null;
			string text5 = CauseType(text);
			if (text5 != null)
			{
				for (int i = 0; i < r.W.Count; i++)
				{
					if (r.W[i].Type == text5 && !r.W[i].Held)
					{
						text4 = ItemFor(r.W[i], r.Track).Name;
						break;
					}
				}
			}
			if (text4 == null)
			{
				text4 = TopWoundName(r);
			}
			return Loc.T("xray.wounds.cause.bled_out", "Bled out") + ((text3.Length > 0) ? (" (" + text3 + "% " + Loc.T("xray.wounds.cause.blood_lost", "blood lost") + ")") : "") + ((text4 != null) ? (" - " + Cap(text4.ToLowerInvariant())) : "");
		}
		if (text2.StartsWith("brain") || text2 == "head")
		{
			return Loc.T("xray.wounds.cause.brain", "Brain destroyed - dead before he hit the ground");
		}
		if (text2.StartsWith("high spinal"))
		{
			return Loc.T("xray.wounds.cause.cervical", "Spinal cord cut at the neck - stopped breathing");
		}
		if (text2.StartsWith("drowned"))
		{
			return Loc.T("xray.wounds.cause.lung", "Drowned in his own blood (lung)");
		}
		switch (text2)
		{
		case "heart":
			return Loc.T("xray.wounds.cause.heart", "Heart pierced");
		case "aorta":
			return Loc.T("xray.wounds.cause.aorta", "Aorta torn - bled out inside");
		case "vena cava":
			return Loc.T("xray.wounds.cause.vena_cava", "Vena cava torn - bled out inside");
		case "neck artery":
			return Loc.T("xray.wounds.cause.carotid", "Neck artery severed - bled out");
		case "femoral artery":
			return Loc.T("xray.wounds.cause.femoral", "Femoral artery severed - bled out");
		case "brachial artery":
			return Loc.T("xray.wounds.cause.brachial", "Arm artery cut - bled out");
		default:
			if (text2.IndexOf("peritonitis") >= 0)
			{
				return Loc.T("xray.wounds.cause.peritonitis", "Gut wound - peritonitis");
			}
			if (text2 == "infection")
			{
				return Loc.T("xray.wounds.cause.infection", "Infected wounds");
			}
			return Cap(text);
		}
	}

	private static string Cap(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return s;
		}
		return char.ToUpperInvariant(s[0]) + s.Substring(1);
	}

	public static string Verdict(string v, XRayEntry e)
	{
		try
		{
			WoundsXrayRec woundsXrayRec = RecOf(e);
			if (woundsXrayRec != null && woundsXrayRec.Revived && !woundsXrayRec.Dead && v == "KILLING SHOT")
			{
				return "SURVIVED";
			}
			if (woundsXrayRec == null || !woundsXrayRec.Dead || woundsXrayRec.External)
			{
				return v;
			}
			if (v != "KILLING SHOT" && v != "DIED LATER" && v != "SURVIVED")
			{
				return v;
			}
			if (v == "SURVIVED" && e.NemesisId != null)
			{
				return v;
			}
			return woundsXrayRec.Kill ? "KILLING SHOT" : "DIED LATER";
		}
		catch (Exception ex)
		{
			Err("verdict", ex);
			return v;
		}
	}

	private static string PulseStatus(List<XRayEntry> shots)
	{
		int num = 0;
		int num2 = shots.Count - 1;
		while (num2 >= 0 && num == 0)
		{
			if (shots[num2] != null && !shots[num2].Animal)
			{
				num = shots[num2].PedHandle;
			}
			num2--;
		}
		if (num == 0)
		{
			return null;
		}
		if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") is Func<int, string> func))
		{
			return null;
		}
		string text = func(num);
		if (string.IsNullOrEmpty(text) || text.IndexOf(";nopulse=1", StringComparison.Ordinal) < 0)
		{
			return null;
		}
		if (text.IndexOf(";revivable=1", StringComparison.Ordinal) >= 0)
		{
			string text2 = "";
			int num3 = text.IndexOf(";cprleft=", StringComparison.Ordinal);
			if (num3 >= 0)
			{
				int num4 = text.IndexOf(';', num3 + 9);
				text2 = ((num4 > num3) ? text.Substring(num3 + 9, num4 - num3 - 9) : text.Substring(num3 + 9));
			}
			return "NO PULSE - CRITICAL" + ((text2.Length > 0) ? (" (" + text2 + "s)") : "");
		}
		int num5 = text.IndexOf(";status=", StringComparison.Ordinal);
		if (num5 >= 0)
		{
			int num6 = text.IndexOf(';', num5 + 8);
			string text3 = ((num6 > num5) ? text.Substring(num5 + 8, num6 - num5 - 8) : text.Substring(num5 + 8));
			if (text3.StartsWith("DEAD", StringComparison.Ordinal))
			{
				return text3;
			}
		}
		return "DEAD";
	}

	public static string ManStatus(string v, List<XRayEntry> shots)
	{
		try
		{
			if (shots == null)
			{
				return v;
			}
			string text = PulseStatus(shots);
			if (text != null)
			{
				return text;
			}
			switch (v)
			{
			case "KILLED":
			case "HUNTING YOU":
			case "SURVIVED":
			{
				bool flag = false;
				bool flag2 = false;
				for (int i = 0; i < shots.Count; i++)
				{
					WoundsXrayRec woundsXrayRec = RecOf(shots[i]);
					if (woundsXrayRec != null)
					{
						if (woundsXrayRec.Revived)
						{
							flag = true;
						}
						if (woundsXrayRec.Dead)
						{
							flag2 = true;
						}
					}
				}
				if (flag && !flag2)
				{
					return (v == "KILLED") ? "REVIVED" : v;
				}
				break;
			}
			}
			if (v == "HUNTING YOU")
			{
				for (int num = shots.Count - 1; num >= 0; num--)
				{
					WoundsXrayRec woundsXrayRec2 = RecOf(shots[num]);
					if (woundsXrayRec2 != null && woundsXrayRec2.Dead && !woundsXrayRec2.External)
					{
						return "KILLED";
					}
				}
				return v;
			}
			if (v != "SURVIVED")
			{
				return v;
			}
			for (int j = 0; j < shots.Count; j++)
			{
				WoundsXrayRec woundsXrayRec3 = RecOf(shots[j]);
				if (woundsXrayRec3 != null && woundsXrayRec3.Dead)
				{
					return "KILLED";
				}
			}
			return v;
		}
		catch (Exception ex)
		{
			Err("status", ex);
			return v;
		}
	}

	public static XRayEntry FatalOf(List<XRayEntry> shots, XRayEntry e3)
	{
		try
		{
			if (shots == null)
			{
				return e3;
			}
			for (int num = shots.Count - 1; num >= 0; num--)
			{
				WoundsXrayRec woundsXrayRec = RecOf(shots[num]);
				if (woundsXrayRec != null && woundsXrayRec.Kill && woundsXrayRec.Dead && !woundsXrayRec.External)
				{
					return shots[num];
				}
			}
			return e3;
		}
		catch (Exception ex)
		{
			Err("fatal", ex);
			return e3;
		}
	}

	public static string Cause(string text, XRayEntry e3)
	{
		try
		{
			WoundsXrayRec woundsXrayRec = RecOf(e3);
			if (woundsXrayRec == null || !woundsXrayRec.Kill || !woundsXrayRec.Dead || woundsXrayRec.External)
			{
				return text;
			}
			return PrettyCause(woundsXrayRec);
		}
		catch (Exception ex)
		{
			Err("cause", ex);
			return text;
		}
	}

	public static List<DamageItem> ShotDamage(List<DamageItem> list, XRayEntry e)
	{
		try
		{
			WoundsXrayRec woundsXrayRec = RecOf(e);
			if (woundsXrayRec == null || woundsXrayRec.W.Count == 0)
			{
				return list;
			}
			_itemsPed = e.PedHandle;
			try
			{
				return Items(woundsXrayRec, verdict: true);
			}
			finally
			{
				_itemsPed = 0;
			}
		}
		catch (Exception ex)
		{
			Err("damage", ex);
			return list;
		}
	}

	public static string DamageTitle(string t, XRayEntry e)
	{
		try
		{
			WoundsXrayRec woundsXrayRec = RecOf(e);
			if (woundsXrayRec == null || woundsXrayRec.W.Count == 0)
			{
				return t;
			}
			return t + " - " + Loc.T("xray.wounds.tag", "WOUNDS");
		}
		catch
		{
			return t;
		}
	}

	public static string ManTitle(string t, List<XRayEntry> shots)
	{
		try
		{
			if (shots == null)
			{
				return t;
			}
			for (int i = 0; i < shots.Count; i++)
			{
				WoundsXrayRec woundsXrayRec = RecOf(shots[i]);
				if (woundsXrayRec != null && woundsXrayRec.W.Count > 0)
				{
					return t + " - " + Loc.T("xray.wounds.tag", "WOUNDS");
				}
			}
			return t;
		}
		catch
		{
			return t;
		}
	}

	public static bool Vessel(bool r, string key)
	{
		if (r || key == null)
		{
			return r;
		}
		if (!key.StartsWith("brachial") && !(key == "aorta"))
		{
			return key == "vena_cava";
		}
		return true;
	}

	public static PathResult ShotPath(PathResult p, XRayEntry e)
	{
		try
		{
			if (p == null)
			{
				return p;
			}
			WoundsXrayRec woundsXrayRec = RecOf(e);
			if (woundsXrayRec == null)
			{
				return p;
			}
			string text = null;
			float num = -1f;
			for (int i = 0; i < woundsXrayRec.W.Count; i++)
			{
				WoundsXrayWound woundsXrayWound = woundsXrayRec.W[i];
				if (!woundsXrayWound.Held && woundsXrayWound.Track.Length != 0)
				{
					float num2 = BleedWeight(woundsXrayWound);
					if (num2 > num)
					{
						num = num2;
						text = woundsXrayWound.Track;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = woundsXrayRec.Track;
			}
			if (string.IsNullOrEmpty(text) || !text.StartsWith("Entered "))
			{
				return p;
			}
			string text2 = null;
			string text3 = null;
			string text4 = null;
			bool flag = false;
			string[] array = text.Split(new string[1] { ". " }, StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				string text5 = array[j].Trim().TrimEnd('.');
				if (text5.StartsWith("Entered "))
				{
					text2 = text5.Substring(8).Trim();
				}
				else if (text5.StartsWith("track: "))
				{
					string[] array2 = text5.Substring(7).Split(',');
					if (array2.Length != 0)
					{
						text4 = array2[array2.Length - 1].Trim();
					}
				}
				else if (text5.StartsWith("lodged"))
				{
					flag = true;
				}
				else if (text5.StartsWith("exit: "))
				{
					text3 = text5.Substring(6).Trim();
				}
			}
			PathResult pathResult = new PathResult();
			pathResult.Start = p.Start;
			pathResult.HasEntry = p.HasEntry;
			pathResult.Entry = p.Entry;
			pathResult.End = p.End;
			pathResult.Exited = p.Exited;
			pathResult.Estimated = p.Estimated;
			pathResult.Guessed = p.Guessed;
			pathResult.Blunt = p.Blunt;
			pathResult.Blow = p.Blow;
			pathResult.EntryText = (string.IsNullOrEmpty(text2) ? p.EntryText : text2);
			pathResult.EndText = p.EndText;
			pathResult.EndWhere = p.EndWhere;
			if (text3 != null)
			{
				pathResult.Exited = true;
				pathResult.EndText = text3;
				pathResult.EndWhere = text3;
			}
			else if (flag)
			{
				pathResult.Exited = false;
				pathResult.EndWhere = (pathResult.EndText = ((text4 != null) ? Loc.T("xray.wounds.lodged_in", "in the {organ}", ("organ", text4)) : (p.EndWhere ?? p.EndText)));
			}
			pathResult.Damage.AddRange(p.Damage);
			foreach (string hitKey in p.HitKeys)
			{
				pathResult.HitKeys.Add(hitKey);
			}
			return pathResult;
		}
		catch (Exception ex)
		{
			Err("path", ex);
			return p;
		}
	}

	public static XRayComposite Composite(XRayComposite c, XRayEntry e)
	{
		try
		{
			if (c == null)
			{
				return c;
			}
			SeedBody(c.Body);
			if (RecOf(e) == null)
			{
				return c;
			}
			List<XRayEntry> list = new List<XRayEntry>();
			list.Add(e);
			Rebuild(c, list);
			return c;
		}
		catch (Exception ex)
		{
			Err("composite", ex);
			return c;
		}
	}

	public static XRayComposite CompositeShots(XRayComposite c, IList<XRayEntry> shots)
	{
		try
		{
			if (c == null || shots == null)
			{
				return c;
			}
			SeedBody(c.Body);
			bool flag = false;
			for (int i = 0; i < shots.Count; i++)
			{
				if (RecOf(shots[i]) != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return c;
			}
			Rebuild(c, shots);
			return c;
		}
		catch (Exception ex)
		{
			Err("composite", ex);
			return c;
		}
	}

	private static void Rebuild(XRayComposite c, IList<XRayEntry> shots)
	{
		try
		{
			WoundsPaths(c, shots);
		}
		catch (Exception ex)
		{
			Err("paths", ex);
		}
		List<DamageItem> list = new List<DamageItem>();
		for (int i = 0; i < shots.Count; i++)
		{
			XRayEntry xRayEntry = shots[i];
			WoundsXrayRec woundsXrayRec = RecOf(xRayEntry);
			if (woundsXrayRec != null && woundsXrayRec.W.Count > 0)
			{
				_itemsPed = xRayEntry.PedHandle;
				try
				{
					list.AddRange(Items(woundsXrayRec, verdict: true));
				}
				finally
				{
					_itemsPed = 0;
				}
			}
			else
			{
				if (xRayEntry.Analysis == null)
				{
					continue;
				}
				foreach (DamageItem item2 in xRayEntry.Analysis.AllDamage)
				{
					list.Add(item2);
				}
			}
		}
		Dictionary<string, DamageItem> dictionary = new Dictionary<string, DamageItem>();
		List<string> list2 = new List<string>();
		for (int j = 0; j < list.Count; j++)
		{
			DamageItem damageItem = list[j];
			if (damageItem == null || damageItem.Key == null)
			{
				continue;
			}
			if (!dictionary.TryGetValue(damageItem.Key, out var value))
			{
				dictionary[damageItem.Key] = damageItem;
				list2.Add(damageItem.Key);
				continue;
			}
			int num = (int)(value.Chipped ? ((Severity)(-1)) : value.Severity);
			if ((int)(damageItem.Chipped ? ((Severity)(-1)) : damageItem.Severity) > num)
			{
				dictionary[damageItem.Key] = damageItem;
			}
		}
		c.Keys.Clear();
		c.Damage.Clear();
		for (int k = 0; k < list2.Count; k++)
		{
			DamageItem damageItem2 = dictionary[list2[k]];
			c.Damage.Add(damageItem2);
			if (damageItem2.Key != "verdict" && !damageItem2.Chipped)
			{
				c.Keys.Add(damageItem2.Key);
			}
		}
		c.Damage.Sort(BySev);
		for (int l = 0; l < c.Damage.Count; l++)
		{
			if (c.Damage[l].Key == "verdict" && l > 0)
			{
				DamageItem item = c.Damage[l];
				c.Damage.RemoveAt(l);
				c.Damage.Insert(0, item);
				break;
			}
		}
	}

	private static string TreatTag(int ped, WoundsXrayWound w)
	{
		try
		{
			object obj = PatientOf(ped);
			IList list = ((obj == null) ? null : (Get(obj, "Wounds") as IList));
			if (list == null)
			{
				return "";
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj2 = list[i];
				if (obj2 != null && !(S(obj2, "Type") != w.Type) && !(S(obj2, "Part") != w.Part))
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (B(obj2, "Tourniquet"))
					{
						stringBuilder.Append("tourniquet, ");
					}
					if (B(obj2, "Bandaged"))
					{
						stringBuilder.Append("bandaged, ");
					}
					if (B(obj2, "Sealed"))
					{
						stringBuilder.Append("chest seal, ");
					}
					if (B(obj2, "Splinted"))
					{
						stringBuilder.Append("splinted, ");
					}
					if (B(obj2, "Stabilized"))
					{
						stringBuilder.Append("stabilized, ");
					}
					if (B(obj2, "Disinfected"))
					{
						stringBuilder.Append("disinfected, ");
					}
					string text = stringBuilder.ToString();
					return (text.Length > 2) ? text.Substring(0, text.Length - 2) : "";
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static bool IsBluntOnly(string detail)
	{
		List<string> list = new List<string>();
		List<string> parts = new List<string>();
		Tokens(detail, list, parts);
		if (list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != "Bruise" && list[i] != "Concussion")
			{
				return false;
			}
		}
		return true;
	}

	private static bool ApplyRevive(List<XRayEntry> entries, WoundsXrayEvent ev, DateTime dnow)
	{
		bool result = false;
		for (int num = entries.Count - 1; num >= 0; num--)
		{
			XRayEntry xRayEntry = entries[num];
			if (xRayEntry != null)
			{
				if ((dnow - xRayEntry.Time).TotalMinutes > 30.0)
				{
					break;
				}
				if (xRayEntry.PedHandle == ev.Ped && xRayEntry.Wounds != null)
				{
					string[] array = xRayEntry.Wounds.Split('\n');
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = false;
					foreach (string text in array)
					{
						if (text.Length != 0)
						{
							if (text == "dead=1" || text == "kill=1" || text.StartsWith("cause=") || text == "revived=1")
							{
								flag = true;
							}
							else
							{
								stringBuilder.Append(text).Append('\n');
							}
						}
					}
					stringBuilder.Append("revived=1\n");
					xRayEntry.Wounds = stringBuilder.ToString();
					result = true;
					if (flag)
					{
						Log("revived ped " + ev.Ped + " (" + ev.Detail + ") -> X-ray #" + xRayEntry.Id + " no longer KILLED");
					}
				}
			}
		}
		return result;
	}

	private static bool AnchorPoint(Dictionary<int, V3> bones, string a, out V3 p)
	{
		p = new V3(0f, 0f, 0f);
		int num = a.IndexOf(':');
		if (num <= 0)
		{
			return false;
		}
		if (!int.TryParse(a.Substring(0, num), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (!bones.TryGetValue(result, out var value))
		{
			return false;
		}
		string[] array = a.Substring(num + 1).Split(',');
		if (array.Length != 3)
		{
			return false;
		}
		if (!float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			return false;
		}
		if (!float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			return false;
		}
		if (!float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
		{
			return false;
		}
		p = new V3(value.X + result2, value.Y + result3, value.Z + result4);
		return true;
	}

	private static PathResult Leg(PathResult from, V3 start, V3 entry, V3 end, bool exited)
	{
		PathResult pathResult = new PathResult();
		pathResult.Start = start;
		pathResult.HasEntry = true;
		pathResult.Entry = entry;
		pathResult.End = end;
		pathResult.Exited = exited;
		if (from != null)
		{
			pathResult.Estimated = from.Estimated;
			pathResult.Guessed = from.Guessed;
			pathResult.Blunt = from.Blunt;
			pathResult.Blow = from.Blow;
			pathResult.EntryText = from.EntryText;
			pathResult.EndText = from.EndText;
			pathResult.EndWhere = from.EndWhere;
		}
		return pathResult;
	}

	private static void WoundsPaths(XRayComposite c, IList<XRayEntry> shots)
	{
		if (c == null || c.Body == null || c.Body.Animal || shots == null || shots.Count == 0)
		{
			return;
		}
		Dictionary<int, V3> bones = c.Body.Bones;
		List<(PathResult, bool)> list = new List<(PathResult, bool)>();
		for (int i = 0; i < shots.Count; i++)
		{
			WoundsXrayRec woundsXrayRec = RecOf(shots[i]);
			if (woundsXrayRec == null || woundsXrayRec.Path.Length == 0)
			{
				return;
			}
			string[] array = woundsXrayRec.Path.Split(';');
			V3 v = new V3(0f, 0f, 0f);
			V3 v2 = new V3(0f, 0f, 0f);
			V3 v3 = new V3(0f, 0f, 0f);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			foreach (string text in array)
			{
				if (text.Length >= 3 && text[1] == '@' && AnchorPoint(bones, text.Substring(2), out var p))
				{
					if (text[0] == 'E')
					{
						v = p;
						flag = true;
					}
					else if (text[0] == 'B')
					{
						v2 = p;
						flag2 = true;
					}
					else if (text[0] == 'X' || text[0] == 'S')
					{
						v3 = p;
						flag3 = true;
						flag4 = text[0] == 'X';
					}
				}
			}
			if (!flag || !flag3)
			{
				return;
			}
			PathResult from = ((i < c.Paths.Count) ? c.Paths[i].path : ((c.Paths.Count > 0) ? c.Paths[0].path : null));
			V3 v4 = (flag2 ? v2 : v3);
			V3 v5 = v4 - v;
			float num = v5.Length();
			if (num < 0.001f)
			{
				return;
			}
			V3 v6 = v5 * (1f / num);
			list.Add((Leg(from, v - v6 * 1f, v, v4, !flag2 && flag4), false));
			if (flag2)
			{
				V3 v7 = v3 - v2;
				float num2 = v7.Length();
				if (num2 > 0.005f)
				{
					list.Add((Leg(from, v2 - v7 * (1f / num2) * 0.05f, v2, v3, flag4), true));
				}
			}
		}
		if (list.Count != 0)
		{
			c.Paths.Clear();
			for (int k = 0; k < list.Count; k++)
			{
				c.Paths.Add(list[k]);
			}
		}
	}

	private static string OrganName(string key, out Severity sev)
	{
		sev = Severity.Severe;
		switch (key)
		{
		case "heart":
			sev = Severity.Fatal;
			return Loc.T("xray.part.heart", "HEART PIERCED");
		case "aorta":
			sev = Severity.Fatal;
			return Loc.T("xray.wounds.aorta", "AORTA TORN");
		case "vena_cava":
			sev = Severity.Critical;
			return Loc.T("xray.wounds.vena_cava", "VENA CAVA TORN");
		case "lung_l":
			sev = Severity.Critical;
			return Loc.T("xray.part.lung_l", "LEFT LUNG PIERCED");
		case "lung_r":
			sev = Severity.Critical;
			return Loc.T("xray.part.lung_r", "RIGHT LUNG PIERCED");
		case "liver":
			return Loc.T("xray.part.liver", "LIVER RUPTURED");
		case "spleen":
			return Loc.T("xray.part.spleen", "SPLEEN RUPTURED");
		case "kidney_l":
			return Loc.T("xray.part.kidney_l", "LEFT KIDNEY DESTROYED");
		case "kidney_r":
			return Loc.T("xray.part.kidney_r", "RIGHT KIDNEY DESTROYED");
		case "stomach":
			return Loc.T("xray.part.stomach", "STOMACH PERFORATED");
		case "intestines":
			return Loc.T("xray.part.intestines", "INTESTINES TORN");
		case "bladder":
			sev = Severity.Moderate;
			return Loc.T("xray.part.bladder", "BLADDER RUPTURED");
		case "carotid_l":
			sev = Severity.Critical;
			return Loc.T("xray.part.carotid_l", "LEFT CAROTID ARTERY SEVERED");
		case "carotid_r":
			sev = Severity.Critical;
			return Loc.T("xray.part.carotid_r", "RIGHT CAROTID ARTERY SEVERED");
		case "femoral_l":
			sev = Severity.Critical;
			return Loc.T("xray.part.femoral_l", "LEFT FEMORAL ARTERY SEVERED");
		case "femoral_r":
			sev = Severity.Critical;
			return Loc.T("xray.part.femoral_r", "RIGHT FEMORAL ARTERY SEVERED");
		case "brachial_l":
			return Loc.T("xray.wounds.left", "LEFT") + " " + Loc.T("xray.wounds.brachial", "ARM ARTERY CUT");
		case "brachial_r":
			return Loc.T("xray.wounds.right", "RIGHT") + " " + Loc.T("xray.wounds.brachial", "ARM ARTERY CUT");
		default:
			return key.ToUpperInvariant();
		}
	}

	public static Anatomy.Body Build13(Anatomy.Body b, Dictionary<int, V3> bones)
	{
		try
		{
			if (b == null || b.Animal || bones == null || bones.Count == 0)
			{
				return b;
			}
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.OrganShapes") is Func<int[], float[], string> func))
			{
				return b;
			}
			int[] array = new int[bones.Count];
			float[] array2 = new float[bones.Count * 3];
			int num = 0;
			foreach (KeyValuePair<int, V3> bone in bones)
			{
				array[num] = bone.Key;
				array2[num * 3] = bone.Value.X;
				array2[num * 3 + 1] = bone.Value.Y;
				array2[num * 3 + 2] = bone.Value.Z;
				num++;
			}
			string text = func(array, array2);
			if (string.IsNullOrEmpty(text))
			{
				return b;
			}
			string[] array3 = text.Split('\n');
			List<Anatomy.Sphere> list = new List<Anatomy.Sphere>();
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array4 = array3[i].Split(' ');
				if (array4.Length == 5 && float.TryParse(array4[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array4[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && float.TryParse(array4[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && float.TryParse(array4[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					Anatomy.Sphere sphere = new Anatomy.Sphere();
					sphere.Key = array4[0];
					sphere.Name = OrganName(array4[0], out var sev);
					sphere.Severity = sev;
					sphere.C = new V3(result2, result3, result4);
					sphere.R = result;
					list.Add(sphere);
				}
			}
			if (list.Count == 0)
			{
				return b;
			}
			b.Organs.Clear();
			b.Organs.AddRange(list);
			if (!_shapesLogged)
			{
				_shapesLogged = true;
				Log("organ hitboxes from Wounds: " + list.Count + " balls");
			}
		}
		catch (Exception ex)
		{
			Err("organs", ex);
		}
		return b;
	}

	private static bool RobCore(int h, int pl, bool alsoIntimidated)
	{
		if (h == 0 || pl == 0)
		{
			return false;
		}
		if (OutfitGang.IsMember(h))
		{
			return true;
		}
		int num = Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>());
		bool flag = Function.Call<bool>(16374974709643152060uL, new InputArgument[3] { h, num, false });
		bool flag2 = !flag && Function.Call<bool>(4314394728910750741uL, new InputArgument[1] { h }) && Function.Call<int>(15039681574686282519uL, new InputArgument[1] { h }) == pl;
		bool flag3 = false;
		if (!flag && !flag2 && alsoIntimidated)
		{
			flag3 = Function.Call<bool>(6302676995993906154uL, new InputArgument[1] { h });
		}
		if (flag || flag2 || flag3)
		{
			int tickCount = Environment.TickCount;
			if (_robLogged < 200 && (tickCount - _robLogAt > 3000 || tickCount - _robLogAt < 0))
			{
				_robLogAt = tickCount;
				_robLogged++;
				Log("rob guard: ped " + h + (flag ? " being robbed" : (flag2 ? " grappled by you" : " intimidated (hands up)")) + " - Nemesis nerve/flee skipped so the vanilla rob can finish");
			}
			return true;
		}
		return false;
	}

	public static bool RobGuard(Ped p, Ped player)
	{
		try
		{
			if (p == null || player == null)
			{
				return false;
			}
			return RobCore(p.Handle, player.Handle, alsoIntimidated: true);
		}
		catch (Exception ex)
		{
			Err("RobGuard", ex);
			return false;
		}
	}

	public static bool RobGuardRun(int h, Ped player)
	{
		try
		{
			if (player == null)
			{
				return false;
			}
			return RobCore(h, player.Handle, alsoIntimidated: false);
		}
		catch (Exception ex)
		{
			Err("RobGuardRun", ex);
			return false;
		}
	}

	public static void SeedBody(Anatomy.Body body)
	{
		try
		{
			if (body == null || body.Bones == null || body.Bones.Count > 0)
			{
				return;
			}
			body.Bones[56200] = body.PelvisPos;
			body.Bones[14283] = body.NeckPos;
			body.Bones[21030] = body.HeadCenter;
			int[] spineChain = Anatomy.SpineChain;
			if (spineChain != null)
			{
				int num = spineChain.Length;
				for (int i = 0; i < num; i++)
				{
					if (!body.Bones.ContainsKey(spineChain[i]))
					{
						float frac = ((num <= 1) ? 0f : ((float)i / (float)(num - 1)));
						body.Bones[spineChain[i]] = body.TorsoPoint(frac, 0f, 0f);
					}
				}
			}
			body.Bones[56200] = body.PelvisPos;
			body.Bones[14283] = body.NeckPos;
			body.Bones[21030] = body.HeadCenter;
		}
		catch (Exception ex)
		{
			Err("seed", ex);
		}
	}

	public static void EnsurePoints(List<V3> pts, Anatomy.Body body)
	{
		try
		{
			if (pts != null && pts.Count <= 0)
			{
				if (body != null)
				{
					pts.Add(body.PelvisPos);
					pts.Add(body.NeckPos);
					pts.Add(body.HeadCenter);
				}
				else
				{
					pts.Add(new V3(0f, 0f, 1f));
				}
			}
		}
		catch (Exception ex)
		{
			Err("points", ex);
			if (pts != null && pts.Count == 0)
			{
				pts.Add(new V3(0f, 0f, 1f));
			}
		}
	}

	private static void CopyBones(XRayEntry from, XRayEntry to)
	{
		if (from != null && to != null && from.Bones != null && from.Bones.Count != 0)
		{
			if (to.Bones == null)
			{
				to.Bones = new List<BonePoint>();
			}
			to.Bones.Clear();
			for (int i = 0; i < from.Bones.Count; i++)
			{
				BonePoint bonePoint = from.Bones[i];
				BonePoint item = default(BonePoint);
				item.Id = bonePoint.Id;
				item.P = bonePoint.P;
				to.Bones.Add(item);
			}
			if (to.RecordedBoneId == 0)
			{
				to.RecordedBoneId = from.RecordedBoneId;
			}
		}
	}

	private static int BoneOfRec(string rec)
	{
		if (string.IsNullOrEmpty(rec))
		{
			return 0;
		}
		int num = rec.IndexOf("w=", StringComparison.Ordinal);
		if (num < 0)
		{
			return 0;
		}
		int num2 = rec.IndexOf('|', num);
		if (num2 < 0)
		{
			return 0;
		}
		int num3 = rec.IndexOf('|', num2 + 1);
		switch ((num3 < 0) ? rec.Substring(num2 + 1) : rec.Substring(num2 + 1, num3 - num2 - 1))
		{
		case "Head":
			return 21030;
		case "Neck":
			return 14283;
		case "Chest":
		case "Torso":
			return 14413;
		case "Abdomen":
		case "Belly":
		case "Gut":
			return 14411;
		case "Pelvis":
		case "Hips":
			return 56200;
		case "LeftArm":
		case "LArm":
			return 37873;
		case "RightArm":
		case "RArm":
			return 46065;
		case "LeftLeg":
		case "LLeg":
			return 65478;
		case "RightLeg":
		case "RLeg":
			return 6884;
		case "LeftHand":
		case "LHand":
			return 34606;
		case "RightHand":
		case "RHand":
			return 22798;
		default:
			return 0;
		}
	}

	private static void CaptureBones(int ped, XRayEntry e)
	{
		try
		{
			if (ped == 0 || e == null || !Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { ped }))
			{
				return;
			}
			if (e.VictimModel == 0)
			{
				e.VictimModel = (uint)Function.Call<int>(15741956411112870757uL, new InputArgument[1] { ped });
			}
			Vector3 vector = Function.Call<Vector3>(12136461052684137549uL, new InputArgument[3] { ped, true, false });
			double num = (double)Function.Call<float>(13992927676108592391uL, new InputArgument[1] { ped }) * Math.PI / 180.0;
			V3 b = new V3((float)(0.0 - Math.Sin(num)), (float)Math.Cos(num), 0f);
			V3 b2 = new V3((float)Math.Cos(num), (float)Math.Sin(num), 0f);
			if (e.Bones == null)
			{
				e.Bones = new List<BonePoint>();
			}
			e.Bones.Clear();
			int[] allBones = Anatomy.AllBones;
			foreach (int num2 in allBones)
			{
				if (Function.Call<int>(4558360841545231921uL, new InputArgument[2] { ped, num2 }) != -1)
				{
					Vector3 vector2 = Function.Call<Vector3>(1711508347870014286uL, new InputArgument[5] { ped, num2, 0f, 0f, 0f });
					V3 a = new V3(vector2.X - vector.X, vector2.Y - vector.Y, vector2.Z - vector.Z);
					BonePoint item = default(BonePoint);
					item.Id = num2;
					item.P = new V3(V3.Dot(a, b2), V3.Dot(a, b), a.Z);
					e.Bones.Add(item);
				}
			}
		}
		catch (Exception ex)
		{
			Err("bones", ex);
		}
	}

	private static void Err(string where, Exception ex)
	{
		if (++_errs <= 20)
		{
			Log("error in " + where + ": " + ex.GetType().Name + ": " + ex.Message);
		}
	}

	private static void Log(string msg)
	{
		try
		{
			if (_logLines > 3000)
			{
				return;
			}
			if (_logPath == null)
			{
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE");
				_logPath = Path.Combine(text, "wounds_xray.log");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				if (File.Exists(_logPath) && new FileInfo(_logPath).Length > 524288)
				{
					File.WriteAllText(_logPath, "");
				}
			}
			if (!_announced)
			{
				_announced = true;
				File.AppendAllText(_logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " --- nemesis-xray 2.7 (2.6 + Stranger recruit API) loaded\r\n");
			}
			_logLines++;
			File.AppendAllText(_logPath, DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + msg + "\r\n");
		}
		catch
		{
		}
	}
}
