using System;
using System.Linq;

namespace TestBench;

public sealed class Row
{
	public string Id;

	public string Group;

	public string Label;

	public string Trigger;

	public string Do;

	public string See;

	public bool Confirm;

	public bool HasTrigger
	{
		get
		{
			if (!string.IsNullOrEmpty(Trigger))
			{
				return Trigger != "none";
			}
			return false;
		}
	}

	public string[] Steps
	{
		get
		{
			if (!HasTrigger)
			{
				return new string[0];
			}
			return (from s in Trigger.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries)
				select s.Trim()).ToArray();
		}
	}

	public Row(string group, string id, string label, string trigger, bool confirm, string doText, string see)
	{
		Group = group;
		Id = id;
		Label = label;
		Trigger = trigger ?? "";
		Confirm = confirm;
		Do = doText;
		See = see;
	}
}
