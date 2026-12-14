using System;

namespace kairo.common.cfg;

public class Config
{
	public const int APPLITYPE_DOCOMO = 0;

	public const int APPLITYPE_SOFTBANK = 1;

	public const int APPLITYPE_ANDROID = 2;

	public const int APPLITYPE_IPHONE = 3;

	public static int APPLI_TYPE;

	public const int BUILDTYPE_NORMAL = 0;

	public const int BUILDTYPE_AMAZON = 1;

	public const int BUILDTYPE_AU = 2;

	public const int BUILDTYPE_SUGO = 3;

	public static int BUILD_TYPE;

	public static int APPLI_VERSION;

	public static int REGIST_WAIT;

	public static bool DEBUG;

	public static bool PTW;

	public static bool POST_MARK;

	public static bool USE_HEAP_STORAGE;

	public static bool USE_MEMORY;

	public static bool USE_MEXA_UNIT1;

	public static bool COUNT_ENABLE;

	public static bool PRINT;

	public static bool USE_UNUSE_CHECK;

	public static bool NUMPADCONTROL;

	public static bool FAST_BRIGHTNESS;

	public static int LANGUAGE;

	public static bool TRANSLATE;

	public static string BASE64_PUBLIC_KEY;

	public static bool UNITY_EDITOR;

	public static string AD_UNIT_ID;

	public static int AD_SIZE;

	public static int AD_LOCATION;

	public static bool FULLSCREEN;

	public static bool ICLOUD;

	public static bool LOCALIZE_FONT_SCALE;

	public static bool LOWDEPTH_TEST;

	public static bool LANDSCAPE_GAME;

	public static bool MULTI_USER_ENABLE;

	public static bool SAVEDATA_LOCALIZE;

	public static string ROOT_FOLDER;

	public static bool MULTIPLE_PACKAGE;

	public static bool FRAMEWORK;

	public static bool MU_VC_APPEND_JA;

	public static bool FAST_LOADER;

	public static bool LOG_COMPRESS;

	public static bool LOG_TAPJOY;

	public static bool LOG_STORE;

	public static bool TRACE_URL;

	public static bool DEBUG_UID;

	public static string UID;

	public static bool REGIST_ENABLE;

	public static bool TRIAL_VERSION;

	public static bool ADMOB_ENABLE;

	public static bool DEBUG_CMD;

	public static bool DEBUG_SEND_SC;

	public static bool DEBUG_CMD_DEV;

	public static bool SHOW_DEBUG;

	public static bool SHOW_FPS;

	public static bool SHOW_MEM;

	public static bool MUTE_SE;

	public static bool FPS_UNLIMITED;

	public static bool SHOW_GUIDEPOINT;

	public static bool DEBUG_SLOW;

	public static bool DEBUG_FAST;

	public static bool DEBUG_MONEYUP;

	public static string KAIRO_ACOUNT_SERVER;

	public static string NUMB_SERVER;

	public static int drawImageCount_;

	public static int drawStringCount_;

	public static int drawShapeCount_;

	public static int drawImageArea_;

	public static int drawSourceImageArea_;

	public static int createImageArea_;

	public static int checkCount_;

	public static int PID;

	public static string PID_NAME;

	private static string CGI_COMMON_QUERY;

	public static string APPLI_NAME;

	public static string OUTPUT_CSV_NAME;

	public static string URL_REGIST;

	public static string URL_RANKING;

	public static string URL_REGIST_SCORE;

	public static string URL_GET_SCORE;

	public static string URL_DATA;

	public static string URL_SITE;

	public static string URL_VERSIONUP;

	public static string URL_SP;

	public static string URL_PACKAGE;

	public static string URL_PHP;

	public static string APP_ID;

	public static bool INTERNET;

	private static readonly string[] SKIP_OVERRIDE_STATIC_FIELD_NAMES;

	private static bool[] checkVRAM_result;

	private static string platform_;

	protected Config()
	{
	}

	public static void Create(Type config)
	{
	}

	public static void Init(string sourceUrl)
	{
	}

	public static bool CheckVRAM()
	{
		return false;
	}

	public static string GetPlatform()
	{
		return null;
	}

	public static string ConvertExtension(string file)
	{
		return null;
	}
}
