using System;
using data;
using form;
using game;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;

namespace main;

public class AppData : SaveRecorder
{
	private static AppData apdat_;

	private static Canvas canvas_;

	private static FormManager formMan_;

	public const sbyte YES = 0;

	public const sbyte NO = 1;

	public const sbyte CANCEL = 2;

	public const int APPLI_VERSION = 135;

	public const int LAST_SAVEDATA_VERSION = 135;

	public const int REGIST_WAIT = 30;

	public static readonly int DEF_COLOR_BLACK;

	public static readonly int DEF_COLOR_WHITE;

	public static readonly int DEF_COLOR_BROWN;

	public static readonly int DEF_COLOR_BROWN2;

	public static readonly int DEF_COLOR_LIGHT_BROWN;

	public static readonly int DEF_COLOR_DARK_AQUA;

	public static readonly int DEF_COLOR_AQUA;

	public static readonly int DEF_COLOR_LIGHT_AQUA;

	public static readonly int DEF_COLOR_DEEP_BLUE;

	public static readonly int DEF_COLOR_GRAY;

	public static readonly int DEF_COLOR_GRAY2;

	public static readonly int DEF_COLOR_GRAY3;

	public static readonly int DEF_COLOR_GRAY4;

	public static readonly int DEF_COLOR_GRAY5;

	public static readonly int DEF_COLOR_GRAY6;

	public static readonly int DEF_COLOR_LIGHT_GRAY;

	public static readonly int DEF_COLOR_DARK_GRAY;

	public static readonly int DEF_COLOR_DARK_BLUE;

	public static readonly int DEF_COLOR_ORANGE;

	public static readonly int DEF_COLOR_LIGHT_BEIGE;

	public static readonly int DEF_COLOR_GREEN;

	public static readonly int DEF_COLOR_YELLOW_GREEN;

	public static readonly int DEF_COLOR_BLUE;

	public static readonly int DEF_COLOR_BLUE2;

	public static readonly int DEF_COLOR_BLUE3;

	public static readonly int DEF_COLOR_BLUE4;

	public static readonly int DEF_COLOR_PALE_BLUE;

	public static readonly int DEF_COLOR_PALE_BLUE2;

	public static readonly int DEF_COLOR_PALE_BLUE3;

	public static readonly int DEF_COLOR_INDIGO;

	public static readonly int DEF_COLOR_INDIGO2;

	public static readonly int DEF_DEEP_GREEN;

	public static readonly int DEF_COLOR_RED;

	public static readonly int DEF_COLOR_RED2;

	public static readonly int DEF_COLOR_DARK_RED;

	public static readonly int DEF_COLOR_YELLOW;

	public static readonly int DEF_COLOR_YELLOW2;

	public static readonly int DEF_COLOR_YELLOW3;

	public static readonly int DEF_COLOR_DARK_YELLOW;

	public static readonly int DEF_CURSOR_COLOR;

	public static readonly int DEF_CHARA_SHADOW_COLOR;

	public static readonly int DEF_CHARA_LIGHT_SHADOW_COLOR;

	public static readonly int DEF_SCROLL_BAR_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_BG_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BG_COLOR;

	public static readonly int COLOR_COMMAND_BG;

	public static readonly int COLOR_COMMAND_TEXT;

	public static readonly int ColorBlack;

	public static readonly int ColorDarkGray;

	public static readonly int ColorGray;

	public static readonly int ColorLightGray;

	public static readonly int ColorWhite;

	public static readonly int ColorRed;

	public static readonly int ColorBlue;

	public static readonly int ColorBrown;

	public static readonly int ColorYellow;

	public const int ERR_NUM = int.MinValue;

	public DummyForm frmDummy_;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_TALK = 5;

	public const int FORMID_NEWS = 6;

	public const int FORMID_HELP = 7;

	public const int FORMID_PRINT = 8;

	public const int FORMID_DIALOG = 9;

	public const int FORMID_DEBUG = 10;

	public const int FORMID_DUMMY = 11;

	public const int RSSYS_SAVE_NUM_MAX = 10;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SYSSAVE_BACKUP = 11;

	public const int RSSYS_SAVE_BACKUP = 12;

	public const int RSSYS_SYSSAVE_MIRROR = 22;

	public const int RSSYS_SAVE_MIRROR = 23;

	public const int RSRES_XLS = 0;

	public const int RSRES_EVENT = 1;

	public const int RSRES_SOUND = 2;

	public const int RSRES_COM = 3;

	public const int RSRES_CHIP = 4;

	public const int RSRES_BODY = 5;

	public const int RSRES_HEAD = 6;

	public const int RSRES_TRAIN = 7;

	public const int RSRES_FUKIDASHI = 8;

	public const int RSRES_GAME = 9;

	public const int RSRES_STATION_MAP = 10;

	public const int RSRES_ENTRANCE_MAP = 11;

	public const int RSRES_BACKGROUND_MAP = 12;

	public const int RSRES_TITLE = 13;

	public const int RSRES_GADGET = 14;

	public const int RSRES_CHIP_SPRING = 15;

	public const int RSRES_CHIP_AUTUMN = 16;

	public const int RSRES_CHIP_WINTER = 17;

	public const int RSRES_COM2 = 18;

	public const int RSRES_GAME2 = 19;

	public static readonly string[][] RSFILENAMESS;

	public ResourceManager resCom_;

	public ResourceManager resCom2_;

	public ResourceManager resChip_;

	public ResourceManager resBody_;

	public ResourceManager resHead_;

	public ResourceManager resTrain_;

	public ResourceManager resFukidashi_;

	public ResourceManager resGame_;

	public ResourceManager resGame2_;

	public ResourceManager resGadget_;

	public ResourceManager resSound_;

	public static readonly int[] SEASON_CHIPS;

	public ResourceManager[] resSeasonChips_;

	public const int SOFT_NONE = 0;

	public const int SOFT_KETTEI = 1;

	public const int SOFT_SYURYOU = 2;

	public const int SOFT_MODORU = 3;

	public const int SOFT_HAI = 4;

	public const int SOFT_IIE = 5;

	public const int SOFT_KAKUNIN = 6;

	public const int SOFT_SAVE = 7;

	public const int SOFT_MENU = 8;

	public const int SOFT_MY = 9;

	public const int SOFT_HIGH_RANK = 10;

	public const int SOFT_SITE = 11;

	public const int SOFT_REKIDAI = 12;

	public const int SOFT_WEEK = 13;

	public const int SOFT_FLOOR = 14;

	public const int SOFT_PASSWORD = 15;

	public const int SOFT_RENAME = 16;

	public const int SOFT_ROTATE = 17;

	public const int SOFT_REMOVE = 18;

	public const int SOFT_SWITCH = 19;

	public const int SOFT_CANCEL = 20;

	public const int SOFT_NEXT = 21;

	public const int SOFT_CLOSE = 22;

	public const int SOFT_SUPPORT = 23;

	public const int SOFT_RESTORE = 24;

	public static readonly string[] softLabels_;

	public const int SYSGAMESAVEP_END = 0;

	public static readonly Property[] defSysGameSaveP_;

	public const int SYSGAMESAVEI_STATE = 0;

	public const int SYSGAMESAVEI_SAVE_DATE = 1;

	public const int SYSGAMESAVEI_SAVE_YEAR = 2;

	public const int SYSGAMESAVEI_SAVE_MONTH = 3;

	public const int SYSGAMESAVEI_HIGHSCORE = 4;

	public const int SYSGAMESAVEI_RANK = 5;

	public const int SYSGAMESAVEI_LAST_PROFITS = 6;

	public const int SYSGAMESAVEI_LAST_PROFITS_RANDOM_RATE = 7;

	public const int SYSGAMESAVEI_LAST_YEARLY_POINT = 8;

	public const int SYSGAMESAVEI_EMPTY_EQUIP_SLOTS_NUM = 9;

	public const int SYSGAMESAVEI_EQUIP_SLOTS_NUM = 10;

	public const int SYSGAMESAVEI_POPULATION = 11;

	public const int SYSGAMESAVEI_LAST_FEVER_YEAR = 12;

	public const int SYSGAMESAVEI_LAST_FEVER_MONTH = 13;

	public const int SYSGAMESAVEI_LAST_FEVER_HOUR = 14;

	public const int SYSGAMESAVEI_LAST_FEVER_MINUTE = 15;

	public const int SYSGAMESAVEI_END = 16;

	public static readonly int[] defSysGameSaveI_;

	public const int SYSGAMESAVEL_END = 0;

	public static readonly long[] defSysGameSaveL_;

	public const int SYSGAMESAVES_SAVE_NAME = 0;

	public const int SYSGAMESAVES_SAVE_MONEY = 1;

	public const int SYSGAMESAVES_END = 2;

	public static readonly string[] defSysGameSaveS_;

	public const int SYSGAMESAVEB_BUILD_HISTORY = 0;

	public const int SYSGAMESAVEB_END = 1;

	public static readonly byte[][] defSysGameSaveB_;

	public const int SYSSAVEP_END = 10;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_CURRENT_SAVE = 6;

	private const int SYSSAVEI_HIGHSPEED_RENT = 7;

	public const int SYSSAVEI_TROPHY = 8;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 9;

	public const int SYSSAVEI_CURRENCY = 10;

	public const int SYSSAVEI_PADMODE = 11;

	public const int SYSSAVEI_FIRST_VERSION = 12;

	public const int SYSSAVEI_FIRST_BOOT = 13;

	public const int SYSSAVEI_BOOT_COUNT = 14;

	public const int SYSSAVEI_SAVE_DATA_VERSION = 15;

	public const int SYSSAVEI_COIN = 16;

	public const int SYSSAVEI_LAST_SAVE_SLOT = 17;

	public const int SYSSAVEI_REVIEWED = 18;

	public const int SYSSAVEI_REVIEWED_COIN_GET = 19;

	public const int SYSSAVEI_24H_AD_ENABLED = 20;

	private const int SYSSAVEI_YEAR = 21;

	private const int SYSSAVEI_POINT = 22;

