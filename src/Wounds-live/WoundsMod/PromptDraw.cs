using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using RDR2;
using RDR2.Native;
using RDR2.UI;

namespace WoundsMod;

internal sealed class PromptDraw
{
	public enum Place
	{
		Standalone,
		TargetGroup,
		Shared
	}

	private sealed class Item
	{
		public string Text;

		public uint Ctrl;

		public bool Hold;

		public int Order;

		public int Since;

		public bool Done;

		public bool Ok;

		public int Group;

		public int LostSince;
	}

	public const int SharedGroup = 4931924;

	private readonly string _mod;

	private readonly Dictionary<int, Item> _items = new Dictionary<int, Item>();

	private readonly Dictionary<int, int> _joined = new Dictionary<int, int>();

	private readonly Dictionary<string, Place> _learned = new Dictionary<string, Place>();

	private readonly List<int> _tmp = new List<int>();

	private bool _episode;

	private Place _place;

	private string _ctx = "free";

	private int _anchor;

	private bool _allFailed;

	private int _lastNow;

	public string Mode = "auto";

	public string Style = "legacy";

	public int CheckMs = 500;

	public bool LegacyOn;

	public bool AllowLegacy;

	private int _order;

	private readonly List<TextElement> _lines = new List<TextElement>();

	private bool _legacyLogged;

	private int _episodeStart;

	public string LastResult = "";

	private static IntPtr _lit;

	private static readonly Dictionary<string, IntPtr> _strs = new Dictionary<string, IntPtr>();

	private const string RegKey = "KATHETO.PromptCtrls.v1";

	private static Dictionary<uint, int> _reg;

	private static readonly string[] MustBlockNames = new string[0];

	private static HashSet<uint> _mustBlock;

	private static readonly HashSet<uint> _guardLogged = new HashSet<uint>();

	private bool _partialLogged;

	private readonly List<Item> _sorted = new List<Item>();

	private TextElement _single;

	private bool _drawErrLogged;

	private const string StackKey = "KATHETO.LegacyStack.v1";

	private static int[] _stack;

	private static Dictionary<uint, string> _keyNames;

