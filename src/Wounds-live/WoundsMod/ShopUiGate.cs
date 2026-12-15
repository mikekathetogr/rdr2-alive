namespace WoundsMod;

public static class ShopUiGate
{
	public static string HideWhy(bool enabled, bool pauseMenuActive, bool playerControlOn)
	{
		if (!enabled)
		{
			return null;
		}
		if (pauseMenuActive)
		{
			return "a vanilla menu is open (pause / frontend)";
		}
		if (!playerControlOn)
		{
			return "the game has your controls (shop catalogue / scene open)";
		}
		return null;
	}

	public static string Line(string shop, bool pauseMenuActive, bool playerControlOn, string hideWhy)
	{
		return "[SHOPUI] at " + shop + ": pauseMenu=" + pauseMenuActive + " playerControl=" + playerControlOn + " -> " + (hideWhy ?? "hint may show");
	}
}
