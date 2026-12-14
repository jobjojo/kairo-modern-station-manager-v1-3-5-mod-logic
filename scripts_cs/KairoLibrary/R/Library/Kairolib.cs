using kairo.unity.ui;

namespace R.Library;

public static class Kairolib
{
	public const int BUTTON_LANGUAGE = 0;

	public const int CONNECTING_BG = 1;

	public const int CONNECTING_ANIM = 2;

	public const int BALLOON = 3;

	public const int BUTTON_CANCEL = 4;

	public const int RANKING = 5;

	public const int LINKED = 6;

	public const int UNLINKED = 7;

	public const int SAFEAREA_BG = 8;

	public const int IPHONEX = 9;

	public const int SCREEN_CURSOR = 10;

	public const int BUTTON_MIGRATION = 11;

	public const int DATA_TRANSFER = 12;

	public const int BUTTONS = 13;

	public const int WINDOW = 14;

	public const int SCREEN_CURSOR_WINDOW = 0;

	public const int SCREEN_CURSOR_FINGER = 1;

	public const int SCREEN_CURSOR_KAIROKUN = 2;

	private static long lastConnectingTime_;

	private static int connectingFrame_;

	public static Seb ButtonLanguage => null;

	public static Seb ConnectingBg => null;

	public static Seb ConnectingAnim => null;

	public static Seb Balloon => null;

	public static Seb ButtonCancel => null;

	public static Seb Ranking => null;

	public static Seb Linked => null;

	public static Seb Unlinked => null;

	public static Seb SafeareaBg => null;

	public static Seb IPhoneX => null;

	public static Seb ScreenCursor => null;

	public static Seb ButtonMigration => null;

	public static Seb DataTransfer => null;

	public static Seb Buttons => null;

	public static Seb Window => null;

	public static Seb[] seb => null;

	public static Image[] img => null;

	public static SoundBase[] sound => null;

	public static ResourceManager resource { get; set; }

	public static void DrawConnectingAnim(Graphics g, bool bg = false)
	{
	}

	public static void DrawConnectingAnim(Graphics g, int x, int y, bool bg = false)
	{
	}
}