	private static readonly Dictionary<string, string> KeyTable = new Dictionary<string, string>
	{
		{ "INPUT_MINIGAME_CHANGE_BET_AXIS_Y", "=" },
		{ "INPUT_MINIGAME_DECREASE_BET", "Arrow Down" },
		{ "INPUT_PHOTO_MODE_ZOOM_OUT", "[" },
		{ "INPUT_PHOTO_MODE_CONTRAST_DOWN_ONLY", "[" },
		{ "INPUT_FRONTEND_RIGHT_AXIS_X", "[" },
		{ "INPUT_PHOTO_MODE_CONTRAST", "[" },
		{ "INPUT_CAMERA_ZOOM", "[" },
		{ "INPUT_SNIPER_ZOOM", "[" },
		{ "INPUT_SNIPER_ZOOM_OUT_ONLY", "[" },
		{ "INPUT_CAMERA_ADVANCED_ZOOM_OUT", "[" },
		{ "INPUT_PHOTO_MODE_ZOOM_IN", "]" },
		{ "INPUT_PHOTO_MODE_CONTRAST_UP_ONLY", "]" },
		{ "INPUT_SNIPER_ZOOM_IN_ONLY", "]" },
		{ "INPUT_CAMERA_ADVANCED_ZOOM_IN", "]" },
		{ "INPUT_MINIGAME_INCREASE_BET", "=" },
		{ "INPUT_EMOTE_DANCE", "1" },
		{ "INPUT_EMOTE_TWIRL_GUN_VAR_B", "1" },
		{ "INPUT_SELECT_QUICKSELECT_SIDEARMS_LEFT", "1" },
		{ "INPUT_EMOTE_GREET", "2" },
		{ "INPUT_EMOTE_TWIRL_GUN_VAR_A", "2" },
		{ "INPUT_SELECT_QUICKSELECT_DUALWIELD", "2" },
		{ "INPUT_EMOTE_COMM", "3" },
		{ "INPUT_EMOTE_TWIRL_GUN_VAR_D", "3" },
		{ "INPUT_SELECT_QUICKSELECT_SIDEARMS_RIGHT", "3" },
		{ "INPUT_EMOTE_TAUNT", "4" },
		{ "INPUT_EMOTE_TWIRL_GUN_VAR_C", "4" },
		{ "INPUT_SELECT_QUICKSELECT_UNARMED", "4" },
		{ "INPUT_SELECT_QUICKSELECT_MELEE_NO_UNARMED", "5" },
		{ "INPUT_SELECT_QUICKSELECT_SECONDARY_LONGARM", "6" },
		{ "INPUT_SELECT_QUICKSELECT_THROWN", "7" },
		{ "INPUT_SELECT_QUICKSELECT_PRIMARY_LONGARM", "8" },
		{ "INPUT_MINIGAME_HELP_NEXT", "A" },
		{ "INPUT_MULTIPLAYER_SPECTATE_PLAYER_PREV", "A" },
		{ "INPUT_HORSE_MOVE_LEFT_ONLY", "A" },
		{ "INPUT_VEH_BOAT_TURN_LEFT_ONLY", "A" },
		{ "INPUT_VEH_CAR_TURN_LEFT_ONLY", "A" },
		{ "INPUT_VEH_DRAFT_TURN_LEFT_ONLY", "A" },
		{ "INPUT_VEH_MOVE_LEFT_ONLY", "A" },
		{ "INPUT_MOVE_LEFT_ONLY", "A" },
		{ "INPUT_MINIGAME_FFF_X", "A" },
		{ "INPUT_PHOTO_MODE_MOVE_LEFT_ONLY", "A" },
		{ "INPUT_FRONTEND_NAV_LEFT", "A" },
		{ "INPUT_MINIGAME_DOMINOES_MOVE_LEFT_ONLY", "A" },
		{ "INPUT_FRONTEND_SCROLL_AXIS_X", "A" },
		{ "INPUT_FRONTEND_AXIS_X", "A" },
		{ "INPUT_HORSE_MOVE_LR", "A" },
		{ "INPUT_VEH_BOAT_TURN_LR", "A" },
		{ "INPUT_VEH_CAR_TURN_LR", "A" },
		{ "INPUT_VEH_DRAFT_TURN_LR", "A" },
		{ "INPUT_VEH_MOVE_LR", "A" },
		{ "INPUT_CREATOR_MOVE_LR", "A" },
		{ "INPUT_GAME_MENU_LEFT_AXIS_X", "A" },
		{ "INPUT_INSPECT_LR", "A" },
		{ "INPUT_MOVE_LR", "A" },
		{ "INPUT_SCRIPTED_FLY_LR", "A" },
		{ "INPUT_PHOTO_MODE_MOVE_LR", "A" },
		{ "INPUT_MINIGAME_FISHING_RIGHT_AXIS_X", "A" },
		{ "INPUT_HUD_SPECIAL", "Alt" },
		{ "INPUT_MULTIPLAYER_INFO", "Alt" },
		{ "INPUT_REVEAL_HUD", "Alt" },
		{ "INPUT_SELECT_RADAR_MODE", "Alt" },
		{ "INPUT_PC_FREE_LOOK", "Alt" },
		{ "INPUT_CREATOR_MENU_DOWN", "Arrow Down" },
		{ "INPUT_FRONTEND_DOWN", "Arrow Down" },
		{ "INPUT_GAME_MENU_DOWN", "Arrow Down" },
		{ "INPUT_TITHING_DECREASE_AMOUNT", "Arrow Down" },
		{ "INPUT_PHOTO_MODE_FILTER_INTENSITY_DOWN", "Arrow Down" },
		{ "INPUT_CAMERA_EXPRESSION_NEXT", "Arrow Down" },
		{ "INPUT_FRONTEND_MAP_NAV_DOWN", "Arrow Down" },
		{ "INPUT_PHOTO_MODE_FOCAL_LENGTH_DOWN_ONLY", "Arrow Down" },
		{ "INPUT_DOCUMENT_SCROLL_DOWN_ONLY", "Arrow Down" },
		{ "INPUT_FRONTEND_NAV_DOWN", "Arrow Down" },
		{ "INPUT_MINIGAME_DOMINOES_MOVE_DOWN_ONLY", "Arrow Down" },
		{ "INPUT_CREATOR_MENU_LEFT", "Arrow Left" },
		{ "INPUT_DOCUMENT_PAGE_PREV", "Arrow Left" },
		{ "INPUT_FRONTEND_LEFT", "Arrow Left" },
		{ "INPUT_GAME_MENU_LEFT", "Arrow Left" },
		{ "INPUT_PHOTO_MODE_FILTER_PREV", "Arrow Left" },
		{ "INPUT_CAMERA_POSE_PREV", "Arrow Left" },
		{ "INPUT_FRONTEND_MAP_NAV_LEFT", "Arrow Left" },
		{ "INPUT_CREATOR_MENU_RIGHT", "Arrow Right" },
		{ "INPUT_DOCUMENT_PAGE_NEXT", "Arrow Right" },
		{ "INPUT_FRONTEND_RIGHT", "Arrow Right" },
		{ "INPUT_GAME_MENU_RIGHT", "Arrow Right" },
		{ "INPUT_PHOTO_MODE_FILTER_NEXT", "Arrow Right" },
		{ "INPUT_CAMERA_POSE_NEXT", "Arrow Right" },
		{ "INPUT_FRONTEND_MAP_NAV_RIGHT", "Arrow Right" },
		{ "INPUT_FRONTEND_NAV_RIGHT", "Arrow Right" },
		{ "INPUT_MINIGAME_DOMINOES_MOVE_RIGHT_ONLY", "Arrow Right" },
		{ "INPUT_PHOTO_MODE_FOCAL_LENGTH", "Arrow Up" },
		{ "INPUT_DOCUMENT_SCROLL", "Arrow Up" },
		{ "INPUT_MULTIPLAYER_LEADERBOARD_SCROLL_UD", "Arrow Up" },
		{ "INPUT_FRONTEND_SCROLL_AXIS_Y", "Arrow Up" },
		{ "INPUT_CREATOR_MENU_UP", "Arrow Up" },
		{ "INPUT_FRONTEND_UP", "Arrow Up" },
		{ "INPUT_GAME_MENU_UP", "Arrow Up" },
		{ "INPUT_TITHING_INCREASE_AMOUNT", "Arrow Up" },
		{ "INPUT_PHOTO_MODE_FILTER_INTENSITY_UP", "Arrow Up" },
		{ "INPUT_CAMERA_EXPRESSION_PREV", "Arrow Up" },
		{ "INPUT_FRONTEND_MAP_NAV_UP", "Arrow Up" },
		{ "INPUT_PHOTO_MODE_FOCAL_LENGTH_UP_ONLY", "Arrow Up" },
		{ "INPUT_DOCUMENT_SCROLL_UP_ONLY", "Arrow Up" },
		{ "INPUT_FRONTEND_NAV_UP", "Arrow Up" },
		{ "INPUT_MINIGAME_DOMINOES_MOVE_UP_ONLY", "Arrow Up" },
		{ "INPUT_SHOP_BOUNTY", "B" },
		{ "INPUT_INTERACT_HORSE_BRUSH", "B" },
		{ "INPUT_SWITCH_FIRING_MODE", "B" },
		{ "INPUT_OPEN_SATCHEL_HORSE_MENU", "B" },
		{ "INPUT_OPEN_SATCHEL_MENU", "B" },
		{ "INPUT_INSPECT_OPEN_SATCHEL", "B" },
		{ "INPUT_CREATOR_MENU_CANCEL", "Backspace" },
		{ "INPUT_FRONTEND_CANCEL", "Backspace" },
		{ "INPUT_FRONTEND_RRIGHT", "Backspace" },
		{ "INPUT_GAME_MENU_CANCEL", "Backspace" },
		{ "INPUT_QUIT", "Backspace" },
		{ "INPUT_STICKY_FEED_CANCEL", "Backspace" },
		{ "INPUT_MINIGAME_QUIT", "Backspace" },
		{ "INPUT_PHOTO_MODE_BACK", "Backspace" },
		{ "INPUT_CAMERA_BACK", "Backspace" },
		{ "INPUT_CAMERA_PUT_AWAY", "Backspace" },
		{ "INPUT_REGULAR_RADAR", "C" },
		{ "INPUT_CINEMATIC_CAM_CHANGE_SHOT", "C" },
		{ "INPUT_HORSE_LOOK_BEHIND", "C" },
		{ "INPUT_LOOK_BEHIND", "C" },
		{ "INPUT_VEH_LOOK_BEHIND", "C" },
		{ "INPUT_CREATOR_RS", "C" },
		{ "INPUT_CREATOR_SEARCH", "Capslock" },
		{ "INPUT_SECONDARY_SPECIAL_ABILITY_SECONDARY", "Capslock" },
		{ "INPUT_SPECIAL_ABILITY", "Capslock" },
		{ "INPUT_HORSE_STOP", "Control" },
		{ "INPUT_CAMP_SETUP_TENT", "Control" },
		{ "INPUT_MULTIPLAYER_DEAD_SWITCH_RESPAWN", "Control" },
		{ "INPUT_GAME_MENU_LS", "Control" },
		{ "INPUT_DUCK", "Control" },
		{ "INPUT_MELEE_GRAPPLE_MOUNT_SWITCH", "Control" },
		{ "INPUT_CREATOR_LS", "Control" },
		{ "INPUT_VEH_BOAT_BRAKE", "Control" },
		{ "INPUT_VEH_BRAKE", "Control" },
		{ "INPUT_VEH_CAR_BRAKE", "Control" },
		{ "INPUT_VEH_DRAFT_BRAKE", "Control" },
		{ "INPUT_VEH_HANDBRAKE", "Control" },
		{ "INPUT_VEH_HANDCART_BRAKE", "Control" },
		{ "INPUT_SCRIPTED_FLY_ZDOWN", "Control" },
		{ "INPUT_FRONTEND_RUP", "Control" },
		{ "INPUT_HORSE_MOVE_RIGHT_ONLY", "D" },
		{ "INPUT_VEH_BOAT_TURN_RIGHT_ONLY", "D" },
		{ "INPUT_VEH_CAR_TURN_RIGHT_ONLY", "D" },
		{ "INPUT_VEH_DRAFT_TURN_RIGHT_ONLY", "D" },
		{ "INPUT_VEH_MOVE_RIGHT_ONLY", "D" },
		{ "INPUT_MOVE_RIGHT_ONLY", "D" },
		{ "INPUT_MULTIPLAYER_SPECTATE_PLAYER_NEXT", "D" },
		{ "INPUT_MINIGAME_BLACKJACK_DOUBLE", "D" },
		{ "INPUT_MINIGAME_FFF_Y", "D" },
		{ "INPUT_PHOTO_MODE_MOVE_RIGHT_ONLY", "D" },
		{ "INPUT_CREATOR_DELETE", "Delete" },
		{ "INPUT_FRONTEND_DELETE", "Delete" },
		{ "INPUT_MINIGAME_FISHING_KEEP_FISH", "E" },
		{ "INPUT_MINIGAME_FISHING_RESET_CAST", "E" },
		{ "INPUT_PHOTO_MODE_ROTATE_RIGHT", "E" },
		{ "INPUT_MINIGAME_FFF_CYCLE_SEQUENCE_RIGHT", "E" },
		{ "INPUT_CAMERA_DOF", "E" },
		{ "INPUT_MINIGAME_ACTION_LEFT", "E" },
		{ "INPUT_MINIGAME_ACTION_RIGHT", "E" },
		{ "INPUT_MINIGAME_ACTION_DOWN", "E" },
		{ "INPUT_MINIGAME_ACTION_UP", "E" },
		{ "INPUT_FRONTEND_RB", "E" },
		{ "INPUT_MINIGAME_BUILDING_CAMERA_NEXT", "E" },
		{ "INPUT_MINIGAME_DANCE_NEXT", "E" },
		{ "INPUT_EMOTES_SLOT_NAV_NEXT", "E" },
		{ "INPUT_RADIAL_MENU_SLOT_NAV_NEXT", "E" },
		{ "INPUT_CRAFTING_EAT", "E" },
		{ "INPUT_MINIGAME_FISHING_LEAN_RIGHT", "E" },
		{ "INPUT_INTERACT_LOCKON_Y", "E" },
		{ "INPUT_INTERROGATE_KILL", "E" },
		{ "INPUT_MELEE_GRAPPLE", "E" },
		{ "INPUT_MELEE_GRAPPLE_CHOKE", "E" },
		{ "INPUT_MELEE_GRAPPLE_REVERSAL", "E" },
		{ "INPUT_SHOP_BUY", "E" },
		{ "INPUT_SURRENDER", "E" },
		{ "INPUT_CREATOR_FUNCTION", "E" },
		{ "INPUT_INTERACT_LOCKON_ROB", "E" },
		{ "INPUT_ARREST", "E" },
		{ "INPUT_BREAK_VEHICLE_LOCK", "E" },
		{ "INPUT_CONTEXT_Y", "E" },
		{ "INPUT_DYNAMIC_SCENARIO", "E" },
		{ "INPUT_ENTER", "E" },
		{ "INPUT_HITCH_ANIMAL", "E" },
		{ "INPUT_HORSE_COMMAND_FOLLOW", "E" },
		{ "INPUT_HORSE_EXIT", "E" },
		{ "INPUT_IGNITE", "E" },
		{ "INPUT_INTERACT_LEAD_ANIMAL", "E" },
		{ "INPUT_INTERACT_LOCKON_DETACH_HORSE", "E" },
		{ "INPUT_INTERACT_LOCKON_TRACK_ANIMAL", "E" },
		{ "INPUT_LOOT", "E" },
		{ "INPUT_LOOT_VEHICLE", "E" },
		{ "INPUT_LOOT2", "E" },
		{ "INPUT_MAP_POI", "E" },
		{ "INPUT_MINIGAME_FISHING_QUICK_EQUIP", "E" },
		{ "INPUT_MULTIPLAYER_DEAD_PARLEY", "E" },
		{ "INPUT_MULTIPLAYER_RACE_RESPAWN", "E" },
		{ "INPUT_REVIVE", "E" },
		{ "INPUT_SHOP_INSPECT", "E" },
		{ "INPUT_VEH_EXIT", "E" },
		{ "INPUT_GAME_MENU_TAB_RIGHT", "E" },
		{ "INPUT_FRONTEND_RDOWN", "Enter" },
		{ "INPUT_MINIGAME_BLACKJACK_BET", "Enter" },
		{ "INPUT_MINIGAME_DOMINOES_PLAY_TILE", "Enter" },
		{ "INPUT_MINIGAME_PLACE_BET", "Enter" },
		{ "INPUT_MINIGAME_POKER_BET", "Enter" },
		{ "INPUT_MINIGAME_REPLAY", "Enter" },
		{ "INPUT_SKIP_CUTSCENE", "Enter" },
		{ "INPUT_CREATOR_MENU_ACCEPT", "Enter" },
		{ "INPUT_FRONTEND_ACCEPT", "Enter" },
		{ "INPUT_GAME_MENU_ACCEPT", "Enter" },
		{ "INPUT_STICKY_FEED_ACCEPT", "Enter" },
		{ "INPUT_CREATOR_ACCEPT", "Enter" },
		{ "INPUT_FRONTEND_KEYMAPPING_CANCEL", "Esc" },
		{ "INPUT_FRONTEND_PAUSE_ALTERNATE", "Esc" },
		{ "INPUT_ANIMAL_EMOTE", "F" },
		{ "INPUT_INTERACT_NEG", "F" },
		{ "INPUT_INTERROGATE_BEAT", "F" },
		{ "INPUT_MELEE_ATTACK", "F" },
		{ "INPUT_MELEE_GRAPPLE_ATTACK", "F" },
		{ "INPUT_CREATOR_DROP", "F" },
		{ "INPUT_HORSE_MELEE", "F" },
		{ "INPUT_INTERACT_HIT_CARRIABLE", "F" },
		{ "INPUT_CARRIABLE_SUICIDE", "F" },
		{ "INPUT_CONTEXT_B", "F" },
		{ "INPUT_CUT_FREE", "F" },
		{ "INPUT_HOGTIE", "F" },
		{ "INPUT_HORSE_COMMAND_FLEE", "F" },
		{ "INPUT_MINIGAME_FISHING_RELEASE_FISH", "F" },
		{ "INPUT_MULTIPLAYER_DEAD_FEUD", "F" },
		{ "INPUT_QUICK_SELECT_PUT_AWAY_ROD", "F" },
		{ "INPUT_STOP_LEADING_ANIMAL", "F" },
		{ "INPUT_INTERACT_LOCKON_NEG", "F" },
		{ "INPUT_CAMP_BED_INSPECT", "F" },
		{ "INPUT_MINIGAME_FFF_FLOURISH_CONTINUE", "F" },
		{ "INPUT_MINIGAME_BARTENDER_POUR", "F" },
		{ "INPUT_CAMERA_ADVANCED_SWITCH_CONTROLS", "F" },
		{ "INPUT_SHOP_SPECIAL", "F" },
		{ "INPUT_MINIGAME_BLACKJACK_DECLINE", "F" },
		{ "INPUT_MINIGAME_POKER_FOLD", "F" },
		{ "INPUT_CREATOR_MENU_EXTRA_FUNCTION", "F" },
		{ "INPUT_GAME_MENU_EXTRA_OPTION", "F" },
		{ "INPUT_MINIGAME_FISHING_REEL_SPEED_DOWN", "F" },
		{ "INPUT_QUICK_SELECT_INSPECT", "F" },
		{ "INPUT_FEED_INTERACT", "F1" },
		{ "INPUT_SELECT_ITEM_WHEEL", "F4" },
		{ "INPUT_FRONTEND_PHOTO_MODE", "F6" },
		{ "INPUT_PHOTO_MODE", "F6" },
		{ "INPUT_PHOTO_MODE_PC", "F6" },
		{ "INPUT_INTERACT_OPTION1", "G" },
		{ "INPUT_INTERACT_ANIMAL", "G" },
		{ "INPUT_VEH_HORN", "G" },
		{ "INPUT_CREATOR_MENU_SELECT", "G" },
		{ "INPUT_INTERACT_WILD_ANIMAL", "G" },
		{ "INPUT_PHOTO_MODE_VIEW_PHOTOS", "G" },
		{ "INPUT_INTERACT_LOCKON_ANIMAL", "G" },
		{ "INPUT_MINIGAME_POKER_CHECK_FOLD", "G" },
		{ "INPUT_CAMERA_CONTEXT_GALLERY", "G" },
		{ "INPUT_MINIGAME_BLACKJACK_HIT", "H" },
		{ "INPUT_INTERACT_OPTION2", "H" },
		{ "INPUT_MULTIPLAYER_PREDATOR_ABILITY", "H" },
		{ "INPUT_SADDLE_TRANSFER", "H" },
		{ "INPUT_WHISTLE", "H" },
		{ "INPUT_WHISTLE_HORSEBACK", "H" },
		{ "INPUT_MINIGAME_POKER_SHOW_POSSIBLE_HANDS", "H" },
		{ "INPUT_MULTIPLAYER_SPECTATE_HIDE_HUD", "H" },
		{ "INPUT_PHOTO_MODE_TOGGLE_HUD", "H" },
		{ "INPUT_FRONTEND_SOCIAL_CLUB", "Home" },
		{ "INPUT_QUICK_USE_ITEM", "I" },
		{ "INPUT_OPEN_JOURNAL", "J" },
		{ "INPUT_PHOTO_MODE_EXPOSURE_UP", "J" },
		{ "INPUT_PHOTO_MODE_EXPOSURE_DOWN", "K" },
		{ "INPUT_PLAYER_MENU", "L" },
		{ "INPUT_PHOTO_MODE_EXPOSURE_LOCK", "L" },
		{ "INPUT_MAP", "M" },
		{ "INPUT_CURSOR_FORWARD_CLICK", "Mouse Button 1" },
		{ "INPUT_CURSOR_FORWARD_DOUBLE_CLICK", "Mouse Button 1" },
		{ "INPUT_CURSOR_FORWARD_HOLD", "Mouse Button 1" },
		{ "INPUT_CURSOR_BACKWARD_CLICK", "Mouse Button 2" },
		{ "INPUT_CURSOR_BACKWARD_DOUBLE_CLICK", "Mouse Button 2" },
		{ "INPUT_CURSOR_BACKWARD_HOLD", "Mouse Button 2" },
		{ "INPUT_CONTEXT_ACTION", "Mouse Left Click" },
		{ "INPUT_MULTIPLAYER_DEAD_RESPAWN", "Mouse Left Click" },
		{ "INPUT_VEH_ATTACK2", "Mouse Left Click" },
		{ "INPUT_VEH_BOAT_ATTACK2", "Mouse Left Click" },
		{ "INPUT_VEH_CAR_ATTACK2", "Mouse Left Click" },
		{ "INPUT_VEH_DRAFT_ATTACK2", "Mouse Left Click" },
		{ "INPUT_CREATOR_PLACE", "Mouse Left Click" },
		{ "INPUT_PHOTO_MODE_TAKE_PHOTO", "Mouse Left Click" },
		{ "INPUT_CAMERA_ADVANCED_TAKE_PHOTO", "Mouse Left Click" },
		{ "INPUT_CREATOR_GRAB", "Mouse Left Click" },
		{ "INPUT_MINIGAME_BARTENDER_RAISE_GLASS", "Mouse Left Click" },
		{ "INPUT_MINIGAME_MILKING_LEFT_ACTION", "Mouse Left Click" },
		{ "INPUT_MINIGAME_LEFT_TRIGGER", "Mouse Left Click" },
		{ "INPUT_MELEE_HORSE_ATTACK_PRIMARY", "Mouse Left Click" },
		{ "INPUT_EMOTES_FAVORITE", "Mouse Left Click" },
		{ "INPUT_ATTACK", "Mouse Left Click" },
		{ "INPUT_ATTACK2", "Mouse Left Click" },
		{ "INPUT_CONTEXT_RT", "Mouse Left Click" },
		{ "INPUT_EMOTE_ACTION", "Mouse Left Click" },
		{ "INPUT_HORSE_ATTACK", "Mouse Left Click" },
		{ "INPUT_HORSE_ATTACK2", "Mouse Left Click" },
		{ "INPUT_MINIGAME_BUILDING_HAMMER", "Mouse Left Click" },
		{ "INPUT_MINIGAME_FISHING_HOOK", "Mouse Left Click" },
		{ "INPUT_VEH_ATTACK", "Mouse Left Click" },
		{ "INPUT_VEH_BOAT_ATTACK", "Mouse Left Click" },
		{ "INPUT_VEH_CAR_ATTACK", "Mouse Left Click" },
		{ "INPUT_VEH_DRAFT_ATTACK", "Mouse Left Click" },
		{ "INPUT_VEH_PASSENGER_ATTACK", "Mouse Left Click" },
		{ "INPUT_CAMERA_TAKE_PHOTO", "Mouse Left Click" },
		{ "INPUT_INTERROGATE_QUESTION", "Mouse Left Click" },
		{ "INPUT_MINIGAME_ACTION_X", "Mouse Left Click" },
		{ "INPUT_CURSOR_ACCEPT", "Mouse Left Click" },
		{ "INPUT_CURSOR_ACCEPT_DOUBLE_CLICK", "Mouse Left Click" },
		{ "INPUT_CURSOR_ACCEPT_HOLD", "Mouse Left Click" },
		{ "INPUT_MINIGAME_FISHING_LEFT_AXIS_X", "Mouse Move X" },
		{ "INPUT_RADIAL_MENU_NAV_LR", "Mouse Move X" },
		{ "INPUT_CINEMATIC_CAM_LR", "Mouse Move X" },
		{ "INPUT_CREATOR_LOOK_LR", "Mouse Move X" },
		{ "INPUT_HORSE_GUN_LR", "Mouse Move X" },
		{ "INPUT_LOOK_LEFT_ONLY", "Mouse Move X" },
		{ "INPUT_LOOK_LR", "Mouse Move X" },
		{ "INPUT_LOOK_RIGHT_ONLY", "Mouse Move X" },
		{ "INPUT_VEH_GUN_LR", "Mouse Move X" },
		{ "INPUT_CURSOR_X", "Mouse Move X" },
		{ "INPUT_CINEMATIC_CAM_UD", "Mouse Move Y" },
		{ "INPUT_CREATOR_LOOK_UD", "Mouse Move Y" },
		{ "INPUT_CURSOR_Y", "Mouse Move Y" },
		{ "INPUT_HORSE_GUN_UD", "Mouse Move Y" },
		{ "INPUT_LOOK_DOWN_ONLY", "Mouse Move Y" },
		{ "INPUT_LOOK_UD", "Mouse Move Y" },
		{ "INPUT_LOOK_UP_ONLY", "Mouse Move Y" },
		{ "INPUT_MINIGAME_FISHING_LEFT_AXIS_Y", "Mouse Move Y" },
		{ "INPUT_RADIAL_MENU_NAV_UD", "Mouse Move Y" },
		{ "INPUT_MELEE_HORSE_ATTACK_SECONDARY", "Mouse Right Click" },
		{ "INPUT_AIM", "Mouse Right Click" },
		{ "INPUT_CONTEXT_LT", "Mouse Right Click" },
		{ "INPUT_HORSE_AIM", "Mouse Right Click" },
		{ "INPUT_INTERACT_LOCKON", "Mouse Right Click" },
		{ "INPUT_MELEE_GRAPPLE_STAND_SWITCH", "Mouse Right Click" },
		{ "INPUT_MELEE_MODIFIER", "Mouse Right Click" },
		{ "INPUT_SPECIAL_ABILITY_SECONDARY", "Mouse Right Click" },
		{ "INPUT_VEH_AIM", "Mouse Right Click" },
		{ "INPUT_VEH_BOAT_AIM", "Mouse Right Click" },
		{ "INPUT_VEH_CAR_AIM", "Mouse Right Click" },
		{ "INPUT_VEH_DRAFT_AIM", "Mouse Right Click" },
		{ "INPUT_VEH_PASSENGER_AIM", "Mouse Right Click" },
		{ "INPUT_MINIGAME_BLACKJACK_HAND_VIEW", "Mouse Right Click" },
		{ "INPUT_MINIGAME_POKER_YOUR_CARDS", "Mouse Right Click" },
		{ "INPUT_CAMERA_HANDHELD_USE", "Mouse Right Click" },
		{ "INPUT_EMOTE_TWIRL_GUN_HOLD", "Mouse Right Click" },
		{ "INPUT_MINIGAME_BARTENDER_RAISE_BOTTLE", "Mouse Right Click" },
		{ "INPUT_MINIGAME_MILKING_RIGHT_ACTION", "Mouse Right Click" },
		{ "INPUT_INSPECT_ZOOM", "Mouse Right Click" },
		{ "INPUT_MINIGAME_RIGHT_TRIGGER", "Mouse Right Click" },
		{ "INPUT_MINIGAME_FFF_ZOOM", "Mouse Right Click" },
		{ "INPUT_QUICK_SELECT_SET_FOR_SWAP", "Mouse Right Click" },
		{ "INPUT_CURSOR_CANCEL", "Mouse Right Click" },
		{ "INPUT_CURSOR_CANCEL_DOUBLE_CLICK", "Mouse Right Click" },
		{ "INPUT_CURSOR_CANCEL_HOLD", "Mouse Right Click" },
		{ "INPUT_EMOTES_MANAGE", "Mouse Scroll Click" },
		{ "INPUT_CAMERA_SELFIE", "Mouse Scroll Click" },
		{ "INPUT_CURSOR_SCROLL_CLICK", "Mouse Scroll Click" },
		{ "INPUT_CURSOR_SCROLL_DOUBLE_CLICK", "Mouse Scroll Click" },
		{ "INPUT_CURSOR_SCROLL_HOLD", "Mouse Scroll Click" },
		{ "INPUT_PHOTO_MODE_SWITCH_MODE", "Mouse Scroll Click" },
		{ "INPUT_NEXT_WEAPON", "Wheel down" },
		{ "INPUT_SELECT_NEXT_WEAPON", "Wheel down" },
		{ "INPUT_CURSOR_SCROLL_DOWN", "Wheel down" },
		{ "INPUT_GAME_MENU_SCROLL_BACKWARD", "Wheel down" },
		{ "INPUT_RADIAL_MENU_SLOT_NAV_PREV_ALTERNATE", "Wheel down" },
		{ "INPUT_FRONTEND_RIGHT_AXIS_Y", "Wheel up" },
		{ "INPUT_MINIGAME_FISHING_REEL_SPEED_AXIS", "Wheel up" },
		{ "INPUT_IRON_SIGHT", "Wheel up" },
		{ "INPUT_TOGGLE_WEAPON_SCOPE", "Wheel up" },
		{ "INPUT_ACCURATE_AIM", "Wheel up" },
		{ "INPUT_PREV_WEAPON", "Wheel up" },
		{ "INPUT_SELECT_PREV_WEAPON", "Wheel up" },
		{ "INPUT_CURSOR_SCROLL_UP", "Wheel up" },
		{ "INPUT_GAME_MENU_SCROLL_FORWARD", "Wheel up" },
		{ "INPUT_RADIAL_MENU_SLOT_NAV_NEXT_ALTERNATE", "Wheel up" },
		{ "INPUT_PUSH_TO_TALK", "N" },
		{ "INPUT_GAME_MENU_RIGHT_STICK_LEFT", "Numpad 4" },
		{ "INPUT_GAME_MENU_RIGHT_AXIS_X", "Numpad 4" },
		{ "INPUT_GAME_MENU_RIGHT_STICK_DOWN", "Numpad 5" },
		{ "INPUT_GAME_MENU_RIGHT_AXIS_Y", "Numpad 5" },
		{ "INPUT_GAME_MENU_RIGHT_STICK_RIGHT", "Numpad 6" },
		{ "INPUT_GAME_MENU_RIGHT_STICK_UP", "Numpad 8" },
		{ "INPUT_VEH_HEADLIGHT", "O" },
		{ "INPUT_MULTIPLAYER_SPECTATE_PLAYER_OPTIONS", "O" },
		{ "INPUT_FRONTEND_PAUSE", "P" },
		{ "INPUT_FRONTEND_LT", "Page Down" },
		{ "INPUT_CREATOR_ZOOM_OUT", "Page Down" },
		{ "INPUT_PHOTO_MODE_DOF_DOWN_ONLY", "Page Down" },
		{ "INPUT_CREATOR_RT", "Page Down" },
		{ "INPUT_PHOTO_MODE_DOF", "Page Down" },
		{ "INPUT_CREATOR_LT", "Page Up" },
		{ "INPUT_PHOTO_MODE_DOF_UP_ONLY", "Page Up" },
		{ "INPUT_FRONTEND_RT", "Page Up" },
		{ "INPUT_CREATOR_ZOOM_IN", "Page Up" },
		{ "INPUT_GAME_MENU_TAB_LEFT", "Page Up" },
		{ "INPUT_MINIGAME_FFF_CYCLE_SEQUENCE_LEFT", "Q" },
		{ "INPUT_PHOTO_MODE_ROTATE_LEFT", "Q" },
		{ "INPUT_FRONTEND_LB", "Q" },
		{ "INPUT_MINIGAME_BUILDING_CAMERA_PREV", "Q" },
		{ "INPUT_MINIGAME_DANCE_PREV", "Q" },
		{ "INPUT_CREATOR_ROTATE_LEFT", "Q" },
		{ "INPUT_RADIAL_MENU_SLOT_NAV_PREV", "Q" },
		{ "INPUT_MINIGAME_FISHING_LEAN_LEFT", "Q" },
		{ "INPUT_SPECIAL_ABILITY_ACTION", "Q" },
		{ "INPUT_PROMPT_PAGE_NEXT", "Q" },
		{ "INPUT_COVER", "Q" },
		{ "INPUT_DIVE", "Q" },
		{ "INPUT_INTERACT_LOCKON_STUDY_BINOCULARS", "Q" },
		{ "INPUT_INTERACT_LOCKON_TARGET_INFO", "Q" },
		{ "INPUT_MULTIPLAYER_DEAD_INFORM_LAW", "Q" },
		{ "INPUT_MINIGAME_BARTENDER_SERVE", "R" },
		{ "INPUT_RELOAD", "R" },
		{ "INPUT_SHOP_SELL", "R" },
		{ "INPUT_INTERACT_HORSE_FEED", "R" },
		{ "INPUT_MINIGAME_FFF_FLOURISH_END", "R" },
		{ "INPUT_SELECT_NEXT_WHEEL", "R" },
		{ "INPUT_CREATOR_ROTATE_RIGHT", "R" },
		{ "INPUT_PHOTO_MODE_RESET", "R" },
		{ "INPUT_INTERACT_POS", "R" },
		{ "INPUT_INTERROGATE_RELEASE", "R" },
		{ "INPUT_MELEE_BLOCK", "R" },
		{ "INPUT_MELEE_GRAPPLE_BREAKOUT", "R" },
		{ "INPUT_BREAK_DOOR_LOCK", "R" },
		{ "INPUT_CARRIABLE_BREAK_FREE", "R" },
		{ "INPUT_CONTEXT_X", "R" },
		{ "INPUT_DROP", "R" },
		{ "INPUT_HORSE_COMMAND_STAY", "R" },
		{ "INPUT_INTERACT_LOCKON_CALL_ANIMAL", "R" },
		{ "INPUT_LOOT_ALIVE_COMPONENT", "R" },
		{ "INPUT_LOOT3", "R" },
		{ "INPUT_MERCY_KILL", "R" },
		{ "INPUT_MULTIPLAYER_DEAD_DUEL", "R" },
		{ "INPUT_MULTIPLAYER_DEAD_PRESS_CHARGES", "R" },
		{ "INPUT_PICKUP_CARRIABLE", "R" },
		{ "INPUT_PICKUP_CARRIABLE_FROM_PARENT", "R" },
		{ "INPUT_PICKUP_CARRIABLE2", "R" },
		{ "INPUT_PLACE_CARRIABLE_ONTO_PARENT", "R" },
		{ "INPUT_INTERACT_LOCKON_POS", "R" },
		{ "INPUT_MINIGAME_FISHING_REEL_SPEED_UP", "R" },
		{ "INPUT_STICKY_FEED_Y", "Right Shift" },
		{ "INPUT_MINIGAME_FFF_B", "S" },
		{ "INPUT_HORSE_MOVE_DOWN_ONLY", "S" },
		{ "INPUT_VEH_MOVE_DOWN_ONLY", "S" },
		{ "INPUT_MOVE_DOWN_ONLY", "S" },
		{ "INPUT_MINIGAME_BLACKJACK_STAND", "S" },
		{ "INPUT_VEH_DRAFT_MOVE_DOWN_ONLY", "S" },
		{ "INPUT_PHOTO_MODE_MOVE_DOWN_ONLY", "S" },
		{ "INPUT_FRONTEND_AXIS_Y", "S" },
		{ "INPUT_HORSE_MOVE_UD", "S" },
		{ "INPUT_VEH_DRAFT_MOVE_UD", "S" },
		{ "INPUT_VEH_MOVE_UD", "S" },
		{ "INPUT_CREATOR_MOVE_UD", "S" },
		{ "INPUT_GAME_MENU_LEFT_AXIS_Y", "S" },
		{ "INPUT_INSPECT_UD", "S" },
		{ "INPUT_MOVE_UD", "S" },
		{ "INPUT_SCRIPTED_FLY_UD", "S" },
		{ "INPUT_PHOTO_MODE_MOVE_UD", "S" },
		{ "INPUT_MINIGAME_FISHING_RIGHT_AXIS_Y", "S" },
		{ "INPUT_MINIGAME_FISHING_MANUAL_REEL_OUT_MODIFER", "Shift" },
		{ "INPUT_HORSE_SPRINT", "Shift" },
		{ "INPUT_VEH_ACCELERATE", "Shift" },
		{ "INPUT_VEH_BOAT_ACCELERATE", "Shift" },
		{ "INPUT_VEH_CAR_ACCELERATE", "Shift" },
		{ "INPUT_VEH_DRAFT_ACCELERATE", "Shift" },
		{ "INPUT_VEH_HANDCART_ACCELERATE", "Shift" },
		{ "INPUT_SPRINT", "Shift" },
		{ "INPUT_SHOP_CHANGE_CURRENCY", "Shift" },
		{ "INPUT_SCRIPTED_FLY_ZUP", "Shift" },
		{ "INPUT_VEH_FLY_THROTTLE_UP", "Shift" },
		{ "INPUT_FRONTEND_Y", "Shift" },
		{ "INPUT_INTERACT_LOCKON_A", "Space" },
		{ "INPUT_CONTEXT_A", "Space" },
		{ "INPUT_MULTIPLAYER_DEAD_LEADER_FEUD", "Space" },
		{ "INPUT_MINIGAME_BLACKJACK_TABLE_VIEW", "Space" },
		{ "INPUT_MINIGAME_DOMINOES_VIEW_MOVES", "Space" },
		{ "INPUT_MINIGAME_POKER_COMMUNITY_CARDS", "Space" },
		{ "INPUT_CREATOR_MENU_FUNCTION", "Space" },
		{ "INPUT_FRONTEND_RLEFT", "Space" },
		{ "INPUT_FRONTEND_X", "Space" },
		{ "INPUT_GAME_MENU_OPTION", "Space" },
		{ "INPUT_STICKY_FEED_X", "Space" },
		{ "INPUT_MINIGAME_FFF_PRACTICE", "Space" },
		{ "INPUT_MINIGAME_FISHING_MANUAL_REEL_IN", "Space" },
		{ "INPUT_HORSE_COLLECT", "Space" },
		{ "INPUT_HORSE_JUMP", "Space" },
		{ "INPUT_ANIMAL_PLAY_DEAD", "Space" },
		{ "INPUT_COVER_TRANSITION", "Space" },
		{ "INPUT_HORSE_COVER_TRANSITION", "Space" },
		{ "INPUT_JUMP", "Space" },
		{ "INPUT_VEH_TRAVERSAL", "Space" },
		{ "INPUT_QUICK_SHORTCUT_ABILITIES_MENU", "Space" },
		{ "INPUT_TOGGLE_HOLSTER", "Tab" },
		{ "INPUT_TWIRL_PISTOL", "Tab" },
		{ "INPUT_MINIGAME_CRACKPOT_BOAT_SHOW_CONTROLS", "Tab" },
		{ "INPUT_OPEN_WHEEL_MENU", "Tab" },
		{ "INPUT_PICKUP", "Tab" },
		{ "INPUT_QUICK_EQUIP_ITEM", "Tab" },
		{ "INPUT_MINIGAME_BLACKJACK_SPLIT", "Tab" },
		{ "INPUT_MINIGAME_DOMINOES_SKIP_DEAL", "Tab" },
		{ "INPUT_MINIGAME_FFF_SKIP_TURN", "Tab" },
		{ "INPUT_MINIGAME_POKER_SKIP", "Tab" },
		{ "INPUT_EMOTE_GROUP_LINK", "Tab" },
		{ "INPUT_EMOTE_GROUP_LINK_HORSE", "Tab" },
		{ "INPUT_OPEN_EMOTE_WHEEL", "Tab" },
		{ "INPUT_OPEN_EMOTE_WHEEL_HORSE", "Tab" },
		{ "INPUT_GAME_MENU_RS", "Tab" },
		{ "INPUT_FRONTEND_SELECT", "Tab" },
		{ "INPUT_CREATOR_MENU_TOGGLE", "Tab" },
		{ "INPUT_AIM_IN_AIR", "U" },
		{ "INPUT_DISABLE_RADAR", "V" },
		{ "INPUT_MINIGAME_DOMINOES_VIEW_DOMINOES", "V" },
		{ "INPUT_CINEMATIC_CAM", "V" },
		{ "INPUT_FOCUS_CAM", "V" },
		{ "INPUT_NEXT_CAMERA", "V" },
		{ "INPUT_CREATOR_SWITCH_CAM", "V" },
		{ "INPUT_PHOTO_MODE_CHANGE_CAMERA", "V" },
		{ "INPUT_CREATOR_MENU_RAISE", "V" },
		{ "INPUT_MINIGAME_FFF_A", "W" },
		{ "INPUT_HORSE_MOVE_UP_ONLY", "W" },
		{ "INPUT_VEH_MOVE_UP_ONLY", "W" },
		{ "INPUT_MOVE_UP_ONLY", "W" },
		{ "INPUT_VEH_DRAFT_MOVE_UP_ONLY", "W" },
		{ "INPUT_PHOTO_MODE_MOVE_UP_ONLY", "W" },
		{ "INPUT_PHOTO_MODE_LENSE_NEXT", "X" },
		{ "INPUT_SWITCH_SHOULDER", "X" },
		{ "INPUT_QUICK_SELECT_SECONDARY_NAV_NEXT", "X" },
		{ "INPUT_FRONTEND_RS", "X" },
		{ "INPUT_GAME_MENU_TAB_RIGHT_SECONDARY", "X" },
		{ "INPUT_EXPAND_RADAR", "X" },
		{ "INPUT_QUICK_SELECT_SECONDARY_NAV_PREV", "Z" },
		{ "INPUT_PHOTO_MODE_LENSE_PREV", "Z" },
		{ "INPUT_FRONTEND_LS", "Z" },
		{ "INPUT_GAME_MENU_TAB_LEFT_SECONDARY", "Z" },
		{ "INPUT_WEAPON_INSPECT_ZOOM", "Z" },
		{ "INPUT_VEH_DRAFT_SWITCH_DRIVERS", "Z" },
		{ "INPUT_VEH_SHUFFLE", "Z" },
		{ "INPUT_SIMPLE_RADAR", "Z" },
		{ "INPUT_CELLPHONE_CAMERA_DOF", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_CAMERA_EXPRESSION", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_CAMERA_FOCUS_LOCK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_CAMERA_GRID", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_CAMERA_SELFIE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_CANCEL", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_DOWN", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_EXTRA_OPTION", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_LEFT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_OPTION", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_RIGHT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_SCROLL_BACKWARD", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_SCROLL_FORWARD", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_SELECT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CELLPHONE_UP", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CHARACTER_WHEEL", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CINEMATIC_CAM_HOLD", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CINEMATIC_CAM_LEFT_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_CINEMATIC_CAM_RIGHT_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_ENTER_CHEAT_CODE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_FRONTEND_ENDSCREEN_ACCEPT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_FRONTEND_ENDSCREEN_EXPAND", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_HORSE_SPECIAL", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_INTERACTION_MENU", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_MINIGAME_CRAPS_ACCEPT_DICE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_MINIGAME_CRAPS_SKIP", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_MINIGAME_CRAPS_THROW_DICE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_MINIGAME_POKER_CHEAT_LR", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_MULTIPLAYER_INFO_PLAYERS", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_PHONE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_PHOTO_MODE_FILTER_INTENSITY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_REPLAY_ADVANCE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_DRIVE_LOOK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_DRIVE_LOOK2", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ATTACK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ATTACK2", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ATTACK_CAMERA", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_DUCK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_MOUSE_CONTROL_OVERRIDE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_PITCH_DOWN_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_PITCH_UD", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_PITCH_UP_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ROLL_LEFT_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ROLL_LR", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_ROLL_RIGHT_ONLY", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_SELECT_NEXT_WEAPON", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_SELECT_PREV_WEAPON", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_SELECT_TARGET_LEFT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_SELECT_TARGET_RIGHT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_THROTTLE_DOWN", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_UNDERCARRIAGE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_VERTICAL_FLIGHT_MODE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_YAW_LEFT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_FLY_YAW_RIGHT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_GRAPPLING_HOOK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_MOUSE_CONTROL_OVERRIDE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_NEXT_RADIO", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_NEXT_RADIO_TRACK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PREV_RADIO", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PREV_RADIO_TRACK", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PUSHBIKE_FRONT_BRAKE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PUSHBIKE_PEDAL", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PUSHBIKE_REAR_BRAKE", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_PUSHBIKE_SPRINT", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_ROOF", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_SELECT_PREV_WEAPON", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_SPECIAL", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_SPECIAL_ABILITY_FRANKLIN", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_SUB_PITCH_UD", ":no entry: UNUSED INPUT, NO MAPPING" },
		{ "INPUT_VEH_SUB_TURN_LR", ":no entry: UNUSED INPUT, NO MAPPING" }
	};

	public static bool HubLegacyText = false;

	public static bool LockPlacement = true;

	public static bool PlaceNeedsPage = true;

	public static Func<int> LockTarget;

	private int _lockState = -1;

	private bool IsLegacyStyle => false;

	public int LostMs => Math.Max(1000, CheckMs * 2);

	public Place Current => _place;

	public bool AnyShown => _items.Count > 0;

	private bool LockedOnAnchor()
	{
		if (_anchor == 0 || LockTarget == null)
		{
			return false;
		}
		int num = 0;
		try
		{
			num = LockTarget();
		}
		catch
		{
		}
		if (num != 0)
		{
			return num == _anchor;
		}
		return false;
	}

	public PromptDraw(string mod)
	{
		_mod = mod;
	}

	private static Dictionary<uint, int> Reg()
	{
		if (_reg != null)
		{
			return _reg;
		}
		try
		{
			lock (typeof(AppDomain))
			{
				Dictionary<uint, int> dictionary = AppDomain.CurrentDomain.GetData("KATHETO.PromptCtrls.v1") as Dictionary<uint, int>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<uint, int>();
					AppDomain.CurrentDomain.SetData("KATHETO.PromptCtrls.v1", dictionary);
				}
				_reg = dictionary;
			}
		}
		catch
		{
			_reg = new Dictionary<uint, int>();
		}
		return _reg;
	}

