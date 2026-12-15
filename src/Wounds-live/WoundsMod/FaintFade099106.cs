namespace WoundsMod;

// 0.9.9.106 (Mike 12 Dec 20:36/20:37: "every time i bleed out im back up with some blood", "bleeding out should count as
// almost death"): the faint fades the screen to black itself, and the bleed-pause check reads a fading/faded screen as
// "cutscene, pause the bleed". So 1.5 s into every faint the faint ended itself ("comes round after 1 s (bleed paused
// (screen fading out))") and the bleed paused, so you could never bleed out. Now, while you are out cold under OUR fade, the
// screen fade is ignored: you lie out the full 25 s, you keep bleeding, and if nothing stops it you die where you lie
// (the 0.9.9.94 design). Loading screens and death still end it. Kill switch: Wounds.ini [Faint] OwnFadeKeepsBleed=false.
public sealed partial class WoundsScript
{
	private bool FaintOwnFade099106()
	{
		return Cfg.FaintOwnFadeKeepsBleed && _faintOn0994;
	}
}