using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TestBench;

internal static class Bridges
{
	private const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public static bool WoundsUp => Get("WoundsMod.v1.Command") is Func<string, int, string, bool>;

	public static bool HostageUp => Get("HostageMod.v1.Command") is Func<string, int, string, bool>;

	public static bool OutfitUp => Outfit() != null;

	public static object Get(string key)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData(key);
		}
		catch
		{
			return null;
		}
	}

	public static bool WoundsCmd(string cmd, int ped, string arg)
	{
		if (!(Get("WoundsMod.v1.Command") is Func<string, int, string, bool> func))
		{
			return false;
		}
		try
		{
			return func(cmd, ped, arg);
		}
		catch
		{
			return false;
		}
	}

	public static string BodyState(int ped)
	{
		if (!(Get("WoundsMod.v1.BodyState") is Func<int, string> func))
		{
			return "";
		}
		try
		{
			return func(ped) ?? "";
		}
		catch
		{
			return "";
		}
	}

	public static bool OtherMenuOpen()
	{
		try
		{
			object obj = Get("OutfitMod.v1.MenuOpen");
			bool flag = default(bool);
			int num;
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			if (((uint)num & (flag ? 1u : 0u)) != 0)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Get("WoundsMod.v1.MenuOpen") is Func<bool> func && func())
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool HostageCmd(string cmd, int ped, string arg)
	{
		if (!(Get("HostageMod.v1.Command") is Func<string, int, string, bool> func))
		{
			return false;
		}
		try
		{
			return func(cmd, ped, arg);
		}
		catch
		{
			return false;
		}
	}

	public static bool HeldByHostage(int ped)
	{
		if (!(Get("HostageMod.v1.Held") is Func<int, string> func))
		{
			return false;
		}
		try
		{
			return !string.IsNullOrEmpty(func(ped));
		}
		catch
		{
			return false;
		}
	}

	public static bool BoundByHostage(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			Type type = HostageType("HostageMod.Api.HostageApi");
			MethodInfo methodInfo = ((type != null) ? type.GetMethod("GetState", new Type[1] { typeof(int) }) : null);
			if (methodInfo != null)
			{
				object obj = methodInfo.Invoke(null, new object[1] { ped });
				if (obj != null && string.Equals(obj.ToString(), "Bound", StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		try
		{
			string text = ((Get("HostageMod.v1.Held") is Func<int, string> func) ? func(ped) : null);
			if (!string.IsNullOrEmpty(text) && text.IndexOf("(Bound)", StringComparison.Ordinal) >= 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string WoundsQuery(int ped)
	{
		if (!(Get("WoundsMod.v1.Query") is Func<int, string> func))
		{
			return "";
		}
		try
		{
			return func(ped) ?? "";
		}
		catch
		{
			return "";
		}
	}

	public static int HostageExcludeTestRiders()
	{
		try
		{
			object obj = HostageScript();
			if (obj == null)
			{
				return -1;
			}
			object obj2 = Field(obj, "Cfg");
			if (obj2 == null)
			{
				return -1;
			}
			object obj3 = Field(obj2, "ExcludeTestRiders");
			if (obj3 == null)
			{
				return -1;
			}
			return Convert.ToBoolean(obj3) ? 1 : 0;
		}
		catch
		{
			return -1;
		}
	}

	public static Type HostageType(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type type = null;
				try
				{
					type = assembly.GetType(name, throwOnError: false);
				}
				catch
				{
				}
				if (type != null)
				{
					return type;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static object HostageScript()
	{
		try
		{
			return Field(HostageType("HostageMod.Api.Runtime"), "Instance");
		}
		catch
		{
			return null;
		}
	}

	public static GritCore.Snap LiveGrit(int ped)
	{
		GritCore.Snap snap = new GritCore.Snap();
		try
		{
			Type type = HostageType("HostageMod.GritRules");
			if (type == null)
			{
				snap.HostageUp = HostageUp;
				snap.Error = (HostageUp ? "Hostage is running but has no grit bar (need Hostage 0.6.81+; 0.6.85 is installed for layered Mode)." : "Hostage is not running - the men still spawn, but there is no grit bar to read.");
				return snap;
			}
			snap.HostageUp = true;
			try
			{
				string text = Field(type, "Mode") as string;
				if (!string.IsNullOrEmpty(text))
				{
					snap.Mode = text;
				}
			}
			catch
			{
			}
			snap.IsLayered = string.Equals(snap.Mode, "Layered", StringComparison.OrdinalIgnoreCase);
			try
			{
				object obj2 = Field(type, "BraveThreshold");
				if (obj2 != null)
				{
					snap.BraveTh = Convert.ToInt32(obj2);
				}
			}
			catch
			{
			}
			try
			{
				object obj4 = Field(type, "NormalThreshold");
				if (obj4 != null)
				{
					snap.NormalTh = Convert.ToInt32(obj4);
				}
			}
			catch
			{
			}
			try
			{
				object obj6 = Field(type, "CowardThreshold");
				if (obj6 != null)
				{
					snap.CowardTh = Convert.ToInt32(obj6);
				}
			}
			catch
			{
			}
			try
			{
				object obj8 = Field(type, "SurrenderGritThreshold");
				if (obj8 != null)
				{
					snap.GatesTh = Convert.ToInt32(obj8);
				}
			}
			catch
			{
			}
			try
			{
				object obj10 = Field(type, "AdrenalineGrit");
				if (obj10 != null)
				{
					snap.AdrenalineGrit = Convert.ToSingle(obj10);
				}
			}
			catch
			{
			}
			try
			{
				object obj12 = Field(type, "AdrenalineFadeSec");
				if (obj12 != null)
				{
					snap.AdrenalineFadeSec = Convert.ToSingle(obj12);
				}
			}
			catch
			{
			}
			if (ped != 0 && Field(Field(HostageScript(), "HoldUpMgr"), "_grit") is IDictionary dictionary && dictionary.Contains(ped))
			{
				object o = dictionary[ped];
				snap.HasEval = true;
				try
				{
					snap.Gives = Convert.ToBoolean(Field(o, "Gives"));
				}
				catch
				{
				}
				try
				{
					snap.Grit = Convert.ToInt32(Field(o, "Grit"));
				}
				catch
				{
				}
				try
				{
					snap.Why = (Field(o, "Why") as string) ?? "";
				}
				catch
				{
				}
				GritCore.ParseWhy(snap);
			}
		}
		catch (Exception ex)
		{
			snap.Error = "could not read grit (" + ex.Message + "). Watch Hostage.log [GRIT] instead.";
		}
		return snap;
	}

	public static bool IsMember(int ped)
	{
		if (!(Get("OutfitMod.v1.IsMember") is Func<int, bool> func))
		{
			return false;
		}
		try
		{
			return func(ped);
		}
		catch
		{
			return false;
		}
	}

	public static string NameOf(int ped)
	{
		if (!(Get("OutfitMod.v1.NameOf") is Func<int, string> func))
		{
			return null;
		}
		try
		{
			return func(ped);
		}
		catch
		{
			return null;
		}
	}

	public static float[] CampPos()
	{
		if (!(Get("OutfitMod.v1.CampPos") is Func<float[]> func))
		{
			return null;
		}
		try
		{
			return func();
		}
		catch
		{
			return null;
		}
	}

	public static object Outfit()
	{
		try
		{
			return (Get("OutfitMod.v1.GangCmd") as Delegate)?.Target;
		}
		catch
		{
			return null;
		}
	}

	public static object Field(object o, string name)
	{
		if (o == null)
		{
			return null;
		}
		Type obj = (o as Type) ?? o.GetType();
		object obj2 = ((o is Type) ? null : o);
		Type type = obj;
		while (type != null)
		{
			FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return field.GetValue(obj2);
			}
			PropertyInfo property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				return property.GetValue(obj2);
			}
			type = type.BaseType;
		}
		return null;
	}

	public static bool SetField(object o, string name, object v)
	{
		if (o == null)
		{
			return false;
		}
		FieldInfo field = o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			return false;
		}
		field.SetValue(o, Convert.ChangeType(v, field.FieldType));
		return true;
	}

	public static object Call(object o, string name, params object[] args)
	{
		if (o == null)
		{
			throw new InvalidOperationException("Outfit is not running");
		}
		MethodInfo methodInfo = o.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((MethodInfo x) => x.Name == name && x.GetParameters().Length == args.Length);
		if (methodInfo == null)
		{
			throw new MissingMethodException("Outfit has no " + name + " (version changed?)");
		}
		return methodInfo.Invoke(o, args);
	}

	public static bool OutfitHas(string method)
	{
		return Outfit()?.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Any((MethodInfo x) => x.Name == method) ?? false;
	}

	public static string OutfitRivalHere()
	{
		object obj = Outfit();
		if (obj == null)
		{
			return null;
		}
		try
		{
			object obj2 = Field(obj, "Here");
			return (obj2 == null) ? null : (Call(obj, "TkRival", obj2) as string);
		}
		catch
		{
			return null;
		}
	}

	public static (string name, float x, float y, float z)? HeldSite()
	{
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				return null;
			}
			Type type = obj.GetType().Assembly.GetType("OutfitMod.Store");
			if (type == null)
			{
				return null;
			}
			if (!(Field(Field(type, "Data"), "Members") is IEnumerable enumerable))
			{
				return null;
			}
			foreach (object item2 in enumerable)
			{
				if (!(Field(item2, "State") as string != "held"))
				{
					float num = Convert.ToSingle(Field(item2, "RescueX"));
					float num2 = Convert.ToSingle(Field(item2, "RescueY"));
					float item = Convert.ToSingle(Field(item2, "RescueZ"));
					if (num != 0f || num2 != 0f)
					{
						return ((Field(item2, "Name") as string) ?? "your man", num, num2, item);
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string HeatTurn(string gang, string kind, string why)
	{
		if (!(Get("Heat.v1.TriggerTurningPoint") is Func<string, string, string, string> func))
		{
			return "Heat is not running";
		}
		try
		{
			return func(gang, kind, why);
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static string HeatLookouts(bool on)
	{
		if (!(Get("Heat.v1.SetLookouts") is Func<bool, string> func))
		{
			return "Heat is not running";
		}
		try
		{
			return func(on);
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static string HeatQuery(string what)
	{
		if (!(Get("Heat.v1.Query") is Func<string, string, string> func))
		{
			return "Heat is not running";
		}
		try
		{
			return func(what, "") ?? "";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static string FavorsQuery(string what)
	{
		if (!(Get("Favors.v1.Query") is Func<string, string, string> func))
		{
			return "Favors is not running";
		}
		try
		{
			return func(what, "") ?? "";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static string Hook(string mod, string cmd, string arg)
	{
		if (!(Get(mod + ".v1.TestBenchHook") is Func<string, string, string> func))
		{
			return mod + " test hook not found - install the testhook build of " + mod + " (stage-testbench-011) or its [TestBenchHook] Enabled is false.";
		}
		try
		{
			return func(cmd, arg ?? "") ?? "";
		}
		catch (Exception ex)
		{
			return mod + " test hook: " + ex.Message;
		}
	}

	public static string TownHere()
	{
		try
		{
			string text = Field(Field(Outfit(), "Here"), "Town") as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return "Valentine";
	}

	public static string Bus<T>(string key, Func<T, string> call, string missing)
	{
		if (!(Get(key) is T arg))
		{
			return missing;
		}
		try
		{
			return call(arg) ?? "";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static string OutfitVersion()
	{
		try
		{
			return Outfit()?.GetType().Assembly.GetName().Version.ToString();
		}
		catch
		{
			return null;
		}
	}

	public static string RideTemp(int ped, string name)
	{
		if (IsMember(ped))
		{
			return "already";
		}
		object obj = Outfit();
		if (obj == null)
		{
			return "Outfit is not running.";
		}
		try
		{
			Type type = obj.GetType().Assembly.GetType("OutfitMod.Member");
			if (type == null)
			{
				return "Outfit has no Member type (version changed?).";
			}
			object obj2 = Activator.CreateInstance(type);
			SetField(obj2, "Id", "tb-sim-" + ped);
			SetField(obj2, "Name", RiderNames.Decorate(ped, string.IsNullOrEmpty(name) ? "Test rider" : name, RiderNames.Enabled));
			SetField(obj2, "Temper", "drifter");
			SetField(obj2, "State", "posse");
			SetField(obj2, "Loyalty", 80);
			if (SpawnCore.Armed)
			{
				SetField(obj2, "StdKit", true);
			}
			Call(obj, "MakeFollower", obj2, ped);
			if (RiderNames.Enabled)
			{
				Log.Info("[RIDERNAME] ped " + ped + " is " + RiderNames.First(ped) + " (" + (string.IsNullOrEmpty(name) ? "Test rider" : name) + ")");
			}
			if (SpawnCore.Armed)
			{
				ArmTempRider(ped);
			}
			return IsMember(ped) ? "ok" : "ok-pending";
		}
		catch (Exception ex)
		{
			return "Outfit RideTemp: " + (ex.InnerException ?? ex).Message;
		}
	}

	public static void ArmTempRider(int ped)
	{
		if (SpawnCore.Armed && N.Alive(ped))
		{
			N.GiveWeapon(ped, "WEAPON_REPEATER_CARBINE", 80, equip: false);
			N.GiveWeapon(ped, "WEAPON_REVOLVER_CATTLEMAN", 60, equip: true);
		}
	}

	public static string PosseMode(int ped)
	{
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				return null;
			}
			if (!(Field(obj, "_posse") is IEnumerable enumerable))
			{
				return null;
			}
			foreach (object item in enumerable)
			{
				object obj2 = Field(item, "Ped");
				if (obj2 != null && Convert.ToInt32(obj2) == ped)
				{
					return (Field(item, "Mode") as string) ?? "follow";
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string DropTempRider(int ped)
	{
		object obj = Outfit();
		if (obj == null)
		{
			return "Outfit is not running.";
		}
		if (!IsMember(ped))
		{
			return "not-member";
		}
		try
		{
			if (!(Field(obj, "_posse") is IEnumerable enumerable))
			{
				return "Outfit has no posse list (version changed?).";
			}
			object obj2 = null;
			foreach (object item in enumerable)
			{
				object obj3 = Field(item, "Ped");
				if (obj3 != null && Convert.ToInt32(obj3) == ped)
				{
					obj2 = item;
					break;
				}
			}
			if (obj2 == null)
			{
				return "not-in-posse";
			}
			if (!((Field(Field(obj2, "M"), "Id") as string) ?? "").StartsWith("tb-sim-", StringComparison.Ordinal))
			{
				return "not-temp";
			}
			Call(obj, "RemoveFollower", obj2, false);
			return "ok";
		}
		catch (Exception ex)
		{
			return "Outfit DropTempRider: " + (ex.InnerException ?? ex).Message;
		}
	}

	public static bool? LiveHogtieOnly()
	{
		try
		{
			Type type = HostageType("OutfitMod.HogtieOnly") ?? OutfitType("OutfitMod.HogtieOnly");
			if (type == null)
			{
				return null;
			}
			object obj = Field(type, "Enabled");
			if (obj == null)
			{
				return null;
			}
			return Convert.ToBoolean(obj);
		}
		catch
		{
			return null;
		}
	}

	private static Type OutfitType(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		try
		{
			object obj = Outfit();
			if (obj != null)
			{
				Type type = obj.GetType().Assembly.GetType(name);
				if (type != null)
				{
					return type;
				}
			}
		}
		catch
		{
		}
		return HostageType(name);
	}

	public static bool TrySetHogtieOnly(bool on, out bool previous, out string err)
	{
		previous = false;
		err = null;
		try
		{
			Type type = OutfitType("OutfitMod.HogtieOnly");
			if (type == null)
			{
				err = "Outfit has no HogtieOnly switch (need Outfit 0.7.321+).";
				return false;
			}
			object obj = Field(type, "Enabled");
			if (obj != null)
			{
				previous = Convert.ToBoolean(obj);
			}
			if (!SetFieldOnType(type, "Enabled", on))
			{
				err = "could not set HogtieOnly.Enabled (version changed?).";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			err = "could not set HogtieOnly: " + ex.Message;
			return false;
		}
	}

	private static bool SetFieldOnType(Type typ, string name, object v)
	{
		if (typ == null)
		{
			return false;
		}
		Type type = typ;
		while (type != null)
		{
			FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field.IsStatic)
			{
				field.SetValue(null, Convert.ChangeType(v, field.FieldType));
				return true;
			}
			type = type.BaseType;
		}
		return false;
	}

	public static HealCore.Snap LiveHeal()
	{
		HealCore.Snap snap = new HealCore.Snap();
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				return snap;
			}
			snap.OutfitUp = true;
			try
			{
				object obj2 = Field(Field(obj, "Cfg"), "HealEnabled");
				snap.HealOn = obj2 == null || Convert.ToBoolean(obj2);
			}
			catch
			{
				snap.HealOn = true;
			}
			snap.MedicUp = Get("WoundsMod.v1.ApplyTreatmentBy") != null;
			try
			{
				Type type = OutfitType("OutfitMod.Store");
				object obj4 = ((type == null) ? null : Field(type, "Data"));
				object obj5 = ((obj4 == null) ? null : Field(obj4, "HealChoice"));
				if (obj5 != null)
				{
					snap.Choice = HealCore.FromSave(Convert.ToInt32(obj5));
				}
			}
			catch
			{
			}
			snap.Token = HealCore.ChoiceName(snap.Choice);
			try
			{
				object obj7 = Field(obj, "_hlTreated");
				if (obj7 != null)
				{
					snap.Treated = Convert.ToInt32(obj7);
				}
				snap.LastWait = Field(obj, "_hlLastWait") as string;
				object obj8 = Field(obj, "_hlWasQuiet");
				if (obj8 != null)
				{
					snap.Quiet = Convert.ToBoolean(obj8);
				}
				if (Field(obj, "_hlRuns") is IEnumerable enumerable)
				{
					foreach (object item in enumerable)
					{
						if (item == null)
						{
							continue;
						}
						HealCore.Job job = new HealCore.Job();
						try
						{
							object obj9 = Field(item, "Patient");
							if (obj9 != null)
							{
								job.Patient = Convert.ToInt32(obj9);
							}
						}
						catch
						{
						}
						try
						{
							object obj11 = Field(item, "Phase");
							if (obj11 != null)
							{
								job.Phase = Convert.ToInt32(obj11);
							}
						}
						catch
						{
						}
						job.Healer = Field(item, "HName") as string;
						job.PatientName = Field(item, "PName") as string;
						job.Who = Field(item, "Who") as string;
						job.Kind = Field(item, "Kind") as string;
						snap.Jobs.Add(job);
					}
					snap.Runs = snap.Jobs.Count;
				}
			}
			catch (Exception ex)
			{
				snap.Error = "could not read live heal: " + ex.Message;
			}
			return snap;
		}
		catch (Exception ex2)
		{
			snap.Error = "could not read live heal: " + ex2.Message;
			return snap;
		}
	}

	public static bool TrySetHealChoice(int choice, out int previous, out string err)
	{
		previous = -1;
		err = null;
		try
		{
			if (Outfit() == null)
			{
				err = "Outfit is not running.";
				return false;
			}
			Type type = OutfitType("OutfitMod.Store");
			object obj = ((type == null) ? null : Field(type, "Data"));
			if (obj == null)
			{
				err = "Outfit has no heal choice store (need Outfit 0.7.285+).";
				return false;
			}
			object obj2 = Field(obj, "HealChoice");
			if (obj2 != null)
			{
				previous = HealCore.FromSave(Convert.ToInt32(obj2));
			}
			int num = ((choice >= 0) ? ((choice > 2) ? 2 : choice) : 0);
			if (!SetField(obj, "HealChoice", HealCore.ToSave(num)))
			{
				err = "could not set Store.Data.HealChoice (version changed?).";
				return false;
			}
			Type type2 = OutfitType("OutfitMod.CmdKeys");
			if (type2 != null)
			{
				SetFieldOnType(type2, "HealChoice", num);
			}
			return true;
		}
		catch (Exception ex)
		{
			err = "could not set heal choice: " + ex.Message;
			return false;
		}
	}

	public static bool TrySetCrewPriority(int want, out int previous, out bool prevKillAll, out string err)
	{
		previous = 0;
		prevKillAll = false;
		err = null;
		try
		{
			if (Outfit() == null)
			{
				err = "Outfit is not running.";
				return false;
			}
			Type type = OutfitType("OutfitMod.Store");
			object obj = ((type == null) ? null : Field(type, "Data"));
			if (obj == null)
			{
				err = "Outfit has no crew-priority store (need Outfit 0.7.284+).";
				return false;
			}
			object obj2 = Field(obj, "CrewPriority");
			object obj3 = Field(obj, "CrewKillAll");
			int num = 0;
			if (obj2 != null)
			{
				num = Convert.ToInt32(obj2);
			}
			if (obj3 != null)
			{
				prevKillAll = Convert.ToBoolean(obj3);
			}
			if ((num == 0) & prevKillAll)
			{
				num = 2;
			}
			previous = SimCore.ClampPrio(num);
			int num2 = SimCore.ClampPrio(want);
			bool flag = num2 == 2;
			if (!SetField(obj, "CrewPriority", num2))
			{
				err = "could not set Store.Data.CrewPriority (version changed?).";
				return false;
			}
			SetField(obj, "CrewKillAll", flag);
			Type type2 = OutfitType("OutfitMod.CmdKeys");
			if (type2 != null)
			{
				SetFieldOnType(type2, "Priority", num2);
				SetFieldOnType(type2, "KillAll", false);
			}
			return true;
		}
		catch (Exception ex)
		{
			err = "could not set F3 row 9: " + ex.Message;
			return false;
		}
	}

	public static bool LiveCamp(out float x, out float y, out float z)
	{
		x = (y = (z = 0f));
		try
		{
			if (!(Get("OutfitMod.v1.CampPos") is Func<float[]> func))
			{
				return false;
			}
			float[] array = func();
			if (array == null || array.Length < 3)
			{
				return false;
			}
			x = array[0];
			y = array[1];
			z = array[2];
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static object FindHostage(int ped)
	{
		try
		{
			object obj = HostageScript();
			if (obj == null || ped == 0)
			{
				return null;
			}
			if (!(Field(obj, "List") is IEnumerable enumerable))
			{
				return null;
			}
			foreach (object item in enumerable)
			{
				if (item != null)
				{
					object obj2 = Field(item, "Ped");
					if (obj2 != null && Convert.ToInt32(obj2) == ped)
					{
						return item;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool TryLeadToCamp(int ped, out string err)
	{
		err = null;
		try
		{
			object obj = HostageScript();
			if (obj == null)
			{
				err = "Hostage is not running (need Hostage 0.6.58+).";
				return false;
			}
			object obj2 = FindHostage(ped);
			if (obj2 == null)
			{
				err = "Hostage has not taken this man yet.";
				return false;
			}
			object obj3 = Field(obj2, "Grabbed");
			if (obj3 != null && Convert.ToBoolean(obj3))
			{
				err = LeadCore.Grabbed();
				return false;
			}
			Call(obj, "LeadToCamp", obj2);
			if (LiveLead(ped).Leading)
			{
				return true;
			}
			err = "Lead to camp did not start (he may not have taken the follow order, or no camp is set).";
			return false;
		}
		catch (Exception ex)
		{
			err = "could not start Lead to camp: " + ex.Message;
			return false;
		}
	}

	public static LeadCore.Snap LiveLead(int ped)
	{
		LeadCore.Snap snap = new LeadCore.Snap();
		try
		{
			snap.CampKnown = LiveCamp(out var _, out var _, out var _);
			object obj = HostageScript();
			if (obj == null)
			{
				if (!snap.CampKnown)
				{
					snap.Error = LeadCore.NoHostage();
				}
				return snap;
			}
			if (Field(obj, "_lcLeads") is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					if (item == null)
					{
						continue;
					}
					object obj2 = Field(item, "Ped");
					if (obj2 != null && Convert.ToInt32(obj2) == ped)
					{
						snap.Leading = true;
						snap.Name = Field(item, "Name") as string;
						object obj3 = Field(item, "ArrivedAt");
						if (obj3 != null)
						{
							snap.ArrivedAt = Convert.ToInt32(obj3);
						}
						snap.Arrived = snap.ArrivedAt != 0;
						object obj4 = Field(item, "Riding");
						if (obj4 != null)
						{
							snap.Riding = Convert.ToBoolean(obj4);
						}
						break;
					}
				}
			}
			try
			{
				object obj5 = Field(obj, "_lfKept");
				if (obj5 != null)
				{
					snap.Kept = Convert.ToInt32(obj5);
				}
				snap.SpeedName = Field(obj, "LfSpeedName") as string;
			}
			catch
			{
			}
			return snap;
		}
		catch (Exception ex)
		{
			snap.Error = "could not read lead: " + ex.Message;
			return snap;
		}
	}

	public static CarryCore.Snap LiveCarry()
	{
		CarryCore.Snap snap = new CarryCore.Snap();
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				return snap;
			}
			snap.OutfitUp = true;
			try
			{
				object o = Field(obj, "Cfg");
				object obj2 = Field(o, "GoCampEnabled");
				snap.Enabled = obj2 == null || Convert.ToBoolean(obj2);
				object obj3 = Field(o, "GoCampCarry");
				bool flag = obj3 == null || Convert.ToBoolean(obj3);
				object obj4 = Field(obj, "_gcCarry");
				snap.CarryOn = flag && (obj4 == null || Convert.ToBoolean(obj4));
			}
			catch
			{
				snap.Enabled = true;
				snap.CarryOn = true;
			}
			try
			{
				Type type = OutfitType("OutfitMod.Store");
				object obj6 = ((type == null) ? null : Field(type, "Data"));
				object obj7 = ((obj6 == null) ? null : Field(obj6, "CampSet"));
				if (obj7 != null)
				{
					snap.CampSet = Convert.ToBoolean(obj7);
				}
			}
			catch
			{
			}
			try
			{
				if (Field(obj, "_gcRuns") is IEnumerable enumerable)
				{
					foreach (object item in enumerable)
					{
						if (item == null)
						{
							continue;
						}
						CarryCore.Job job = new CarryCore.Job();
						try
						{
							object obj9 = Field(item, "Cargo");
							if (obj9 != null)
							{
								job.Cargo = Convert.ToInt32(obj9);
							}
						}
						catch
						{
						}
						try
						{
							object obj11 = Field(item, "Phase");
							if (obj11 != null)
							{
								job.Phase = Convert.ToInt32(obj11);
							}
						}
						catch
						{
						}
						job.CargoName = Field(item, "CargoName") as string;
						job.Kind = Field(item, "Kind")?.ToString();
						try
						{
							object obj13 = Field(item, "F");
							object o2 = ((obj13 == null) ? Field(item, "M") : Field(obj13, "M"));
							job.Who = Field(o2, "Name") as string;
						}
						catch
						{
						}
						if (string.IsNullOrEmpty(job.Who))
						{
							try
							{
								job.Who = Field(Field(item, "M"), "Name") as string;
							}
							catch
							{
							}
						}
						snap.Jobs.Add(job);
					}
					snap.Runs = snap.Jobs.Count;
				}
			}
			catch (Exception ex)
			{
				snap.Error = "could not read go-camp runs: " + ex.Message;
			}
			return snap;
		}
		catch (Exception ex2)
		{
			snap.Error = "could not read go-camp: " + ex2.Message;
			return snap;
		}
	}

	public static bool TrySetGoCampCarry(bool on, out bool previousCfg, out bool? previousLive, out string err)
	{
		previousCfg = true;
		previousLive = null;
		err = null;
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				err = "Outfit is not running.";
				return false;
			}
			object obj2 = Field(obj, "Cfg");
			if (obj2 == null)
			{
				err = "Outfit has no GoCamp config (need Outfit 0.7.316+).";
				return false;
			}
			object obj3 = Field(obj2, "GoCampCarry");
			if (obj3 != null)
			{
				previousCfg = Convert.ToBoolean(obj3);
			}
			object obj4 = Field(obj, "_gcCarry");
			if (obj4 != null)
			{
				previousLive = Convert.ToBoolean(obj4);
			}
			if (!SetField(obj2, "GoCampCarry", on))
			{
				err = "could not set Cfg.GoCampCarry (version changed?).";
				return false;
			}
			if (!SetField(obj, "_gcCarry", on))
			{
				err = "could not set the live carry switch (version changed?).";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			err = "could not set carry: " + ex.Message;
			return false;
		}
	}

	public static bool TryRestoreGoCampCarry(bool previousCfg, bool? previousLive, out string err)
	{
		err = null;
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				err = "Outfit is not running.";
				return false;
			}
			object obj2 = Field(obj, "Cfg");
			if (obj2 != null)
			{
				SetField(obj2, "GoCampCarry", previousCfg);
			}
			FieldInfo field = obj.GetType().GetField("_gcCarry", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(obj, previousLive);
			}
			return true;
		}
		catch (Exception ex)
		{
			err = "could not restore carry: " + ex.Message;
			return false;
		}
	}

	public static bool TryGoCamp(out string err)
	{
		err = null;
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				err = "Outfit is not running.";
				return false;
			}
			Call(obj, "GoCampPressed");
			return true;
		}
		catch (Exception ex)
		{
			err = "could not start Go back to camp: " + ex.Message;
			return false;
		}
	}

	public static int DropTestEscorts(HashSet<string> keepIds)
	{
		int num = 0;
		try
		{
			if (Outfit() == null)
			{
				return 0;
			}
			Type type = OutfitType("OutfitMod.Store");
			object obj = ((type == null) ? null : Field(type, "Data"));
			IList list = ((obj == null) ? null : (Field(obj, "CrewEscorts") as IList));
			if (list == null)
			{
				return 0;
			}
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				object obj2 = list[num2];
				if (obj2 != null)
				{
					string item = (Field(obj2, "Id") as string) ?? "";
					if (((Field(obj2, "RiderId") as string) ?? "").StartsWith("tb-sim-", StringComparison.Ordinal) && (keepIds == null || !keepIds.Contains(item)))
					{
						list.RemoveAt(num2);
						num++;
					}
				}
			}
			if (num > 0)
			{
				try
				{
					MethodInfo method = type.GetMethod("Dirty", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						method.Invoke(null, null);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public static HashSet<string> EscortIds()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		try
		{
			Type type = OutfitType("OutfitMod.Store");
			if (Field((type == null) ? null : Field(type, "Data"), "CrewEscorts") is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					if (item != null)
					{
						string text = Field(item, "Id") as string;
						if (!string.IsNullOrEmpty(text))
						{
							hashSet.Add(text);
						}
					}
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	public static string Revivable(int ped)
	{
		try
		{
			if (!(Get("WoundsMod.v1.Revivable") is Func<int, string> func))
			{
				return "";
			}
			return func(ped) ?? "";
		}
		catch
		{
			return "";
		}
	}

	public static CprCore.Snap LiveCpr()
	{
		CprCore.Snap snap = new CprCore.Snap();
		try
		{
			snap.WoundsUp = WoundsUp;
			object obj = Outfit();
			if (obj == null)
			{
				return snap;
			}
			snap.OutfitUp = true;
			try
			{
				object obj2 = Field(Field(obj, "Cfg"), "CrewCprEnabled");
				snap.CprOn = obj2 == null || Convert.ToBoolean(obj2);
			}
			catch
			{
				snap.CprOn = true;
			}
			try
			{
				if (Field(obj, "_cprs") is IEnumerable enumerable)
				{
					foreach (object item in enumerable)
					{
						if (item == null)
						{
							continue;
						}
						CprCore.Job job = new CprCore.Job();
						try
						{
							object obj4 = Field(item, "PatientPed");
							if (obj4 != null)
							{
								job.Patient = Convert.ToInt32(obj4);
							}
						}
						catch
						{
						}
						try
						{
							object obj6 = Field(item, "HelperPed");
							if (obj6 != null)
							{
								job.Helper = Convert.ToInt32(obj6);
							}
						}
						catch
						{
						}
						job.PatientName = Field(item, "PatientName") as string;
						job.HelperName = Field(item, "HelperName") as string;
						job.Pulse = Field(item, "Pulse") as string;
						object obj8 = Field(item, "Asked");
						if (obj8 != null)
						{
							job.Asked = Convert.ToBoolean(obj8);
						}
						snap.Jobs.Add(job);
					}
					snap.Runs = snap.Jobs.Count;
				}
			}
			catch (Exception ex)
			{
				snap.Error = "could not read CPR runs: " + ex.Message;
			}
			return snap;
		}
		catch (Exception ex2)
		{
			snap.Error = "could not read CPR: " + ex2.Message;
			return snap;
		}
	}

	public static XchgCore.Snap LiveExchange()
	{
		XchgCore.Snap snap = new XchgCore.Snap();
		try
		{
			object obj = Outfit();
			if (obj == null)
			{
				return snap;
			}
			snap.OutfitUp = true;
			try
			{
				object obj2 = Field(Field(obj, "Cfg"), "ExchangeEnabled");
				snap.Enabled = obj2 == null || Convert.ToBoolean(obj2);
			}
			catch
			{
				snap.Enabled = true;
			}
			Type type = OutfitType("OutfitMod.Store");
			object obj4 = ((type == null) ? null : Field(type, "Data"));
			if (obj4 == null)
			{
				snap.Error = "Outfit has no camp save (need Outfit 0.7.222+).";
				return snap;
			}
			try
			{
				object obj5 = Field(obj4, "CampSet");
				if (obj5 != null)
				{
					snap.CampSet = Convert.ToBoolean(obj5);
				}
			}
			catch
			{
			}
			List<object> list = new List<object>();
			List<object> list2 = new List<object>();
			if (Field(obj4, "Prisoners") is IEnumerable enumerable)
			{
				foreach (object item2 in enumerable)
				{
					if (item2 != null)
					{
						list.Add(item2);
					}
				}
			}
			if (Field(obj4, "Members") is IEnumerable enumerable2)
			{
				foreach (object item3 in enumerable2)
				{
					if (item3 != null)
					{
						list2.Add(item3);
					}
				}
			}
			snap.Prisoners = list.Count;
			int num = 0;
			foreach (object item4 in list2)
			{
				if (Field(item4, "State") as string == "held")
				{
					num++;
				}
			}
			snap.Held = num;
			int num2 = 4;
			int val = 2;
			try
			{
				object o = Field(obj, "Cfg");
				object obj7 = Field(o, "ExchangeOfficerRank");
				if (obj7 != null)
				{
					num2 = Convert.ToInt32(obj7);
				}
				object obj8 = Field(o, "ExchangeOfficerMen");
				if (obj8 != null)
				{
					val = Convert.ToInt32(obj8);
				}
			}
			catch
			{
			}
			foreach (object item5 in list)
			{
				string text = Field(item5, "Faction") as string;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				List<(int, string)> list3 = new List<(int, string)>();
				foreach (object item6 in list2)
				{
					string obj10 = Field(item6, "State") as string;
					string a2 = Field(item6, "HeldBy") as string;
					if (obj10 != "held" || !string.Equals(a2, text, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					int item = 0;
					try
					{
						object obj11 = Field(item6, "Loyalty");
						if (obj11 != null)
						{
							item = Convert.ToInt32(obj11);
						}
					}
					catch
					{
					}
					list3.Add((item, (Field(item6, "Name") as string) ?? "your man"));
				}
				if (list3.Count == 0)
				{
					continue;
				}
				list3.Sort(((int loy, string name) a, (int loy, string name) b) => b.loy.CompareTo(a.loy));
				int num3 = 0;
				try
				{
					object obj13 = Field(item5, "Rank");
					if (obj13 != null)
					{
						num3 = Convert.ToInt32(obj13);
					}
				}
				catch
				{
				}
				int num4 = ((num3 < num2) ? 1 : Math.Max(1, val));
				if (num4 > list3.Count)
				{
					num4 = list3.Count;
				}
				XchgCore.Pair pair = new XchgCore.Pair
				{
					Prisoner = ((Field(item5, "Name") as string) ?? "the prisoner"),
					Faction = text
				};
				for (int i = 0; i < num4; i++)
				{
					pair.Men.Add(list3[i].Item2);
				}
				snap.Pairs.Add(pair);
			}
			return snap;
		}
		catch (Exception ex)
		{
			snap.Error = "could not read exchanges: " + ex.Message;
			return snap;
		}
	}

	public static string FireTieAll()
	{
		if (!(Get("OutfitMod.v1.TieAll") is Func<string> func))
		{
			return "no hook";
		}
		try
		{
			return func() ?? "ok";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}
}
