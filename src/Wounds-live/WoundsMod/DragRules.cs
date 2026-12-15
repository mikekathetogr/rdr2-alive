using System;
using System.Collections.Generic;

namespace WoundsMod;

internal static class DragRules
{
	public sealed class Step
	{
		public WoundType Type;

		public BodyPart Part;

		public float Severity;

		public string Bone = "";

		public string Label;
	}

	public sealed class Watch
	{
		public float LastX = float.NaN;

		public float LastY;

		public int LastMs;

		public int DragSince = -1;

		public bool Dragging;

		public float Dose;

		public float Dist;

		public float TopSpeed;

		public int Steps;

		public bool Ended;

		public float EndDist;

		public float EndTop;

		public int EndSteps;

		public int Feed(float x, float y, int ms, bool canDrag, DragTuning t, out float speed)
		{
			speed = 0f;
			if (float.IsNaN(LastX) || ms <= LastMs)
			{
				LastX = x;
				LastY = y;
				LastMs = ms;
				return 0;
			}
			float num = (float)(ms - LastMs) / 1000f;
			float num2 = (float)Math.Sqrt((x - LastX) * (x - LastX) + (y - LastY) * (y - LastY));
			LastX = x;
			LastY = y;
			LastMs = ms;
			if (num > 0.5f || num2 > 30f)
			{
				Stop();
				return 0;
			}
			speed = num2 / num;
			if (!canDrag || speed < t.MinSpeed)
			{
				if (Dragging || DragSince >= 0)
				{
					Stop();
				}
				return 0;
			}
			if (DragSince < 0)
			{
				DragSince = ms;
			}
			if (!Dragging && ms - DragSince < t.StartMs)
			{
				return 0;
			}
			Dragging = true;
			Dist += num2;
			if (speed > TopSpeed)
			{
				TopSpeed = speed;
			}
			Dose += num2 * SpeedFactor(speed, t);
			int num3 = 0;
			while (Dose >= t.DosePerScrape * (float)(Steps + 1))
			{
				Steps++;
				num3++;
			}
			return num3;
		}

		public void Stop()
		{
			if (Dragging)
			{
				Ended = true;
				EndDist = Dist;
				EndTop = TopSpeed;
				EndSteps = Steps;
			}
			Dragging = false;
			DragSince = -1;
			Dose = 0f;
			Dist = 0f;
			TopSpeed = 0f;
			Steps = 0;
		}
	}

	public const string RashTag = "road rash (dragged)";

	public static float SpeedFactor(float v, DragTuning t)
	{
		if (v < t.MinSpeed)
		{
			return 0f;
		}
		return Math.Max(0.5f, Math.Min(3f, v / 4f));
	}

	public static bool CanBeDragged(bool offFeet, bool airborne, bool carried, bool attached, bool mounted, bool vehicle, bool water, bool dead, bool ko)
	{
		if (offFeet && !airborne && !carried && !attached && !mounted && !vehicle && !water && !dead)
		{
			return !ko;
		}
		return false;
	}

	public static BodyPart ScrapePart(int step)
	{
		BodyPart[] array = new BodyPart[11]
		{
			BodyPart.Torso,
			BodyPart.LThigh,
			BodyPart.RForearm,
			BodyPart.Torso,
			BodyPart.RThigh,
			BodyPart.LForearm,
			BodyPart.LUpperArm,
			BodyPart.Torso,
			BodyPart.RUpperArm,
			BodyPart.LCalf,
			BodyPart.RCalf
		};
		return array[Math.Abs(step) % array.Length];
	}

	public static List<Step> StepInjuries(int step, float speed, DragTuning t, Func<double> roll)
	{
		List<Step> list = new List<Step>();
		BodyPart bodyPart = ScrapePart(step);
		list.Add(new Step
		{
			Type = WoundType.Flesh,
			Part = bodyPart,
			Severity = t.ScrapeSeverity,
			Label = "scraped " + ((bodyPart == BodyPart.Torso) ? "back" : Names.Part(bodyPart))
		});
		if (speed >= t.FastSpeed)
		{
			if (roll() < (double)t.KnockChance)
			{
				bool flag = roll() < 0.34;
				list.Add(new Step
				{
					Type = (flag ? WoundType.Concussion : WoundType.Bruise),
					Part = BodyPart.Head,
					Severity = 1.5f,
					Label = (flag ? "head hit a rock (concussion)" : "head hit a rock")
				});
			}
			if (roll() < (double)t.BreakChance)
			{
				bool flag2 = roll() < 0.5;
				list.Add(flag2 ? new Step
				{
					Type = WoundType.Fracture,
					Part = BodyPart.Torso,
					Bone = "",
					Severity = 1f,
					Label = "broken ribs"
				} : new Step
				{
					Type = WoundType.Fracture,
					Part = ((step % 2 == 0) ? BodyPart.LForearm : BodyPart.RForearm),
					Bone = "radius",
					Severity = 1f,
					Label = "broken forearm"
				});
			}
		}
		return list;
	}
}