	public const int SYSSAVEI_GAME_SPEED = 23;

	public const int SYSSAVEI_FOUND_RESEARCHER_NUM = 24;

	public const int SYSSAVEI_FOUND_BUILDING_NUM = 25;

	public const int SYSSAVEI_FOUND_TRAIN_NUM = 26;

	public const int SYSSAVEI_OPEN_RESEARCHER_SLOT_NUM = 27;

	public const int SYSSAVEI_HIGHSCORE_NEW_RECORD = 28;

	public const int SYSSAVEI_FLOOR_BUTTON_SCALING = 29;

	[Obsolete]
	public const int SYSSAVEI_INTERSTITIAL_AD_ENABLE = 30;

	public const int SYSSAVEI_SHARE_COIN_GET = 31;

	public const int SYSSAVEI_IMAGE_ATLAS_ENABLE = 32;

	public const int SYSSAVEI_HUMAN_DRAW_CUT_RATE = 33;

	public const int SYSSAVEI_INTERSTITIAL_AD_ENABLE_2 = 34;

	public const int SYSSAVEI_DRAW = 35;

	public const int SYSSAVEI_AUTO_SAVE = 36;

	public const int SYSSAVEI_KAIROKUN_TWITTED = 37;

	public const int SYSSAVEI_TWITTER_COIN_GET = 38;

	public const int SYSSAVEI_IOS_HIGHSPEED_MODE_BOUGHT_COIN = 39;

	public const int SYSSAVEI_BOUGHT_COIN_NUM = 40;

	public const int SYSSAVEI_EVENT_CUT = 41;

	public const int SYSSAVEI_END = 42;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_WEEK_RANK = 4;

	public const int SYSSAVEL_ALL_RANK = 5;

	public const int SYSSAVEL_AD_START_PLAY_TIME_MILLIS = 6;

	public const int SYSSAVEL_BEGIN_TIME_MILLIS = 7;

	public const int SYSSAVEL_PLAY_TIME_MILLIS = 8;

	private const int SYSSAVEL_MONEY = 9;

	public const int SYSSAVEL_FLAG = 10;

	public const int SYSSAVEL_SUB_MENU_NEW_FLAG = 11;

	public const int SYSSAVEL_END = 12;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_ERROR = 2;

	public const int SYSSAVES_TIME_ZONE = 3;

	public const int SYSSAVES_SAVE_ERROR = 4;

	public const int SYSSAVES_END = 5;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_KAIRO_SERVICE = 0;

	public const int SYSSAVEB_CHIP_MODEL = 1;

	public const int SYSSAVEB_CAR_MODEL = 2;

	public const int SYSSAVEB_CHARACTER = 3;

	public const int SYSSAVEB_RESEARCH = 4;

	public const int SYSSAVEB_ITEM = 5;

	public const int SYSSAVEB_EVENT = 6;

	public const int SYSSAVEB_GAME = 7;

	public const int SYSSAVEB_TUTORIAL = 8;

	public const int SYSSAVEB_MISSION = 9;

	public const int SYSSAVEB_MAIL = 10;

	public const int SYSSAVEB_IMAGE_ATLAS = 11;

	public const int SYSSAVEB_IMG_ATLAS = 12;

	public const int SYSSAVEB_END = 13;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHIP = 0;

	public const int DATA_EVENT = 1;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_INIT = 0;

	public const int SAVEI_CURSOR_X = 1;

	public const int SAVEI_CURSOR_Y = 2;

	public const int SAVEI_QUALITY = 3;

	[Obsolete]
	public const int SAVEI_GAME_SPEED = 4;

	public const int SAVEI_ENDING = 5;

	public const int SAVEI_SAVEDATA_VERSION = 6;

	public const int SAVEI_FLAG = 7;

	[Obsolete]
	public const int SAVEI_YEAR = 8;

	public const int SAVEI_SEASON = 9;

	public const int SAVEI_MONTH = 10;

	public const int SAVEI_WEEK = 11;

	public const int SAVEI_DAY = 12;

	public const int SAVEI_TIME = 13;

	public const int SAVEI_FOCUS_FLOOR = 14;

	public const int SAVEI_HUMAN_COUNT = 15;

	public const int SAVEI_TICKET = 16;

	[Obsolete]
	public const int SAVEI_POINT = 17;

	public const int SAVEI_POPULATION = 18;

	public const int SAVEI_MOVE_NUM_DAILY = 19;

	public const int SAVEI_MOVE_NUM_MONTLY = 20;

	public const int SAVEI_MOVE_NUM_YEARLY = 21;

	public const int SAVEI_TOWN_LEVEL = 22;

	public const int SAVEI_EXPAND_COUNT = 23;

	public const int SAVEI_ADD_AREA_COUNT = 24;

	public const int SAVEI_ADD_FLOOR_EXEC_COUNT = 25;

	public const int SAVEI_CUSTOMER_MONTLY = 26;

	public const int SAVEI_CUSTOMER_YEARLY = 27;

	public const int SAVEI_SATISFACTION_YEARLY = 28;

	public const int SAVEI_ROUTE_POINT = 29;

	public const int SAVEI_ADD_PLATFORM_COUNT = 30;

	public const int SAVEI_ADD_FLOOR_AREA_COUNT = 31;

	[Obsolete]
	public const int SAVEI_FOUND_RESEARCHER_NUM = 32;

	public const int SAVEI_FOUND_CUSTOMER_NUM = 33;

	[Obsolete]
	public const int SAVEI_FOUND_BUILDING_NUM = 34;

	public const int SAVEI_FOUND_ITEM_NUM = 35;

	[Obsolete]
	public const int SAVEI_FOUND_TRAIN_NUM = 36;

	public const int SAVEI_FOUND_MAP_NUM = 37;

	public const int SAVEI_FOUND_ROUTE_NUM = 38;

	public const int SAVEI_ADD_ENTRANCE_COUNT = 39;

	public const int SAVEI_EXIT_COUNT = 40;

	public const int SAVEI_NARROW_COUNT = 41;

	public const int SAVEI_TOTAL_USERS = 42;

	public const int SAVEI_MAKE_TRAIN_SET_COUNT = 43;

	public const int SAVEI_FEVER_GAUGE_FULL_COUNT = 44;

	public const int SAVEI_PASSENGERS_MAX = 45;

	public const int SAVEI_TOTAL_CUSTOMERS_MAX = 46;

	public const int SAVEI_DRAW_WALL = 47;

	public const int SAVEI_DRAW_FUKIDASHI_HUMAN = 48;

	public const int SAVEI_DRAW_FUKIDASHI_BUILD = 49;

	public const int SAVEI_DRAW_INFO = 50;

	public const int SAVEI_RESOLUTION = 51;

	public const int SAVEI_POPULATION_LAST_MONTH = 52;

	public const int SAVEI_END = 53;

	public static readonly int[] defSaveI_;

	public const int FLAG_EXPL_CUSTOMER_FOLLOW = 1;

	public const int FLAG_OPEN_ADD_AREA = 2;

	public const int SAVEL_END = 0;

	public static readonly long[] defSaveL_;

	public static int SAVES_NAME;

	public static int SAVES_END;

	public static readonly string[] defSaveS_;

	public const int SAVEB_MAP = 0;

	public const int SAVEB_CHARACTER = 1;

	public const int SAVEB_CHIP_MODEL = 2;

	public const int SAVEB_ITEM = 3;

	public const int SAVEB_CAR_MODEL = 4;

	public const int SAVEB_TRAIN = 5;

	public const int SAVEB_BALANCE_RECORD = 6;

	public const int SAVEB_CUSTOMER_SLOT = 7;

	public const int SAVEB_ROUTE = 8;

	public const int SAVEB_RESEARCH = 9;

	public const int SAVEB_MAP_DATA = 10;

	public const int SAVEB_GAME = 11;

	public const int SAVEB_EVENT = 12;

	public const int SAVEB_RESEARCHER = 13;

	public const int SAVEB_MAIL = 14;

	public const int SAVEB_KAIRO_SERVICE = 15;

	public const int SAVEB_DELAY_EVENTS = 16;

	public const int SAVEB_HUMAN = 17;

	public const int SAVEB_SEASON_EVENT = 18;

	public const int SAVEB_END = 19;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public string platform_;

	public const string MEDAL_NAME = "コ";

	private static JRandom random_;

	public Game game_;

	public Image imgOffScreen_;

	public Graphics graOffScreen_;

	public const int PRIORITY_DRAW = 0;

	public const int PRIORITY_PERFORMANCE = 1;

	public const int RESOLUTION_HIGH = 0;

	public const int RESOLUTION_MIDDLE = 1;

	public const int RESOLUTION_LOW = 2;

	public const int DRAW_FUKIDASHI_ALL = 0;

	public const int DRAW_FUKIDASHI_HUMAN = 1;

	public const int DRAW_FUKIDASHI_BUILD = 2;

	public const int DRAW_FUKIDASHI_NONE = 3;

	private bool autoSave_;

	private bool autoSaveEnable_;

	public bool loadAfterSave_;

	public static int currentSaveSlot_;

	public ChipModel[] chipModels_;

	public Map[] maps_;

	public MapData[] mapList_;

	public MapGroup[] mapGroup_;

	public int hideChip_;

	public int wildChip_;

	public int expandableChip_;

	public int floorChip_;

	public int atriumChip_;

	public int destructChip_;

	public AffinityData[] affinityData_;

	public int[][] affinityTable_;

	public const int DIR_UP = 0;

	public const int DIR_RIGHT = 1;

	public const int DIR_DOWN = 2;

	public const int DIR_LEFT = 3;

	public const int DIR_END = 4;

	public const int START = 0;

	public const int END = 1;

	public static long updateTime_;

	public static long drawTime_;

	public Talk[] talks_;

	public EventData[] eventData_;

	public Vector<DelayEvent> delayEvents_;

	private int eventParam_;

	public EventMessage[] eventMsgs_;

	public const string NEWS_NAME = "はこ";

	public News[] news_;

	public Manual[] manuals_;