	private static void Mark(uint ctrl)
	{
		if (ctrl == 0)
		{
			return;
		}
		Dictionary<uint, int> dictionary = Reg();
		lock (dictionary)
		{
			dictionary[ctrl] = Environment.TickCount;
		}
	}

	public static void MarkCtrl(uint ctrl)
	{
		Mark(ctrl);
	}

	public static void UnmarkCtrl(uint ctrl)
	{
		Unmark(ctrl);
	}

	public bool UsesCtrl(uint ctrl)
	{
		foreach (Item value in _items.Values)
		{
			if (value.Ctrl == ctrl)
			{
				return true;
			}
		}
		return false;
	}

	private static void Unmark(uint ctrl)
	{
		if (ctrl == 0)
		{
			return;
		}
		Dictionary<uint, int> dictionary = Reg();
		lock (dictionary)
		{
			dictionary.Remove(ctrl);
		}
	}

	public static bool MustBlock(uint ctrl)
	{
		if (_mustBlock == null)
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			string[] mustBlockNames = MustBlockNames;
			foreach (string s in mustBlockNames)
			{
				hashSet.Add(Joaat(s));
			}
			_mustBlock = hashSet;
		}
		return _mustBlock.Contains(ctrl);
	}

	private void PublishBodyStack(int now, int ped, string title)
	{
		try
		{
			Dictionary<string, object> dictionary = AppDomain.CurrentDomain.GetData("KATHETO.BodyStack.v1") as Dictionary<string, object>;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				AppDomain.CurrentDomain.SetData("KATHETO.BodyStack.v1", dictionary);
			}
			lock (dictionary)
			{
				dictionary["ped"] = ped;
				dictionary["group"] = ((_place == Place.TargetGroup) ? TargetGroup(_anchor) : ((_place == Place.Shared) ? 4931924 : 0));
				dictionary["place"] = (int)_place;
				dictionary["title"] = title ?? "";
				dictionary["tick"] = now;
			}
		}
		catch
		{
		}
	}

	public static bool InUse(uint ctrl)
	{
		if (ctrl == Joaat("INPUT_PICKUP_CARRIABLE") || ctrl == Joaat("INPUT_PICKUP_CARRIABLE2") || ctrl == Joaat("INPUT_PICKUP_CARRIABLE_FROM_PARENT") || ctrl == Joaat("INPUT_RELOAD"))
		{
			return true;
		}
		if (ctrl == 0 || MustBlock(ctrl))
		{
			return false;
		}
		Dictionary<uint, int> dictionary = Reg();
		lock (dictionary)
		{
			int value;
			bool flag = dictionary.TryGetValue(ctrl, out value) && Environment.TickCount - value < 400;
			if (flag && _guardLogged.Add(ctrl))
			{
				Log.Info("prompt guard: " + KeyOf(ctrl) + " (0x" + ctrl.ToString("X8") + ") left enabled while its circle is up (disabling it hides the circle)");
			}
			return flag;
		}
	}

	public static Place Parse(string s)
	{
		string text = (s ?? "").Trim().ToLowerInvariant();
		if (!(text == "target"))
		{
			_ = text == "shared";
			return Place.Standalone;
		}
		return Place.TargetGroup;
	}

	public void Show(int handle, string text, uint ctrl, bool hold = false)
	{
		KatKeys.OnText(handle, text);
		if (handle == 0)
		{
			return;
		}
		if (!IsLegacyStyle)
		{
			Mark(ctrl);
		}
		if (_items.TryGetValue(handle, out var value))
		{
			value.Text = text;
			value.Ctrl = ctrl;
			value.Hold = hold;
			return;
		}
		_items[handle] = new Item
		{
			Text = text,
			Ctrl = ctrl,
			Hold = hold,
			Order = _order++,
			Since = _lastNow,
			Done = false
		};
		if (_episode && _place != 0)
		{
			Join(handle, GroupFor(_place));
		}
	}

	public void Text(int handle, string text)
	{
		KatKeys.OnText(handle, text);
		if (_items.TryGetValue(handle, out var value))
		{
			value.Text = text;
		}
	}

	public void Hide(int handle)
	{
		if (handle == 0)
		{
			return;
		}
		if (_items.TryGetValue(handle, out var value))
		{
			bool flag = false;
			foreach (KeyValuePair<int, Item> item in _items)
			{
				if (item.Key != handle && item.Value.Ctrl == value.Ctrl)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				Unmark(value.Ctrl);
			}
		}
		_items.Remove(handle);
		Leave(handle);
	}

	public void Forget(int handle)
	{
		_items.Remove(handle);
		_joined.Remove(handle);
	}

	public void Frame(int now, int anchorPed, string title)
	{
		_lastNow = now;
		if (_items.Count == 0)
		{
			if (_episode)
			{
				_episode = false;
				_allFailed = false;
				LegacyOn = false;
				_legacyLogged = false;
				_partialLogged = false;
			}
			return;
		}
		if (!IsLegacyStyle)
		{
			foreach (Item value in _items.Values)
			{
				Mark(value.Ctrl);
			}
		}
		string text = (Style ?? "auto").Trim().ToLowerInvariant();
		if (text == "legacy")
		{
			text = "auto";
		}
		if (!_episode)
		{
			_episode = true;
			_lockState = -1;
			_anchor = anchorPed;
			_ctx = Context(anchorPed);
			_place = Start();
			_allFailed = false;
			LegacyOn = false;
			_legacyLogged = false;
			_episodeStart = now;
			Restart(now);
			Apply();
			Log.Dbg(_mod + " prompts: placing " + _items.Count + " circle(s) as " + _place.ToString() + " (situation " + _ctx + ")");
		}
		else if (anchorPed != _anchor)
		{
			_anchor = anchorPed;
		}
		if (LockPlacement && _anchor != 0 && text == "auto")
		{
			int num = (LockedOnAnchor() ? 1 : 0);
			if (num != _lockState)
			{
				bool flag = _lockState == -1;
				_lockState = num;
				Place place = ((num == 1 && TargetGroup(_anchor) != 0) ? Place.TargetGroup : Place.Standalone);
				if (place != _place)
				{
					if (!flag)
					{
						Log.Dbg(_mod + " prompts: lock-on " + ((num == 1) ? "on" : "off") + " - moving to " + place);
					}
					_place = place;
					_allFailed = false;
					_episodeStart = now;
					Restart(now);
					Apply();
				}
			}
		}
		if (_place == Place.TargetGroup)
		{
			if (TargetGroup(_anchor) != 0)
			{
				Apply();
			}
			else if (_anchor == 0)
			{
				Log.Dbg(_mod + " prompts: no target, staying standalone");
				_place = Place.Standalone;
				Restart(now);
				Apply();
			}
			else
			{
				Apply();
			}
		}
		if (anchorPed == 0)
		{
			if (_place != 0)
			{
				_place = Place.Standalone;
				Restart(now);
				Apply();
			}
		}
		else if (_place == Place.Shared)
		{
			Ambient(anchorPed, 4931924, string.IsNullOrEmpty(title) ? " " : title);
		}
		PublishBodyStack(now, anchorPed, title);
		Check(now);
		if (!(text == "auto"))
		{
			return;
		}
		if (!AllowLegacy)
		{
			if (LegacyOn)
			{
				LegacyOn = false;
				Log.Info(_mod + " FALLBACK space-menu text off (PromptLegacyText=false, native only)");
			}
			return;
		}
		bool flag2 = false;
		foreach (Item value2 in _items.Values)
		{
			if (value2.Ok)
			{
				flag2 = true;
			}
		}
		bool flag3 = !flag2 && (now - _episodeStart >= CheckMs || _allFailed);
		if (flag3 && _anchor != 0)
		{
			int num2 = TargetGroup(_anchor);
			if (num2 != 0 && GroupPage(num2) >= 0)
			{
				flag3 = false;
			}
		}
		if (flag3 != LegacyOn)
		{
			LegacyOn = flag3;
			if (flag3 && !_legacyLogged)
			{
				_legacyLogged = true;
				Log.Info(_mod + " FALLBACK legacy text ON: no native circle confirmed within " + CheckMs + " ms (" + _place.ToString() + ", situation " + _ctx + ")");
			}
			else if (!flag3)
			{
				Log.Info(_mod + " FALLBACK legacy text OFF: native circle confirmed drawn (" + _place.ToString() + ")");
			}
		}
		if (LegacyOn)
		{
			DrawLegacy();
			return;
		}
		int num3 = 0;
		foreach (Item value3 in _items.Values)
		{
			if (value3.Done && !value3.Ok && value3.LostSince == 0)
			{
				num3++;
			}
		}
		if (num3 > 0)
		{
			if (!_partialLogged)
			{
				_partialLogged = true;
				Log.Info(_mod + " FALLBACK legacy text for " + num3 + " circle(s) that did not draw (others are native)");
			}
			DrawLegacy(onlyFailed: true);
		}
	}

	private void DrawLegacy(bool onlyFailed = false)
	{
		if (!HubLegacyText)
		{
			LegacyOn = false;
			return;
		}
		try
		{
			_sorted.Clear();
			foreach (Item value in _items.Values)
			{
				if (!onlyFailed || (value.Done && !value.Ok))
				{
					_sorted.Add(value);
				}
			}
			_sorted.Sort((Item a, Item b) => a.Order.CompareTo(b.Order));
			int[] array = SharedStack();
			int num = 0;
			num = GameTime();
			int num2;
			lock (array)
			{
				if (array[0] != num)
				{
					array[0] = num;
					array[1] = 0;
				}
				num2 = array[1];
			}
			int num3 = 0;
			for (int num4 = _sorted.Count - 1; num4 >= 0; num4--)
			{
				Item item = _sorted[num4];
				int num5 = 0;
				foreach (KeyValuePair<int, Item> item2 in _items)
				{
					if (item2.Value == item)
					{
						num5 = item2.Key;
						break;
					}
				}
				bool flag = num5 == 0 || IsEnabled(num5);
				string text = KeyOf(item.Ctrl);
				string caption = (item.Hold ? "Hold " : "") + text + ": " + item.Text;
				while (_lines.Count <= num3)
				{
					_lines.Add(new TextElement(caption, new PointF(0f, 0f), 0.42f, Color.White, Alignment.Center, shadow: true, outline: true));
				}
				TextElement textElement = _lines[num3];
				num3++;
				textElement.Caption = caption;
				textElement.Color = (flag ? Color.White : Color.FromArgb(255, 150, 150, 150));
				textElement.Position = new PointF(960f, 907.2f - 30f * (float)num2);
				Gfx.Begin();
				textElement.Draw();
				num2++;
				if (num2 >= 12)
				{
					break;
				}
			}
			lock (array)
			{
				if (array[0] == num && num2 > array[1])
				{
					array[1] = num2;
				}
			}
		}
		catch (Exception ex)
		{
			if (!_drawErrLogged)
			{
				_drawErrLogged = true;
				Log.Info(_mod + " legacy text draw failed: " + ex.GetType().Name + " " + ex.Message);
			}
		}
	}

	private static int GameTime()
	{
		try
		{
			return Game.GameTime;
		}
		catch
		{
			return Environment.TickCount;
		}
	}

	public void DrawSingle(string caption, bool enabled, float progress)
	{
		if (!HubLegacyText)
		{
			LegacyOn = false;
			return;
		}
		try
		{
			int[] array = SharedStack();
			int num = GameTime();
			int num2;
			lock (array)
			{
				if (array[0] != num)
				{
					array[0] = num;
					array[1] = 0;
				}
				num2 = array[1];
			}
			if (_single == null)
			{
				_single = new TextElement(caption, new PointF(0f, 0f), 0.42f, Color.White, Alignment.Center, shadow: true, outline: true);
			}
			string text = ((progress > 0.01f) ? ("\n" + new string('|', (int)(progress * 20f)).PadRight(20, '.')) : "");
			_single.Caption = caption + text;
			_single.Color = (enabled ? Color.White : Color.FromArgb(255, 150, 150, 150));
			_single.Position = new PointF(960f, 907.2f - 30f * (float)num2 - ((text.Length > 0) ? 30f : 0f));
			Gfx.Begin();
			_single.Draw();
			num2 += ((text.Length <= 0) ? 1 : 2);
			lock (array)
			{
				if (array[0] == num && num2 > array[1])
				{
					array[1] = num2;
				}
			}
		}
		catch (Exception ex)
		{
			if (!_drawErrLogged)
			{
				_drawErrLogged = true;
				Log.Info(_mod + " single line draw failed: " + ex.GetType().Name + " " + ex.Message);
			}
		}
	}

	private static int[] SharedStack()
	{
		if (_stack != null)
		{
			return _stack;
		}
		try
		{
			lock (typeof(AppDomain))
			{
				int[] array = AppDomain.CurrentDomain.GetData("KATHETO.LegacyStack.v1") as int[];
				if (array == null)
				{
					array = new int[2] { -2147483648, 0 };
					AppDomain.CurrentDomain.SetData("KATHETO.LegacyStack.v1", array);
				}
				_stack = array;
			}
		}
		catch
		{
			_stack = new int[2] { -2147483648, 0 };
		}
		return _stack;
	}

	public static string KeyOf(uint ctrl)
	{
		if (_keyNames == null)
		{
			Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
			foreach (KeyValuePair<string, string> item in KeyTable)
			{
				uint key = Joaat(item.Key);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = item.Value;
				}
			}
			_keyNames = dictionary;
		}
		if (!_keyNames.TryGetValue(ctrl, out var value))
		{
			return "Key";
		}
		return value;
	}

	public static uint Joaat(string s)
	{
		uint num = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant());
		foreach (byte b in bytes)
		{
			num += b;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	private void Check(int now)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		_tmp.Clear();
		_tmp.AddRange(_items.Keys);
		foreach (int item2 in _tmp)
		{
			Item item = _items[item2];
			if (!KatKeys.MayFire(item2))
			{
				item.LostSince = 0;
				continue;
			}
			if (item.Ok)
			{
				if (IsActive(item2) || !IsEnabled(item2))
				{
					item.LostSince = 0;
				}
				else if (item.LostSince == 0)
				{
					item.LostSince = now;
				}
				else if (now - item.LostSince >= LostMs)
				{
					Log.Info(_mod + " DRAW LOST '" + item.Text + "' handle=" + item2 + " via " + _place.ToString() + ": not active for " + (now - item.LostSince) + " ms");
					item.Ok = false;
					item.Done = false;
					item.LostSince = 0;
					item.Since = now - CheckMs;
					_episodeStart = now - CheckMs;
					_learned.Remove(_ctx);
				}
			}
			if (item.Ok)
			{
				flag = true;
			}
			if (item.Done)
			{
				continue;
			}
			bool num = IsActive(item2);
			int num2 = now - item.Since;
			if (num)
			{
				item.Done = true;
				item.Ok = true;
				flag = true;
				LastResult = "ACTIVE";
				Log.Info(_mod + " ACTIVE (UIPROMPT_IS_ACTIVE=true, not proof it is on screen) '" + item.Text + "' handle=" + item2 + " via " + _place.ToString() + " after " + Math.Max(0, num2) + " ms");
				continue;
			}
			bool flag4 = IsEnabled(item2);
			if (num2 < CheckMs)
			{
				if (flag4)
				{
					flag2 = true;
				}
				continue;
			}
			item.Done = true;
			LastResult = "DRAW FAIL";
			Log.Info(_mod + " DRAW FAIL '" + item.Text + "' handle=" + item2 + " via " + _place.ToString() + " after " + num2 + " ms: " + Reason(item2, item, flag4));
			if (flag4)
			{
				flag3 = true;
			}
		}
		if (flag)
		{
			if (!_learned.TryGetValue(_ctx, out var value) || value != _place)
			{
				_learned[_ctx] = _place;
				Log.Dbg(_mod + " prompts: " + _place.ToString() + " works for situation " + _ctx + ", remembered");
			}
		}
		else if (!flag2 && flag3 && !_allFailed && !(Mode != "auto"))
		{
			Place place = Next(_place);
			if (place == _place)
			{
				_allFailed = true;
				Log.Info(_mod + " DRAW FAIL all placements (standalone, lock-on group, shared group) for situation " + _ctx + "; the keys still work by holding them");
				return;
			}
			Log.Info(_mod + " prompts: " + _place.ToString() + " did not draw, trying " + place);
			_place = place;
			Restart(now);
			Apply();
		}
	}

	private string Reason(int h, Item it, bool enabled)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = Valid(h);
		if (!flag)
		{
			stringBuilder.Append("prompt handle invalid (deleted/never registered); ");
		}
		if (!enabled)
		{
			stringBuilder.Append("prompt disabled (greyed circles may not report active); ");
		}
		int value;
		int num = (_joined.TryGetValue(h, out value) ? value : 0);
		if (num != 0)
		{
			stringBuilder.Append("group " + num + " page=" + GroupPage(num) + "; ");
		}
		bool flag2 = false;
		try
		{
			flag2 = it.Ctrl != 0 && Function.Call<bool>(2009046912299164313uL, new InputArgument[1] { it.Ctrl });
		}
		catch
		{
		}
		if (flag2)
		{
			stringBuilder.Append("another visible prompt already uses this key; ");
		}
		if (_anchor != 0)
		{
			int num2 = TargetGroup(_anchor);
			int num3 = ((num2 != 0) ? GroupPage(num2) : (-1));
			stringBuilder.Append("ped " + _anchor + " lock-on group " + num2 + " page=" + num3 + ((num3 >= 0) ? " (game is showing his group, it owns the active slot); " : "; "));
		}
		if (_place == Place.Standalone)
		{
			stringBuilder.Append("standalone prompt not drawn by the game this situation (" + _ctx + ")");
		}
		else if (_place == Place.Shared)
		{
			stringBuilder.Append("shared group activated this frame but another active group won");
		}
		else
		{
			stringBuilder.Append("lock-on group joined but not drawn");
		}
		string text = "";
		try
		{
			text = " | key holders: " + KatKeys.Holders(it.Ctrl);
		}
		catch
		{
		}
		return "valid=" + flag + " enabled=" + enabled + " - " + stringBuilder?.ToString() + text;
	}

	private Place Start()
	{
		Place value;
		if (Mode != "auto")
		{
			value = Parse(Mode);
		}
		else if (!_learned.TryGetValue(_ctx, out value))
		{
			value = Place.Standalone;
		}
		if (_anchor != 0)
		{
			int num = TargetGroup(_anchor);
			if (num != 0 && (value == Place.Shared || value == Place.Standalone) && (!PlaceNeedsPage || GroupPage(num) >= 0))
			{
				value = Place.TargetGroup;
			}
			else if (PlaceNeedsPage && value == Place.TargetGroup && (num == 0 || GroupPage(num) < 0))
			{
				value = Place.Standalone;
			}
		}
		return value;
	}

	private Place Next(Place p)
	{
		switch (p)
		{
		case Place.Standalone:
		{
			if (_anchor == 0)
			{
				return Place.Standalone;
			}
			int num2 = TargetGroup(_anchor);
			if (PlaceNeedsPage)
			{
				if (num2 == 0 || GroupPage(num2) < 0)
				{
					return Place.Standalone;
				}
				return Place.TargetGroup;
			}
			if (num2 != 0)
			{
				return Place.TargetGroup;
			}
			return Place.Standalone;
		}
		case Place.TargetGroup:
		{
			int num = TargetGroup(_anchor);
			if (PlaceNeedsPage)
			{
				if (num == 0 || GroupPage(num) < 0)
				{
					return Place.Standalone;
				}
				return Place.TargetGroup;
			}
			if (num != 0)
			{
				return Place.TargetGroup;
			}
			return Place.Standalone;
		}
		case Place.Shared:
			if (TargetGroup(_anchor) != 0)
			{
				return Place.TargetGroup;
			}
			return p;
		default:
			return p;
		}
	}

	private string Context(int anchor)
	{
		bool flag = false;
		try
		{
			flag = Function.Call<bool>(10623875510878457501uL, new InputArgument[1] { Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>()) });
		}
		catch
		{
		}
		return ((anchor != 0) ? "ped" : "free") + (flag ? "+aim" : "");
	}

	private void Restart(int now)
	{
		foreach (Item value in _items.Values)
		{
			value.Since = now;
			value.Done = false;
			value.Ok = false;
		}
	}

	private int GroupFor(Place p)
	{
		return p switch
		{
			Place.Shared => 4931924, 
			Place.TargetGroup => TargetGroup(_anchor), 
			_ => 0, 
		};
	}

	private void Apply()
	{
		int g = GroupFor(_place);
		foreach (int key in _items.Keys)
		{
			Join(key, g);
		}
	}

	private void Join(int h, int g)
	{
		int value;
		int num = (_joined.TryGetValue(h, out value) ? value : 0);
		if (num == g)
		{
			return;
		}
		try
		{
			if (num != 0)
			{
				Function.Call(5643793188101520360uL, h, num);
			}
			if (g != 0)
			{
				Function.Call(3391724688535625380uL, h, g, 0);
			}
		}
		catch (Exception ex)
		{
			Log.Dbg(_mod + " prompts: group join failed " + ex.GetType().Name);
		}
		if (g == 0)
		{
			_joined.Remove(h);
		}
		else
		{
			_joined[h] = g;
		}
	}

	private void Leave(int h)
	{
		if (_joined.TryGetValue(h, out var value) && value != 0)
		{
			try
			{
				Function.Call(5643793188101520360uL, h, value);
			}
			catch
			{
			}
		}
		_joined.Remove(h);
	}

	public static bool IsActive(int h)
	{
		try
		{
			return h != 0 && Function.Call<bool>(6083857518828614095uL, new InputArgument[1] { h });
		}
		catch
		{
			return false;
		}
	}

	private static bool IsEnabled(int h)
	{
		try
		{
			return Function.Call<bool>(937010267572371240uL, new InputArgument[1] { h });
		}
		catch
		{
			return true;
		}
	}

	private static bool Valid(int h)
	{
		try
		{
			return Function.Call<bool>(3779762517737572777uL, new InputArgument[1] { h });
		}
		catch
		{
			return false;
		}
	}

	public static int TargetGroup(int ped)
	{
		if (ped == 0)
		{
			return 0;
		}
		try
		{
			return Function.Call<int>(13228927032456772840uL, new InputArgument[1] { ped });
		}
		catch
		{
			return 0;
		}
	}

	public static int GroupPage(int g)
	{
		try
		{
			return Function.Call<int>(13978262213139531464uL, new InputArgument[1] { g });
		}
		catch
		{
			return -1;
		}
	}

	private static void Ambient(int ped, int group, string title)
	{
		if (ped == 0)
		{
			return;
		}
		try
		{
			ulong num = VarString(title);
			if (num != 0L)
			{
				Function.Call(3556860567750742280uL, ped, 6f, 2, 1, group, new InputArgument(num), 0);
			}
		}
		catch
		{
		}
	}

	private static void Activate(int group, string title)
	{
		ulong num = VarString(title);
		if (num != 0L)
		{
			Function.Call(14292813145410643495uL, group, new InputArgument(num), 1, 0, 0, 0);
		}
	}

	public static ulong VarString(string text)
	{
		if (_lit == IntPtr.Zero)
		{
			_lit = Str("LITERAL_STRING");
		}
		return Function.Call<ulong>(18055593637008912569uL, new InputArgument[3]
		{
			10,
			new InputArgument((ulong)_lit.ToInt64()),
			new InputArgument((ulong)Str(text).ToInt64())
		});
	}

	private static IntPtr Str(string text)
	{
		if (_strs.TryGetValue(text, out var value))
		{
			return value;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
		value = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, value, bytes.Length);
		if (_strs.Count < 2000)
		{
			_strs[text] = value;
		}
		return value;
	}
}