	public const int WINDOW_BASE = 0;

	public const int WINDOW_DIALOG = 1;

	public const int WINDOW_TALK = 2;

	public const int WINDOW_NONE = 3;

	public static readonly int[][] WINDOW_SIZES;

	private static readonly int[] WINDOW_SEBS;

	public const int WINDOW_FLAG_CANCEL_BUTTON = 1;

	public const int WINDOW_FLAG_NO_EFFECT = 2;

	public Character[] characters_;

	public const int COM_CHARA_SOFKO = 39;

	public const int COM_CHARA_ASSIST = 28;

	public const int COM_CHARA_KOUJI = 34;

	public const int COM_CHARA_STAFF_M = 37;

	public const int COM_CHARA_STAFF_F = 38;

	public const int COM_CHARA_STAFF_KIOSK = 41;

	public const int CHARA_ASSIST = 0;

	public const int CHARA_KOUJI = 1;

	public const int CHARA_WAIRO = 2;

	public const int CHARA_PUMPKIN = 6;

	public CharaEventData[] charaEventData_;

	public ItemData[] itemData_;

	public RouteData[] routeData_;

	public ResearchData[] researchData_;

	public const int DAY_SECOND = 300;

	public const int FRAME_TIME = 14;

	public const int ONE_MONTH_DAY = 2;

	public const int TIME_ZONE_EARLY_MORNING = 0;

	public const int TIME_ZONE_MORNING = 1;

	public const int TIME_ZONE_DAYTIME = 2;

	public const int TIME_ZONE_EVENING = 3;

	public const int TIME_ZONE_NIGHT = 4;

	public const int TIME_ZONE_MIDNIGHT = 5;

	public const int HOUR_EARLY_MORNING = 6;

	public const int HOUR_MORNING = 7;

	public const int HOUR_DAYTIME = 8;

	public const int HOUR_EVENING = 16;

	public const int HOUR_NIGHT = 19;

	public const int HOUR_MIDNIGHT = 21;

	public const int SelectFrameDestruct = 0;

	public const int SelectFrameCursor = 1;

	public const int SelectFrameAroundParamUp = 2;

	public const int SelectFrameAffinityGoodRect = 3;

	public const int SelectFrameAffinityBadRect = 4;

	public const int SelectFrameBuildRoadEnable = 5;

	public const int SelectFrameAroundParamUpS = 6;

	public const int SelectFrameAffinityBad = 8;

	public const int SelectFrameBuildEnable = 9;

	public const int SelectFrameBuildDisable = 10;

	public const int SelectFrameAffinityGood = 11;

	public const int SelectFrameAffinityGoodBad = 12;

	public const int BuildButtonOk = 0;

	public const int BuildButtonInfo = 1;

	public const int BuildButtonBack = 2;

	public const int BuildButtonRotate = 3;

	public const int BuildButtonReplace = 4;

	public const int BuildButtonDestruct = 5;

	public const int BuildButtonSpeedUp = 6;

	public const int MonthlyReportFrameLength = 100;

	public const int AttributeNone = 0;

	public const int AttributeFisheries = 1;

	public const int AttributeAnimalHusbandry = 2;

	public const int AttributeAgriculture = 3;

	public const int AttributeIndustry = 4;

	public const int AttributeCulture = 5;

	public const int AttributeAmusement = 6;

	public const int AttributeEnd = 7;

	public static readonly string[] AttributeStrs;

	public static readonly string[] ATTRIBUTE_PIC_KEYS;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public static readonly string[] SEASON_STRS;

	public const int WeatherFine = 0;

	public const int WeatherCloudy = 1;

	public const int WeatherRain = 2;

	public static readonly string[] WeatherStrs;

	public static readonly string[] ChanegValueStrs;

	public const int ResearchTrain = 0;

	public const int ResearchBuild = 1;

	public const int ResearchTown = 2;

	public const int ResearchEnd = 3;

	public static readonly string[] ResearchStrs;

	public MailData[] mailData_;

	public CarModel[] carModels_;

	private const int CUSTOMER_SLOT_ID = 0;

	private const int CUSTOMER_SLOT_MONTH = 1;

	private const int CUSTOMER_SLOT_END = 2;

	public const int CUSTOMER_SLOT_MAX = 6;

	public const int CUSTOMER_SLOT_EMPTY = -1;

	private int[][] customerSlots_;

	public Vector<int[]> customerLevelUpPopupBuffer_;

	public TraderData[] traders_;

	public SkillData[] skillData_;

	public RankingData[] rankingData_;

	public PopEventData[] popEventData_;

	public MissionData[] missionData_;

	private static readonly int[] REWARD_SEASON_BONUS_TYPES;

	public SeasonBonusData[] seasonBonusData_;

	public SeasonEventData[] seasonEventData_;

	public MapTextData[] mapTextData_;

	public TutorialData[] tutorialData_;

	public const int GAME_SPEED_NORMAL = 0;

	public const int GAME_SPEED_HIGH_SPEED = 1;

	public const int EVERYDAY = 0;

	public const int SUNDAY = 1;

	public const int MONDAY = 2;

	public const int TUESDAY = 3;

	public const int WEDNESDAY = 4;

	public const int THURSDAY = 5;

	public const int FRIDAY = 6;

	public const int SATURDAY = 7;

	private const int COLLECT_TYPE_RENT = 0;

	private const int COLLECT_TYPE_REWARD_MONEY = 1;

	private const int COLLECT_TYPE_REWARD_POINT = 2;

	private const int COLLECT_TYPE_REWARD_POPULATION = 4;

	public Vector<int[]> collectFukidashis_;

	private const int PRESENT_POPUP_FLOOR = 0;

	private const int PRESENT_POPUP_XI = 1;

	private const int PRESENT_POPUP_YI = 2;

	private const int PRESENT_POPUP_ITEM = 3;

	private const int PRESENT_POPUP_FRAME = 4;

	private const int PRESENT_POPUP_OFFSET_Y = 6;

	private Vector<int[]> presentPopups_;

	private Vector<int[]> fareUpPopupBuffer_;

	public const int RANKING_PARAM_TYPE = 0;

	public const int RANKING_PARAM_ID = 1;

	public const int RANKING_PARAM_POINT = 2;

	public const int RANKING_PARAM_RANK = 3;

	public const int RANKING_PARAM_END = 4;

	public const int RANKING_DATA_TYPE_OWN = 0;

	public const int RANKING_DATA_TYPE_RIVAL = 1;

	public int[][] ranking_;

	public int[] menuStates_;

	public static readonly long AD_TIME_MILLIS;

	public const int DRAW_HIGH = 0;

	public const int DRAW_LOW = 1;

	public const int AUTO_SAVE_HIGH = 0;

	public const int AUTO_SAVE_LOW = 1;

	public const int EVENT_CUT_OFF = 0;

	public const int EVENT_CUT_ON = 1;

	public const int BUILD_HISTORY_MAX = 10;

	public int[] buildHistory_;

	private const int INITIAL_POINT = 10;

	private const long INITIAL_MONEY = 1000L;

	public const int CURRENCY_POINT = 0;

	public const int CURRENCY_MONEY = 1;

	public const int CURRENCY_COIN = 2;

	public const string PointName = "\ufffd";

	public const string MoneyName = "\ufffd";

	public const string CoinName = "コ";

	public static readonly string[] CURRENCY_NAMES;

	public const int PointMax = 9999;

	public const int CoinMax = 9999;

	public const int OPENING_HOUR = 6;

	public const int CLOSING_HOUR = 22;

	public const int TOWN_LEVEL_MAX = 99;

	public const int CUSTOMER_TARGET_AUTO_SELECT_POINT_COST = 5;

	public const int TENANT_WANTED_POINT_COST = 50;

	public bool reservedAllInit_;

	public bool timezoneColorEnable_;

	public int saveLine_;

	public bool showHpCost_;

	public int depthRate_;

	public int[] playSeTable_;

	public long[] playSeTime_;

	public int playSeCount_;

	private int[] playSeFinal_table;

	private object SaveSystemLockObj_;

	public static int COMP_OVER_UP;

	public static int COMP_OVER;

	public static int COMP_UNDER;

	public static int COMP_LESS;

	public static int COMP_EQUAL;

	public static int COMP_NOT_EQUAL;

	private int[] getEvenlyDivisionArea_tmp_;

	public static int FILL_MARGIN_W;

	public static int FILL_MARGIN_H;

	public int windowFrame_;

	private int[] transormTopView_tmp;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] getCellLocation_tmp;

	private Vector<int> createHuman_tmp;

	public const int ZSOP_ID = 0;

	public const int ZSOP_RES = 1;

	public const int ZSOP_DEPTH = 2;

	public const int ZSOP_SEB = 3;

	public const int ZSOP_FRAME = 4;

	public const int ZSOP_X = 5;

	public const int ZSOP_Y = 6;

	public const int ZSOP_W = 7;

	public const int ZSOP_H = 8;

	public const int ZSOP_SX = 9;

	public const int ZSOP_SY = 10;

	public const int ZSOP_SW = 11;

	public const int ZSOP_SH = 12;

	public const int ZSOP_LAYER = 13;

	public const int ZSOP_ALPHA = 14;

	public const int ZSOP_COLOR = 15;

	public const int ZSOP_END = 16;

	private int zsortObjectSize_;

	private int[][] zsortObjects_;

	public int depthLayerMax_;

	private int frame_;

	private int[] getBRectSeb_tmp;

	private int[] crossPointTmp_;

	private int[] getOrderPosition_tmp;

	private int[] drawCommand_tmp;

	private static int[][] fukidashiSprites_;

	public static readonly string[] FUKIDASHITEXT;

	private static Vector<int> facilityIndices;

	private static Vector<int> facilityScores;

	private const int INITIAL_COIN_NUM = 0;

	public const int RESEARCH_SPEED_UP_PRICE = 5;

	[Obsolete]
	public const int EXPAND_SPEED_UP_PRICE = 10;

	public const int IOS_HIGHSPEED_MODE_BUY_PRICE = 500;

	public const int TOWN_LEVEL_UP_COIN_NUM = 5;

	public const int EVENT_MISSION_COMPLETE = 1;

	public const int EVENT_FLOOR_ADD = 3;

	public const int EVENT_ATRIUM_EXPLAIN = 6;

	public const int EVENT_MENU_RELEASE1 = 7;

	public const int EVENT_COIN_NOT_ENOUGH = 9;

	public const int EVENT_MOENY_NOT_ENOUGH = 10;

	public const int EVENT_POINT_NOT_ENOUGH = 11;

	public const int EVENT_NO_MORE_ITEM = 12;

	public const int EVENT_OPEN_LATER = 13;

	public const int EVENT_PLATFORM_PLACE_NUM_MAX = 14;

	public const int EVENT_NO_MORE_RECRUIT = 15;

	public const int EVENT_CHIP_MODEL_LEVEL_UP = 16;

	public const int EVENT_MAP_LOCKED = 17;

	public const int EVENT_NO_MORE_TRAIN_SET = 18;

	public const int EVENT_RESEARCH_SPEED_UP = 19;

	public const int EVENT_RESEARCHER_LAYOFF_END = 20;

	public const int EVENT_RESEARCH_COMPLETE_RIGHT_AWAY = 21;

	public const int EVENT_RESEARCHER_LEVEL_UP_NO_ITEM_SET = 22;

	public const int EVENT_RESEARCHER_LEVEL_UP_ITEM_FULL = 23;

	public const int EVENT_USE_RECOMMENDED_ITEM_BEFORE = 24;

	public const int EVENT_USE_RECOMMENDED_ITEM_AFTER = 25;

	public const int EVENT_USE_STOCK_INFINITY_ITEM_BEFORE = 26;

	public const int EVENT_USE_STOCK_INFINITY_ITEM_AFTER = 27;

	public const int EVENT_USE_SATISFACTION_UP_ITEM_BEFORE = 28;

	public const int EVENT_USE_SATISFACTION_UP_ITEM_AFTER = 29;

	public const int EVENT_CHIP_MODEL_GET_FAILED = 30;

	public const int EVENT_NO_FACILITY = 31;

	public const int EVENT_FIRST_BUILD = 35;

	public const int EVENT_FIRST_BUILD_END = 36;

	public const int EVENT_FIRST_TENANT_WANTED = 37;

	public const int EVENT_FIRST_TENANT_WANTED_END = 38;

	public const int EVENT_FIRST_EXPAND = 39;

	public const int EVENT_FIRST_EXPAND_SELECT = 40;

	public const int EVENT_FIRST_EXPAND_END = 41;

	public const int EVENT_FIRST_ADD_AREA_SELECT = 42;

	public const int EVENT_FIRST_ADD_AREA_END = 43;

	public const int EVENT_FIRST_ADD_FLOOR = 44;

	public const int EVENT_FIRST_SECOND_FLOOR = 45;

	public const int EVENT_FIRST_THIRD_FLOOR = 46;

	public const int EVENT_FIRST_B1_FLOOR = 47;

	public const int EVENT_FIRST_B2_FLOOR = 48;

	public const int EVENT_FIRST_TRAIN_SET = 49;

	public const int EVENT_FIRST_TRAIN_SET_BLUE_BOX_TOUCH = 50;

	public const int EVENT_FIRST_TRAIN_SET_END = 51;

	public const int EVENT_FIRST_ROUTE_SELECT = 52;

	public const int EVENT_FIRST_ROUTE_SELECT_END = 53;

	public const int EVENT_FIRST_RESEARCH = 54;

	public const int EVENT_RESEARCHER_RECRUIT = 55;

	public const int EVENT_RESEARCHER_SELECT = 56;

	public const int EVENT_FIRST_RESEARCH_TRAIN = 57;

	public const int EVENT_FIRST_RESEARCH_BUILD = 58;

	public const int EVENT_FIRST_RESEARCH_TOWN = 59;

	public const int EVENT_FIRST_RESEARCHER_LEVEL_UP = 60;

	public const int EVENT_FIRST_RESEARCHER_CHANGE = 61;

	public const int EVENT_FIRST_RESEARCH_COMPLETE = 62;

	public const int EVENT_FIRST_MAIL = 63;

	public const int EVENT_FIRST_TARGET_CUSTOMER_SELECT = 64;

	public const int EVENT_TARGET_CUSTOMER_CHANGE = 65;

	public const int EVENT_ITEM_SHOP_SELECT = 66;

	public const int EVENT_COIN_SHOP_SELECT = 67;

	public const int EVENT_FIRST_INSTALL_BONUS = 68;

	public const int EVENT_FIRST_CHAT = 69;

	public const int EVENT_FIRST_CUSTOMER_LIST = 70;

	public const int EVENT_FIRST_CAR_PICTURE_BOOK = 71;

	public const int EVENT_FIRST_ITEM_BOX = 72;

	public const int EVENT_FIRST_BALANCE_REPORT = 73;

	public const int EVENT_FIRST_RANKING_END = 74;

	public const int EVENT_FIRST_BUILDING_PRESENT = 75;

	public const int EVENT_FIRST_POPULATION_UP = 76;

	public const int EVENT_FIRST_POINT_COLLECT = 77;

	public const int EVENT_FIRST_CHARGE_COLLECT = 78;

	public const int EVENT_FIRST_RENT_COLLECT = 79;

	public const int EVENT_24H_AD = 80;

	public const int EVENT_REVIEW_BONUS = 81;

	public const int EVENT_NO_EXPAND = 82;

	public const int EVENT_NO_ADD_AREA = 83;

	public const int EVENT_FIRST_DESTRUCT_SELECT = 84;

	public const int EVENT_FIRST_CATEGORY_SPECIAL_SELECT = 85;

	public const int EVENT_FIRST_ONE_TILE_BUILDING_SELECT = 86;

	public const int EVENT_FIRST_FOUR_TILES_BUILDING_SELECT = 87;

	public const int EVENT_FIRST_ATRIUM_SELECT = 88;

	public const int EVENT_FIRST_STAIR_SELECT = 89;

	public const int EVENT_FIRST_ESCALATOR_SELECT = 90;

	public const int EVENT_FIRST_ELEVATOR_SELECT = 91;

	public const int EVENT_FIRST_RANKING_END_FROM_TWO_YEARS = 92;

	public const int EVENT_FIRST_FLOOR_AFFINITY_BAD = 93;

	public const int EVENT_FIRST_PLATFORM_AFFINITY_BAD = 94;

	public const int EVENT_FIRST_FEVER_GAUGE_FULL = 95;

	public const int EVENT_FIRST_FEVER = 96;

	public const int EVENT_FIRST_RESEARCHER_LAYOFF = 97;

	public const int EVENT_FEVER_BUTTON_OVER_TIME = 98;

	public const int EVENT_FIRST_HIGHSCORE_RANKING = 99;

	public const int EVENT_FIRST_MISSION_CHALLENGE = 100;

	public const int EVENT_BEFORE_SEASON_EVENT = 101;

	public const int EVENT_AFTER_SEASON_EVENT = 102;

	public const int EVENT_FIRST_JUST_EXPAND = 103;

	public const int EVENT_FIRST_JUST_ADD_AREA = 104;

	public const int EVENT_FIRST_TRAIN_SET_SELECT = 105;

	public const int EVENT_ROUTE_CHANGE = 106;

	public const int EVENT_FIRST_ITEM_EQUIP = 107;

	public const int EVENT_FIRST_TARGET_CUSTOEMR_SELECT_WITH_LEVEL_LOCKED = 108;

	public const int EVENT_FIRST_BEFORE_CHARA_LEVEL_UNLOCK = 109;

	public const int EVENT_MISSION_FAILED = 110;

	public const int EVENT_FIRST_SHOP_SELECT = 111;

	public const int EVENT_ITEM_SHOP_BUY = 112;

	public const int EVENT_COIN_SHOP_BUY = 113;

	public const int EVENT_FIRST_BUILDING_PRESENT_TOUCH = 114;

	public const int EVENT_AFTER_SEASON_EVENT_CANCEL = 115;

	public const int EVENT_FIRST_NO_MORE_BUILDING = 116;

	public const int EVENT_FIRST_ROUTE_SELECT_BUTTON_TOUCH = 117;

	public const int EVENT_FIRST_FLOOR_INVISIBLE = 118;

	public const int EVENT_FIRST_FLOOR_VISIBLE = 119;

	public const int EVENT_FIRST_RESEARCH_START = 120;

	public const int EVENT_FIRST_HIGHSPEED_MODE = 121;

	public const int EVENT_ENTRANCE_LEVEL_UP = 122;

	public const int EVENT_SEASON_EVENT_SPECIAL_CHARA = 123;

	public const int EVENT_SEASON_EVENT_SPECIAL_CHARA_NOT_SATISFIED = 124;

	public const int EVENT_FIRST_CUSTOMER_TARGET_AUTO_SELECT = 125;

	public const int EVENT_CUSTOMER_TARGET_AUTO_NO_NEED = 126;

	public const int EVENT_SNS_SHARE_PRESENT = 127;

	public const int EVENT_TENANT_WANTED_NO_EFFECT = 128;

	public const int EVENT_FIRST_PULL_CAR = 129;

	public const int EVENT_TRAIN_LOTTERY_MULTI_USE = 130;

	public const int EVENT_CHIP_MODEL_LOTTERY_MULTI_USE = 131;

	public const int EVENT_FEVER_GAUGE_FULL = 132;

	public const int EVENT_RESEARCH_MAIL_OVER_FLOW = 133;

	public const int EVENT_NOTICE_CONFIG = 134;

	public const int EVENT_MENU_OPEN_7 = 207;

	public static readonly int[] NOT_ENOUGH_EVENTS;

	public const int RESCOM_IMG_ICON_ITEM = 45;

	public const int RESCOM_IMG_TRAIN_ICON = 96;

	public const int RESCOM_IMG_TEST = 111;

	public const int RESCOM_SEB_CURSOR = 0;

	public const int RESCOM_SEB_CURSOR_NO = 1;

	public const int RESCOM_SEB_FINGER = 2;

	public const int RESCOM_SEB_FINGER_L = 3;

	public const int RESCOM_SEB_FINGER_R = 4;

	public const int RESCOM_SEB_TOP_BAR = 5;

	public const int RESCOM_SEB_NUM_BLUE_X2 = 6;

	public const int RESCOM_SEB_LINE = 7;

	public const int RESCOM_SEB_SCROLL_ARW = 8;

	public const int RESCOM_SEB_FUKIDASHI_BACK = 10;

	public const int RESCOM_SEB_MENU_FRAME = 11;

	public const int RESCOM_SEB_MENU_BUTTON = 12;

	public const int RESCOM_SEB_MENU_MINI = 13;

	public const int RESCOM_SEB_MENU_SIDE = 14;

	public const int RESCOM_SEB_MENU_SIDE_SELECT = 15;

	public const int RESCOM_SEB_WIDNOW_BASE = 16;

	public const int RESCOM_SEB_BUILD_MENU_BUTTON = 17;

	public const int RESCOM_SEB_BUILD_MENU_BACK_00 = 18;

	public const int RESCOM_SEB_TALK_WINDOW_BASE = 19;

	public const int RESCOM_SEB_DIALOG_BASE = 20;

	public const int RESCOM_SEB_ROLLMONEY = 21;

	public const int RESCOM_SEB_NUM_L_00_X2 = 22;

	public const int RESCOM_SEB_NUM_S_02_X2 = 23;

	public const int RESCOM_SEB_DAY = 24;

	public const int RESCOM_SEB_NUM_M_02_X2 = 25;

	public const int RESCOM_SEB_NUM_BLUE = 26;

	public const int RESCOM_SEB_EXPAND_TYPE_SELECT = 27;

	public const int RESCOM_SEB_FUKIDASHI_BACK_01 = 28;

	public const int RESCOM_SEB_NUMBER_CIRCLE = 29;

	public const int RESCOM_SEB_WALLPAPER_00 = 30;

	public const int RESCOM_SEB_BUTTON_BASE = 32;

	public const int RESCOM_SEB_CANCEL_BUTTON = 33;

	public const int RESCOM_SEB_ROLLMONEY_MINI = 34;

	public const int RESCOM_SEB_EXPAND_MATERIAL = 35;

	public const int RESCOM_SEB_PLUS_BUTTON = 36;

	public const int RESCOM_SEB_CHARA_WAIT_UP = 37;

	public const int RESCOM_SEB_ARW_L = 40;

	public const int RESCOM_SEB_CHARA_JUMP = 41;

	public const int RESCOM_SEB_CHARA_CLAP_UP = 42;

	public const int RESCOM_SEB_COIN = 46;

	public const int RESCOM_SEB_PUSH = 47;

	public const int RESCOM_SEB_NEWS_TITLE = 48;

	public const int RESCOM_SEB_ARW_UD = 49;

	public const int RESCOM_SEB_LAMP_MINI = 50;

	public const int RESCOM_SEB_COIN_SHOP_STAND = 51;

	public const int RESCOM_SEB_NUM_YELLOW = 52;

	public const int RESCOM_SEB_MAI = 53;

	public const int RESCOM_SEB_COIN_FLASH = 54;

	public const int RESCOM_SEB_COIN_MINI = 55;

	public const int RESCOM_SEB_ICON_ATTRIBUTE = 56;

	public const int RESCOM_SEB_CLOCK_HAND = 57;

	public const int RESCOM_SEB_ICON_GENERATION = 58;

	public const int RESCOM_SEB_GENDER = 59;

	public const int RESCOM_SEB_SATISFACTION_GAUGE = 60;

	public const int RESCOM_SEB_INFO_INPUT_ICON = 61;

	public const int RESCOM_SEB_LOCK = 62;

	public const int RESCOM_SEB_SELECT_BUTTON = 63;

	public const int RESCOM_SEB_MAP_SELECT_BG = 64;

	public const int RESCOM_SEB_NEW = 65;

	public const int RESCOM_SEB_CURRENT = 66;

	public const int RESCOM_SEB_UNDERGROUND = 67;

	public const int RESCOM_SEB_CHANGE_ARROW = 68;

	public const int RESCOM_SEB_HEART = 69;

	public const int RESCOM_SEB_TRAIN_BOX = 70;

	public const int RESCOM_SEB_AFFINITY_BACK = 71;

	public const int RESCOM_SEB_SKEW_ARROW = 72;

	public const int RESCOM_SEB_TRAIN_SET_GROUND = 73;

	public const int RESCOM_SEB_ICON_GENERATION2 = 74;

	public const int RESCOM_SEB_TRAIN_CURSOR_EMPTY = 75;

	public const int RESCOM_SEB_FRAME = 76;

	public const int RESCOM_SEB_NUM_S_02 = 77;

	public const int RESCOM_SEB_NUM_M_02 = 78;

	public const int RESCOM_SEB_STAR = 79;

	public const int RESCOM_SEB_TRAIN_SIDE = 80;

	public const int RESCOM_SEB_GENERATION_FRAME = 81;

	public const int RESCOM_SEB_GENERATION_STR = 82;

	public const int RESCOM_SEB_SPEED_UP_BUTTON = 83;

	public const int RESCOM_SEB_ATO = 84;

	public const int RESCOM_SEB_INVEST_BUTTON = 85;

	public const int RESCOM_SEB_EXP = 86;

	public const int RESCOM_SEB_LEVEL_UP = 87;

	public const int RESCOM_SEB_INVEST_GAUGE = 88;

	public const int RESCOM_SEB_NEWS_MINI_ICON = 89;

	public const int RESCOM_SEB_MAP_BG = 90;

	public const int RESCOM_SEB_CHARA_SAD = 91;

	public const int RESCOM_SEB_MAX = 92;

	public const int RESCOM_SEB_MENU_STATUS_FRAME_00 = 93;

	public const int RESCOM_SEB_RANKING_BG = 94;

	public const int RESCOM_SEB_NEW_RECORD = 95;

	public const int RESCOM_SEB_RANKING_LIST_FRAME = 96;

	public const int RESCOM_SEB_RANKING_RECORD_FRAME = 97;

	public const int RESCOM_SEB_RECRUIT_BG = 98;

	public const int RESCOM_SEB_NUM_S_01 = 99;

	public const int RESCOM_SEB_ICON_DAY_OF_WEEK = 100;

	public const int RESCOM_SEB_MANUAL_BG = 101;

	public const int RESCOM_SEB_MANUAL_TRAIN = 102;

	public const int RESCOM_SEB_HIGHSCORE_BG = 103;

	public const int RESCOM_SEB_TRAIN_ICON = 104;

	public const int RESCOM_SEB_BG3 = 105;

	public const int RESCOM_SEB_SEASON = 106;

	public const int RESCOM_SEB_SALE = 107;

	public const int RESCOM_SEB_FRONT = 108;

	public const int RESCOM_SEB_APPLY_FRAME = 109;

	public const int RESCOM_SEB_NUM_S_03 = 110;

	public const int RESCOM_SEB_NUM_M_02_RED = 111;

	public const int RESCOM_SEB_NUM_RED = 112;

	public const int RESCOM_SEB_FUKIDASHI_BACK_2 = 113;

	public const int RESCOM_SEB_HOME = 114;

	public const int RESCOM_SEB_RESEARCH_ICON = 115;

	public const int RESCOM_SEB_NO_TARGET = 116;

	public const int RESCOM_SEB_LV_MINI = 117;

	public const int RESCOM_SEB_ITEM_SLOT_MINI = 118;

	public const int RESCOM_SEB_SEASON_AFFINITY = 119;

	public const int RESCOM_SEB_SEASON_STRS = 120;

	public const int RESCOM_SEB_NUM_RED_X2 = 121;

	public const int RESCOM_SEB_MONEY_HP = 122;

	public const int RESCOM_SEB_BOKAN = 123;

	public const int RESCOM_SEB_GET_L = 124;

	public const int RESCOM_SEB_EFFECT_00 = 125;

	public const int RESCOM_SEB_CHARA_WAIT_LEFT = 126;

	public const int RESCOM_SEB_CHARA_WAIT_FRONT = 127;

	public const int RESCOM_SEB_UPPER_UNDER_AFFINITY = 128;

	public const int RESCOM_SEB_MISSION_BUTTON = 129;

	public const int RESCOM_SEB_MISSION_GAUGE = 130;

	public const int RESCOM_SEB_MISSION_FRAME = 131;

	public const int RESCOM_SEB_MISSION = 132;

	public const int RESCOM_SEB_NUM_M_03 = 133;

	public const int RESCOM_SEB_CANCEL_BUTTON_S = 134;

	public const int RESCOM_SEB_LIMIT_UP = 135;

	public const int RESCOM_SEB_LOCK_MINI = 136;

	public const int RESCOM_SEB_RESEARCHER_MARK = 137;

	public const int RESCOM_SEB_SHORTAGE = 138;

	public const int RESCOM_SEB_COCO = 139;

	public const int RESCOM_SEB_EVENT_CHARAS = 140;

	public const int RESCOM_SEB_BG_NORMAL = 141;

	public const int RESCOM_SEB_HELP_00 = 142;

	public const int RESCOM_SEB_NUM_S_02_BLUE_X2 = 143;

	public const int RESCOM_SEB_CURRENCY_TYPE = 144;

	public const int RESCOM_SEB_INTERVAL_BONUS = 145;

	public const int RESCOM_SEB_MAX_MINI = 146;

	public const int RESCOM_SEB_DIALOG_BUTTON = 147;

	public const int RESCOM_SEB_AFFINITY_HEART = 148;

	public const int RESCOM_SEB_RESEARCH = 149;

	public const int RESCOM_SEB_NUM18 = 999;

	public const int RESGAME_SEB_SELECT_FRAME = 0;

	public const int RESGAME_SEB_BACK_ALPHA = 1;

	public const int RESGAME_SEB_BUILD_BUTTON = 2;

	public const int RESGAME_SEB_EXPAND_ARROW = 3;

	public const int RESGAME_SEB_POPUP = 4;

	public const int RESGAME_SEB_AREA_CURSOR = 5;

	public const int RESGAME_SEB_EXTEND = 6;

	public const int RESGAME_SEB_CUSTOMER_LVUP_FRAME = 7;

	public const int RESGAME_SEB_PRESENT_BOX = 8;

	public const int RESGAME_SEB_EXCLAMATION_MARK = 9;

	public const int RESGAME_SEB_FLARE = 10;

	public const int RESGAME_SEB_FLOOR_LABEL = 11;

	public const int RESGAME_SEB_FLOOR_BUTTON = 12;

	public const int RESGAME_SEB_BUILD_BUTTON_01 = 13;

	public const int RESGAME_SEB_SELECT_ROUTE_BUTTON = 14;

	public const int RESGAME_SEB_MAIL = 15;

	public const int RESGAME_SEB_MONTHLY_REPORT_BG = 16;

	public const int RESGAME_SEB_SEASON_BG = 17;

	public const int RESGAME_SEB_MINI_BUTTON = 18;

	public const int RESGAME_SEB_PASSENGER_NUM = 19;

	public const int RESGAME_SEB_GAME_SPEED_BUTTON = 20;

	public const int RESGAME_SEB_VISITOR_LIST = 21;

	public const int RESGAME_SEB_LV = 22;

	public const int RESGAME_SEB_LEVEL_UP_MINI = 23;

	public const int RESGAME_SEB_EFFECT_00 = 24;

	public const int RESGAME_SEB_COMPLETE = 25;

	public const int RESGAME_SEB_INFLUENCE_EFFECT = 26;

	public const int RESGAME_SEB_INFLUENCE_UP = 27;

	public const int RESGAME_SEB_INFLUENCE_DOWN = 28;

	public const int RESGAME_SEB_PARAM_STR = 29;

	public const int RESGAME_SEB_SOLD_OUT = 30;

	public const int RESGAME_SEB_DEBUG = 31;

	public const int RESGAME_SEB_MONEY_JUMP = 32;

	public const int RESGAME_SEB_CUSTOMER_STATE = 33;

	public const int RESGAME_SEB_NUM_PLATFORM = 34;

	public const int RESGAME_SEB_REWARD_GAUGE = 35;

	public const int RESGAME_SEB_REWARD_ICON = 36;

	public const int RESGAME_SEB_COLLECT_FUKIDASHI = 37;

	public const int RESGAME_SEB_TIME_GAUGE = 38;

	public const int RESGAME_SEB_POINT_GET_BG = 39;

	public const int RESGAME_SEB_ITEM_GET = 40;

	public const int RESGAME_SEB_ITEM_GET_FRAME = 41;

	public const int RESGAME_SEB_NARROW = 42;

	public const int RESGAME_SEB_RETURN_REASON = 43;

	public const int RESGAME_SEB_FARE_UP = 44;

	public const int RESGAME_SEB_FARE_UP_FRAME = 45;

	public const int RESGAME_SEB_FARE_UP_PLATFORM = 46;

	public const int RESGAME_SEB_FARE_UP_ALL = 47;

	public const int RESGAME_SEB_CLEANING = 48;

	public const int RESGAME_SEB_ITEM_LABEL = 49;

	public const int RESGAME_SEB_POPULATION_GAUGE = 50;

	public const int RESGAME_SEB_UP = 51;

	public const int RESGAME_SEB_WICKET_OPEN = 52;

	public const int RESGAME_SEB_WICKET_CLOSE = 53;

	public const int RESGAME_SEB_FIND_NEW_RESEARCH = 54;

	public const int RESGAME_SEB_DIR_ARROW = 55;

	public const int RESGAME_SEB_LOCATION_AFFINITY = 56;

	public const int RESGAME_SEB_EXPAND_AREA_NUM_FRAME = 57;

	public const int RESGAME_SEB_EXPAND_END_EFFECT = 58;

	public const int RESGAME_SEB_AFFINITY_BALL = 59;

	public const int RESGAME_SEB_FEVER_GAUGE_00 = 60;

	public const int RESGAME_SEB_FEVER_BUTTON = 61;

	public const int RESGAME_SEB_FEVER_METER = 62;

	public const int RESGAME_SEB_FEVER_EFFECT_00 = 63;

	public const int RESGAME_SEB_FEVER_EFFECT_01 = 64;

	public const int RESGAME_SEB_FULL = 65;

	public const int RESGAME_SEB_TUTORIAL_FRAME = 66;

	public const int RESGAME_SEB_VIP = 67;

	public const int RESGAME_SEB_VIP_BUTTON = 68;

	public const int RESGAME_SEB_FRONT_CUT_BUTTON = 69;

	public const int RESBODY_SEB_WAIT_UP = 0;

	public const int RESBODY_SEB_WAIT_RIGHT = 1;

	public const int RESBODY_SEB_WAIT_DOWN = 2;

	public const int RESBODY_SEB_WAIT_LEFT = 3;

	public const int RESBODY_SEB_WALK_UP = 4;

	public const int RESBODY_SEB_WALK_RIGHT = 5;

	public const int RESBODY_SEB_WALK_DOWN = 6;

	public const int RESBODY_SEB_WALK_LEFT = 7;

	public const int RESBODY_SEB_SIT_UP = 8;

	public const int RESBODY_SEB_FACE_CLIP_UP = 12;

	public const int RESBODY_SEB_JUMP_UP = 16;

	public const int RESBODY_SEB_CATCH_UP = 20;

	public const int RESBODY_SEB_SMILE_UP = 24;

	public const int RESBODY_SEB_SURPRISE_UP = 28;

	public const int RESBODY_SEB_PASS_TICKET_UP = 32;

	public const int RESBODY_SEB_GET_TICKET_UP = 36;

	public const int RESBODY_SEB_BUY_UP = 40;

	public const int RESBODY_SEB_DANCE_UP = 44;

	public const int RESFUKIDASHI_SEB_FUKIDASHI = 0;

	public const int RESCHIP_IMG_WALL_00 = 300;

	public const int RESCHIP_SEB_ENTRANCE_WALL = 25;

	public const int RESCHIP_SEB_ENTRANCE_WALL_WOOD = 306;

	public const int RESCHIP_SEB_WALL_00 = 300;

	public const int RESCHIP_SEB_WALL_01 = 301;

	public const int RESCHIP_SEB_FENCE_01 = 302;

	public const int RESCHIP_SEB_BACK_WALL = 303;

	public const int RESCHIP_SEB_FENCE_08 = 304;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_OPEN_UP = 352;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_CLOSE_UP = 353;

	public const int RESCHIP_SEB_CONSTRUCT = 400;

	public const int RESTRAIN_SEB_DOOR_OPEN_LEFT_0 = 3;

	public const int RESTRAIN_SEB_DOOR_CLOSE_LEFT_0 = 6;

	public const int RESTRAIN_SEB_PANTOGRAPH = 9;

	public const int RESTRAIN_SEB_LIGHT = 11;

	public const int RESTRAIN_SEB_LIGHT_OPEN_LEFT_0 = 12;

	public const int RESTRAIN_SEB_LIGHT_CLOSE_LEFT_0 = 15;

	public const int RESGADGET_IMG_TICKET = 0;

	public const int RESSOUND_SND_BGM_CALM = 0;

	public const int RESSOUND_SND_BGM_UPPER = 1;

	public const int RESSOUND_SND_BGM_MAIN_A = 2;

	public const int RESSOUND_SND_BGM_MAIN_B = 3;

	public const int RESSOUND_SND_BGM_TITLE_MAE = 4;

	public const int RESSOUND_SND_BGM_TITLE_USHIRO = 5;

	public const int RESSOUND_SND_JINGLE_DEPARTURE = 6;

	public const int RESSOUND_SND_JINGLE_FANFARE_MAE = 7;

	public const int RESSOUND_SND_JINGLE_FANFARE_USHIRO = 8;

	public const int RESSOUND_SND_JINGLE_HAPPY = 9;

	public const int RESSOUND_SND_JINGLE_SAD = 10;

	public const int RESSOUND_SND_SE_CHIN_CHIN = 11;

	public const int RESSOUND_SND_SE_CROSSING_A = 12;

	public const int RESSOUND_SND_SE_CROSSING_B = 13;

	public const int RESSOUND_SND_SE_CROSSING_C = 14;

	public const int RESSOUND_SND_SE_DOOR_OPEN = 15;

	public const int RESSOUND_SND_SE_PASSING = 16;

	public const int RESSOUND_SND_SE_SL_WHISTLE = 17;

	public const int RESSOUND_SND_SE_WHISTLE_A = 18;

	public const int RESSOUND_SND_SE_WHISTLE_B = 19;

	public const int RESSOUND_SND_SE_1_DO_SP = 20;

	public const int RESSOUND_SND_SE_BIRD_OH = 21;

	public const int RESSOUND_SND_SE_BU = 22;

	public const int RESSOUND_SND_SE_CAPSTONE_B_HP = 23;

	public const int RESSOUND_SND_SE_DECIDE = 24;

	public const int RESSOUND_SND_SE_HEAL = 25;

	public const int RESSOUND_SND_SE_KIRAN1 = 26;

	public const int RESSOUND_SND_SE_KIRAN2 = 27;

	public const int RESSOUND_SND_SE_MISS = 28;

	public const int RESSOUND_SND_SE_SECCHI = 29;

	public const int RESSOUND_SND_SE_TEKKYO = 30;

	public const int RESSOUND_END = 31;

	public const int RESSOUND_SND_SE01 = 11;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static readonly int[] SE_USAGES;

	public static readonly string[][] SOUND_FILENAMES;

	public static readonly int[] CURRENCY_ICONS;

	public Map map_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	private AppData()
		: base(existAutoSave: false)
	{
	}

	public static int Random()
	{
		return 0;
	}

	public static int Random(int n)
	{
		return 0;
	}

	private void Init()
	{
	}

	public new static AppData GetInstance()
	{
		return null;
	}

	public void InitImageAtlas(bool clearHint)
	{
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public bool IsTopForm(int formId)
	{
		return false;
	}

	public bool IsTopSubForm(int subFormType)
	{
		return false;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public void DrawHorizontalMeter(Graphics g, int sebId, int x, int y, int ratio)
	{
	}

	public void DrawHorizontalMeter(Graphics g, int sebId, int x, int y, int ratio, int gaugeAnchor)
	{
	}

	public void DrawHorizontalRedZoneMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int redZoneRatio)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame)
	{
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame, int gaugeAnchor)
	{
	}

	public void DrawVerticalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame, int gaugeAnchor)
	{
	}

	public void PlayBgm(int bgm)
	{
	}

	public void StopBgm(int bgm)
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public void StopSe(int se)
	{
	}

	public void StopAllSe()
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public void InitGameData()
	{
	}

	public void ShareGameData()
	{
	}

	public bool NewGame(int mapDataId, bool firstGame)
	{
		return false;
	}

	public static void DrawShadedBox(Graphics g, int x, int y, int w, int h, int borderColor, int bgColor, int shadeColor)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public void DrawSebFlip(Graphics g, int x, int y, ResourceManager res, int sebId, int frame, int flipmode)
	{
	}

	public int GetPriority()
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem(byte[] data = null)
	{
		return false;
	}

	public override void OnSaveSystem()
	{
	}

	private object[][] GetDataList()
	{
		return null;
	}

	private object[][] GetShareDataList()
	{
		return null;
	}

	public void LoadShareData()
	{
	}

	public void LoadGame(int slot, byte[] data = null)
	{
	}

	private void DeserializeHumanFinal()
	{
	}

	public void OnGameLoaded()
	{
	}

	public override void OnSaveGame(bool auto)
	{
	}

	private void _saveGame()
	{
	}

	private void DeserializeData(object[][] dataList, Property property, bool share)
	{
	}

	private void SerializeData(object[][] dataList, Property property, bool share)
	{
	}

	private byte[] SerializeImageAtlas()
	{
		return null;
	}

	public static string LT(string text)
	{
		return null;
	}

	public static string LT(string text, long arg)
	{
		return null;
	}

	public static string LT(string text, string arg)
	{
		return null;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public static string YEN(long value)
	{
		return null;
	}

	public static string YEN(long value, bool comma)
	{
		return null;
	}

	public static string YEN(string text, long value)
	{
		return null;
	}

	public static string YEN(string text, long value, bool comma)
	{
		return null;
	}

	internal static string Comma(long value)
	{
		return null;
	}

	public static string Unit(long value, bool cs)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public void DrawScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha = 255)
	{
	}

	public void DrawHorizontalScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha)
	{
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h)
	{
		return null;
	}

	public static int[] SetOffsetPos(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h, int anchor)
	{
		return null;
	}

	public static void FillRectWithFinger(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static string GetRightAlingNumString(int num, int columnMax)
	{
		return null;
	}

	public static int GetFig(long value)
	{
		return 0;
	}

	public static int GetFigNumber(int value, int fig)
	{
		return 0;
	}

	public static long GetFigNumber(long value, int fig)
	{
		return 0L;
	}

	public void ResourceReDownload()
	{
	}

	public static float Log10(float value)
	{
		return 0f;
	}

	public static double Pow(int x, int y)
	{
		return 0.0;
	}

	public bool PopForms(int num)
	{
		return false;
	}

	public static void DrawBox3(Graphics g, int x, int y, int width, int height, int[] borderColors, int bgColor)
	{
	}

	public static void DrawTextBox(Graphics g, string str, int textColor, int centerX, int y, int width, int[] borderColors, int bgColor)
	{
	}

	public static void DrawRotateImage(Graphics g, Image image, int dx, int dy, int sx, int sy, int width, int height, int angle, int quality)
	{
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int width, int height)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int scale)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int scale)
	{
	}

	public void ReserveAutoSave()
	{
	}

	public bool IsReservedAutoSave()
	{
		return false;
	}

	public void RemoveSubForm(int subFormType)
	{
	}

	public void RemoveSubForm(int subFormType, SubForm notRemoveSubForm)
	{
	}

	public bool PopAllSubForms()
	{
		return false;
	}

	public bool IsCheatApk()
	{
		return false;
	}

	public static string GetCountry()
	{
		return null;
	}

	public static bool IsJp()
	{
		return false;
	}

	public static bool IsJapaneseStyle()
	{
		return false;
	}

	public static bool IsSC()
	{
		return false;
	}

	public static bool IsAmazon()
	{
		return false;
	}

	public void BitOn(int flag)
	{
	}

	public void BitOff(int flag)
	{
	}

	public bool Check(int flag)
	{
		return false;
	}

	public void DrawWindow(Graphics g, int type, string title, int ofy = 0, int alpha = 255, int flag = 0)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S, int center)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public void UpdateCharacterDebut()
	{
	}

	public int ChooseSpecialCharacter()
	{
		return 0;
	}

	public int ChooseCharacter(int routeId = -1)
	{
		return 0;
	}

	public void UpdateCharasCurrentNum()
	{
	}

	private int GetCurrentCharasNum(int charaId)
	{
		return 0;
	}

	public Human CreateHuman(Map map)
	{
		return null;
	}

	public Human CreateHuman(Map map, int charaIndex)
	{
		return null;
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertZSortNum(int id, int res, int depth, int seb, int x, int y, string value, int anchor)
	{
	}

	public void InsertZSortGauge(int id, int res, int depth, int seb, int x, int y, int rate, bool horizontal = true)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer, int alpha)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer, int alpha, int color)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int w, int h, int sx, int sy, int swidth, int sheight, int layer, int alpha, int color)
	{
	}

	public void Zsort()
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void DrawZSortObjects(Graphics g)
	{
	}

	public void DrawZSortObjectDepths(Graphics g)
	{
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int DrawNumImage(Graphics g, long value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, string value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, long value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, string value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageWidth(long value, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageWidth(string value, int seb, int scale = 100)
	{
		return 0;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public long GetMoney()
	{
		return 0L;
	}

	public long AddMoney(int add, bool records = true)
	{
		return 0L;
	}

	public long SubMoney(long sub, bool records = true)
	{
		return 0L;
	}

	public bool CheckMoney(long price)
	{
		return false;
	}

	public int GetPoint()
	{
		return 0;
	}

	public int AddPoint(int add, bool record = true)
	{
		return 0;
	}

	public int SubPoint(int sub)
	{
		return 0;
	}

	public bool CheckPoint(long point)
	{
		return false;
	}

	public int AddCoin(int add)
	{
		return 0;
	}

	public int SubCoin(int sub)
	{
		return 0;
	}

	public bool CheckCoin(int coin)
	{
		return false;
	}

	public bool CheckCost(int cost, int currency)
	{
		return false;
	}

	public void PayCost(int cost, int currency, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public bool PayCost(int cost, int currency)
	{
		return false;
	}

	public int GetLastQueueIndex(Map map, int deck, int xi, int yi, int type)
	{
		return 0;
	}

	public int GetLastQueueIndex(Map map, int floor, int xi, int yi, int type, Human exclude)
	{
		return 0;
	}

	public int[] GetOrderPosition(Map map, int floor, int xi, int yi, int dir, int index, Human human)
	{
		return null;
	}

	public int AddTicket(int add)
	{
		return 0;
	}

	public long SubTicket(int sub)
	{
		return 0L;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public void DrawCursorRect(Graphics g, int x, int y, int width, int height, int frame)
	{
	}

	public void DrawFukidashi(Graphics g, int x, int y, int width, int height, int edge, int textAnchor, bool flipEdge = false, int textLeftMargin = 0)
	{
	}

	public void DrawFukidashi(Graphics g, string str, int color, int x, int y, int width, int height, int edge, int textAnchor, bool flipEdge = false, int textLeftMargin = 0)
	{
	}

	private int[][] GetFukidashiSprites()
	{
		return null;
	}

	public void DrawFukidashiImg(Graphics g, int fukidashiID, int x, int y)
	{
	}

	public void DrawFukidashiImg(Graphics g, string str, int x, int y, int color = -15972869)
	{
	}

	public void DrawChara(Graphics g, int x, int y, int sebId, int frame, Character chara, int scale = 100)
	{
	}

	public void DrawChara(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, Character chara, int scale = 100, int gadgetId = -1)
	{
	}

	public void DrawHumanImg(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100, int gadgetId = -1)
	{
	}

	public void DrawEventChara(Graphics g, int x, int y, Character chara, bool flip = false)
	{
	}

	public void DrawCar(Graphics g, int x, int y, int sebId, int frame, int car, int scale = 100)
	{
	}

	public void DrawCar(Graphics g, int x, int y, int sebId, int frame, CarModel car, int scale = 100)
	{
	}

	public string Replace(string text, string args)
	{
		return null;
	}

	public void DrawNumberCircle(Graphics g, int x, int y, int num, int scale = 100)
	{
	}

	public void DrawMailIcon(Graphics g, bool always = false)
	{
	}

	public void DrawGameSpeedButton(Graphics g)
	{
	}

	private bool CheckTerm(int id)
	{
		return false;
	}

	private bool CheckTerm(int[][] script)
	{
		return false;
	}

	public bool CheckTerm(int[] scr)
	{
		return false;
	}

	public bool IsFirstExecEvent(int id)
	{
		return false;
	}

	public bool IsExecutedEvent(int id)
	{
		return false;
	}

	public FormBase ExecEvent()
	{
		return null;
	}

	public FormBase ExecEvent(int id, int[] argi = null, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public FormBase ExecuteScript(int[][] script, int[] argi = null, int line = 0, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public FormBase ExecuteScript(int[] scr, string arg = "", int charaIndex = -1)
	{
		return null;
	}

	public void ExecDelayEvent(int id)
	{
	}

	public string MakeFloorStr(Map map, int floor, string fixStr)
	{
		return null;
	}

	public void AddCustomerLevelUpPopup(int charaDataId)
	{
	}

	public void UpdateCustomerLevelUpPopup()
	{
	}

	public void DrawCustomerLevelUpPopup(Graphics g)
	{
	}

	public void AddFareUpPopup(int platformNo, int fare)
	{
	}

	public void UpdateFareUpPopup()
	{
	}

	public void DrawFareUpPopup(Graphics g)
	{
	}

	public void AddPresentPopup(Building building)
	{
	}

	public void UpdatePresentPopup()
	{
	}

	public void DrawPresentPopup(Graphics g, int offX, int offY)
	{
	}

	public void AddErrorLog(string log)
	{
	}

	public bool IsNight()
	{
		return false;
	}

	public bool IsBusinessHour()
	{
		return false;
	}

	public int GetMonth()
	{
		return 0;
	}

	public int GetHour()
	{
		return 0;
	}

	public int GetMinute()
	{
		return 0;
	}

	public void FetchServerTime(string host)
	{
	}

	public int GetRealDayOfWeek()
	{
		return 0;
	}

	public int GetRealMonth()
	{
		return 0;
	}

	public int GetRealDay()
	{
		return 0;
	}

	public int GetRealDay(long timeMillis)
	{
		return 0;
	}

	public int GetAddTime()
	{
		return 0;
	}

	private int GetAddTimeRate()
	{
		return 0;
	}

	public int GetTimeZone()
	{
		return 0;
	}

	public int AddPopulation(int num, bool addMoveNum = true)
	{
		return 0;
	}

	public void AllInit()
	{
	}

	public bool SaveDataExists(int slot)
	{
		return false;
	}

	public ResourceManager GetResourceManager(int res)
	{
		return null;
	}

	public SeasonBonusData SearchSeasonBonus(int season, int type)
	{
		return null;
	}

	private int GetSeasonBonusGain(SeasonBonusData seasonBonus, int value)
	{
		return 0;
	}

	public void CollectRent()
	{
	}

	public void CollectReward(int type, bool quiet = false)
	{
	}

	private void AddCollectFukidashi(int type, int value, int floor, int xi, int yi, int depth, int modelId)
	{
	}

	public void UpdateCollectFukidashi()
	{
	}

	public void DrawCollectFukidashi(int offX, int offY, int loopCounter)
	{
	}

	public int GetFoundRouteNum(int mapDataId)
	{
		return 0;
	}

	public Building ChooseBestFacility(Vector<Building> facilities, Character chara, Building lastFacility)
	{
		return null;
	}

	public void InitTargetCustomerSlot()
	{
	}

	public bool IsTargetCustomer(int charaId)
	{
		return false;
	}

	public void AttachTargetCustomer(int charaId, int index)
	{
	}

	public void DetachTargetCustomer(int index)
	{
	}

	public int GetTargetCustomerId(int index)
	{
		return 0;
	}

	public int GetTargetCustomerMonth(int charaId)
	{
		return 0;
	}

	public void AddTargetCustomersMonth(int value)
	{
	}

	public int[] MakeRecommendedTargetCustomerIds()
	{
		return null;
	}

	public bool CompareTargetCustomerIds(int[] charaIds)
	{
		return false;
	}

	public void OpenFloor(int floor)
	{
	}

	public int CountSubFormNum()
	{
		return 0;
	}

	public void UpdateRanking()
	{
	}

	public void UpdateMapHighscore(int mapDataId, int score)
	{
	}

	public int GetMapHighscore(int mapDataId)
	{
		return 0;
	}

	public int GetMapRank(int mapDataId)
	{
		return 0;
	}

	public int GetCurrentMapRank()
	{
		return 0;
	}

	public int GetCurrentMapHighscore()
	{
		return 0;
	}

	public int GetMapLastProfits(int mapDataId)
	{
		return 0;
	}

	public int GetCurrentMapDataId()
	{
		return 0;
	}

	public void DecideMapLastProfitsRandomRate()
	{
	}

	public int TotalOtherMapLastProfits(int rate = 100)
	{
		return 0;
	}

	public int GetMapRestartBillingItemId(int mapDataId)
	{
		return 0;
	}

	public string GetMapRestartBillingPrice(int mapDataId)
	{
		return null;
	}

	public string GetMapRestartCoinPrice(int mapDataId)
	{
		return null;
	}

	public int CountItemTypeNum()
	{
		return 0;
	}

	public void AddRoutePoint(int point)
	{
	}

	public int GetNextPopulation()
	{
		return 0;
	}

	public int GetPopulationRate()
	{
		return 0;
	}

	public int GetPopulationToTownLevelUp()
	{
		return 0;
	}

	public void LevelTownUp()
	{
	}

	private int AddChipModelStocks(int num)
	{
		return 0;
	}

	public int GetCustomerMaxLevel()
	{
		return 0;
	}

	public int TotalProperty()
	{
		return 0;
	}

	public int CountResidents()
	{
		return 0;
	}

	public void ExecNotEnoughEvent(int currency)
	{
	}

	public bool IsSeason(int season)
	{
		return false;
	}

	public bool IsRankIn(int rank)
	{
		return false;
	}

	public RankingData GetRankingData(int rank)
	{
		return null;
	}

	public string GetStationName(int mapDataId)
	{
		return null;
	}

	public string GetCurrentStationName()
	{
		return null;
	}

	public void SetStationName(int mapDataId, string name)
	{
	}

	public Property GetSysGame(int mapDataId)
	{
		return null;
	}

	public void ShowStationNameInputPanel(int mapDataId)
	{
	}

	public void ShowTrainSetNameInputPanel(TrainSet trainSet)
	{
	}

	private void InitMenuState()
	{
	}

	public void OpenMenu(int menu, bool newMark = true)
	{
	}

	public bool IsMenuOpen(int menu)
	{
		return false;
	}

	public void DeleteSubMenuNew(int menu)
	{
	}

	public int GetSubMenuNewNum(int mainMenu)
	{
		return 0;
	}

	public bool IsMainMenuNew(int menu)
	{
		return false;
	}

	public bool IsSubMenuNew(int menu)
	{
		return false;
	}

	public bool IsCostSale(int costType)
	{
		return false;
	}

	public bool IsSubMenuSale(int menu)
	{
		return false;
	}

	public void UpdateFareRange()
	{
	}

	public int GetSeason()
	{
		return 0;
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void DeleteNew(BaseData[] data)
	{
	}

	public bool IsSubscriptionHighspeedMode()
	{
		return false;
	}

	public bool IsBoughtHighspeedMode()
	{
		return false;
	}

	public bool IsHighspeedModeOpen()
	{
		return false;
	}

	public bool IsRentalHighspeedMode()
	{
		return false;
	}

	public void RentHighspeedMode()
	{
	}

	public void ReturnHighspeedMode()
	{
	}

	public bool IsAdEnabled()
	{
		return false;
	}

	public long GetAdElapsedTimeMillis()
	{
		return 0L;
	}

	public bool IsReviewed()
	{
		return false;
	}

	public bool HasReviewedCoinGotten()
	{
		return false;
	}

	public static long GetTimeMillis()
	{
		return 0L;
	}

	public long GetPlayTime()
	{
		return 0L;
	}

	public AffinityData SearchChipModelAffinity(int modelId1, int modelId2)
	{
		return null;
	}

	public bool CheckChipModelAffinity(int modelId1, int modelId2)
	{
		return false;
	}

	public int GetYear()
	{
		return 0;
	}

	public void AddYear(int year)
	{
	}

	public void SubYear(int year)
	{
	}

	public int GetGroundUnderAffinity(RouteData route)
	{
		return 0;
	}

	public int GetGroundUnderAffinity(int carModelId, bool isMetroRoute, bool isUnderground, bool checkRoute, bool checkFloor)
	{
		return 0;
	}

	public int GetGroundUnderAffinity(int carModelId, int platformNo)
	{
		return 0;
	}

	public int[] GetGroundUnderAffinities(int[] carModelIds, int platformNo, bool checkRoute, bool checkFloor)
	{
		return null;
	}

	public Image GetImage(Seb seb, int frame)
	{
		return null;
	}

	public int GetTownLevel()
	{
		return 0;
	}

	public int GetMainMenu(int subMenu)
	{
		return 0;
	}

	public Vector MakeItemList(bool equipmentOnly)
	{
		return null;
	}

	public Vector<MapTextData> MakeMapTextVector(int[] mapTexts, int termYear)
	{
		return null;
	}

	public bool CheckWall(MapChip chip, MapChip neighborChip, int dir)
	{
		return false;
	}

	public void ChangeResolution()
	{
	}

	public bool SupportsResolutionChange()
	{
		return false;
	}

	public void ChangeHumanDrawCut()
	{
	}

	public Vector<int> MakeAppliedTraderIds(Building building)
	{
		return null;
	}

	private void InitBuildHistory()
	{
	}

	public void AddBuildHistory(int chipModelId)
	{
	}

	public bool IsEventCut()
	{
		return false;
	}

	public Vector MakeLevelUnlockableCharacters(Character[] characters)
	{
		return null;
	}

	public void ChangeMapChipResource(int season)
	{
	}

	public void ConfigForWeakDrawDevice()
	{
	}

	public bool IsPortrait()
	{
		return false;
	}

	public bool IsLandscape()
	{
		return false;
	}

	public bool HasGP()
	{
		return false;
	}

	public void ChangeViewport()
	{
	}

	public void Update24Ad()
	{
	}

	public int GetHighspeedModeRentalPrice()
	{
		return 0;
	}

	public static int GetBuildCoinPrice(long moneyPrice)
	{
		return 0;
	}

	public int GetCoinPrice()
	{
		return 0;
	}

	public int GetCoinPrice(int num)
	{
		return 0;
	}

	public int GetMoneyProxyCoin(int money)
	{
		return 0;
	}

	public int GetPointProxyCoin(int point)
	{
		return 0;
	}
}
