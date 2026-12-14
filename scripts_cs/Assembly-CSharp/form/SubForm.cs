using System;
using System.Collections.Generic;
using System.Diagnostics;
using data;
using ext.util;
using game;
using java.lang;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using system.form;

namespace form;

public class SubForm : MyFormBase, JRunnable
{
	private delegate void DialogRenderMethod(Graphics g, int x, int y);

	private delegate void EventInitMethod();

	private delegate bool EventUpdateMethod();

	private delegate void EventRenderMethod(Graphics g, int x, int y);

	private delegate void ScrollListElementRenderMethod(Graphics g, int index, int x, int y);

	public delegate void CameraMovedMethod();

	public delegate void PaidCostMethod(bool paid);

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_EVENT = 3;

	public const int TYPE_CONFIG = 4;

	public const int TYPE_MANUAL = 5;

	public const int TYPE_SAVE = 6;

	public const int TYPE_NEWS = 7;

	public const int TYPE_WAIT = 8;

	public const int TYPE_CLEARPOINT = 9;

	public const int TYPE_ENDING = 10;

	public const int TYPE_SAVE_MENU = 11;

	public const int TYPE_BUILD = 12;

	public const int TYPE_PURCHASE = 13;

	public const int TYPE_EXPAND = 14;

	public const int TYPE_ADD_FLOOR = 15;

	public const int TYPE_ITEM_SHOP = 16;

	public const int TYPE_COIN_SHOP = 17;

	public const int TYPE_BUILD_INFO = 18;

	public const int TYPE_CUSTOMER_INFO = 19;

	public const int TYPE_CUSTOMER_LIST = 20;

	public const int TYPE_MAP_SELECT = 21;

	public const int TYPE_MAP_SELECT_MENU = 22;

	public const int TYPE_TRAIN_SET_SELECT = 23;

	public const int TYPE_TRAIN_SET = 24;

	public const int TYPE_TRAIN_SET_CONFIRM = 25;

	public const int TYPE_TRAIN_PLACE = 26;

	public const int TYPE_ROUTE_SELECT = 27;

	public const int TYPE_RESEARCH = 28;

	public const int TYPE_RESEARCH_MENU = 29;

	public const int TYPE_BUILD_INVEST = 30;

	public const int TYPE_MAIL_BOX = 31;

	public const int TYPE_MAIL = 32;

	public const int TYPE_RESEARCHER_LEVEL_UP = 33;

	public const int TYPE_TRAIN_DEVELOP = 34;

	public const int TYPE_TRAIN_DEVELOP_CONFIRM = 35;

	public const int TYPE_TOWN_DEVELOP = 36;

	public const int TYPE_TOWN_DEVELOP_CONFIRM = 37;

	public const int TYPE_TARGET_CUSTOMER_SELECT = 38;

	public const int TYPE_CAMERA_MOVE = 39;

	public const int TYPE_CAR_PICTURE_BOOK = 40;

	public const int TYPE_BALANCE_REPORT = 41;

	public const int TYPE_MAP_LEVEL_UP = 42;

	public const int TYPE_YEARLY_REPORT = 43;

	public const int TYPE_NATIONAL_RANKING = 44;

	public const int TYPE_RECRUIT_SELECT = 45;

	public const int TYPE_ITEM_BUY = 46;

	public const int TYPE_ITEM_BOX = 47;

	public const int TYPE_ITEM_EQUIP = 48;

	public const int TYPE_HIGHSCORE = 49;

	public const int TYPE_MAP_LOAD = 50;

	public const int TYPE_TRADER_SELECT = 51;

	public const int TYPE_TRAIN_SET_APPLY = 52;

	public const int TYPE_MESSAGE_BOX = 53;

	public const int TYPE_SHOP_SELECT = 54;

	public const int TYPE_PLATFORM_SELECT = 55;

	public const int TYPE_RANKING_BONUS = 56;

	public const int TYPE_STATION_PROFITS = 57;

	public const int TYPE_SEASON_EVENT_SELECT = 58;

	public const int TYPE_SEASON_EVENT = 59;

	public const int TYPE_LOBI = 60;

	public const int TYPE_TOWN_DEVELOP_COMPLETE = 61;

	public const int TYPE_PAY_COST = 62;

	public const int TYPE_BACKGROUND_LOAD = 63;

	public const int TYPE_ENTRANCE_LOAD = 64;

	public const int TYPE_AFFINTY_LIST = 65;

	public const int TYPE_ITEM_BUY_NUM_SELECT = 66;

	public const int TYPE_ITEM_USE_NUM_SELECT = 67;

	public const int TYPE_FACILITY_LIST = 68;

	public int type_;

	private const int CONFIG_SOFT_L = 0;

	private const int CONFIG_SOFT_R = 1;

	private const int CONFIG_OFFSET = 2;

	private const int CONFIG_WINDOW_TYPE = 3;

	private static readonly int[][] configData_;

	public const int MENU_DEVELOP = 0;

	public const int MENU_MANAGE = 1;

	public const int MENU_ACTION = 2;

	public const int MENU_INFO = 3;

	public const int MENU_BUILD = 4;

	public const int MENU_EXPAND = 5;

	public const int MENU_ADD_AREA = 6;

	public const int MENU_RESEARCH = 7;

	public const int MENU_TRAIN_SET = 8;

	public const int MENU_ROUTE_SELECT = 9;

	public const int MENU_TARGET_CUSTOMER = 10;

	public const int MENU_ITEM_BOX = 11;

	public const int MENU_SHOP_SELECT = 12;

	public const int MENU_INSTALL_BONUS = 13;

	public const int MENU_LOBI_CHAT = 14;

	public const int MENU_CUSTOMER_LIST = 15;

	public const int MENU_CAR_PICTURE_BOOK = 16;

	public const int MENU_BALANCE_REPORT = 17;

	public const int MENU_SAVE = 18;

	public const int MENU_CONFIG = 19;

	public const int MENU_MANUAL = 20;

	public const int MENU_HIGHSCORE = 21;

	public const int MENU_TITLE = 22;

	public const int MENU_EXIT = 23;

	public const int MENU_MISSION = 24;

	public const int MENU_FACILITY_LIST = 25;

	public const int MENU_END = 26;

	private static readonly string[] MENU_STR;

	public static readonly int[] MENU_STATES;

	public static readonly int[] MAIN_MENU;

	public static readonly int[][] SUB_MENU;

	public bool untilActiveHide_;

	public int select_;

	private int select2_;

	private int select3_;

	private int oldSelect_;

	private int x_;

	private int y_;

	private int loopCounter_;

	private int loopCounter2_;

	private int frame_;

	private int frame2_;

	private int frame3_;

	private int focus_;

	private TextLayout textLay_;

	private TextLayout[] textLays_;

	private int[] menus_;

	private int[] subMenus_;

	private int scrollValue_;

	private int value1_;

	private int value2_;

	private int value3_;

	private int value4_;

	private int value5_;

	private int value6_;

	private long longValue1_;

	private int[] array1_;

	private int[] array2_;

	private int[][] doubleArray_;

	private int[][][] tripleArray_;

	private long[] longArray1_;

	private long[][][] longTripleArray_;

	private object[] objects_;

	private int processStep_;

	private GameObject[] gameObjects_;

	private int mode_;

	private bool bool1_;

	private bool bool2_;

	private bool bool3_;

	private bool[] boolArray_;

	private int winFlag_;

	private bool save_;

	private BillingForm billingForm_;

	private string text_;

	private string[] textAry_;

	private string[] textAry2_;

	private int textIdx_;

	private string[] selectButtons_;

	private string[][] textTable_;

	private string[][] textTable2_;

	private string[][][] textTables_;

	private int[][] layoutParams_;

	public int humanCharaIndex_;

	private Map map_;

	private MapData mapData_;

	public MapChip mapchip_;

	private ChipModel chipModel_;

	private Building building_;

	private Character chara_;

	public Platform platform_;

	private Train train_;

	private TrainSet trainSet_;

	public ExpandableArea expandableArea_;

	private CarModel carModel_;

	private ResearchData research_;

	private Researcher researcher_;

	private ItemData item_;

	private PopEventData popEvent_;

	private RankingData ranking_;

	private Mail mail_;

	private RouteData route_;

	public const int DIALOG_NORMAL = 0;

	public const int DIALOG_SIDE_CHARAS = 1;

	public const int DIALOG_GET_COIN = 2;

	public const int DIALOG_TRAIN_SET = 3;

	public const int DIALOG_RESEARCH = 4;

	public const int DIALOG_SPEED_UP = 5;

	public const int DIALOG_RANKING_BONUS = 6;

	public const int DIALOG_HIGH_SPEED_MODE = 7;

	public const int DIALOG_END = 8;

	private const int DLGID_PURCHASE_HIGHSPEED_MODE = 99;

	private const int DLGID_EXIT = 98;

	private const int DLGID_TRAIN_SET_CONFIRM = 97;

	private const int DLGID_BACK_NO_CAHNGE_TRAIN_SET = 96;

	private const int DLGID_SPEED_UP = 95;

	private const int DLGID_OPEN_RESEARCHER_SLOT = 94;

	private const int DLGID_LAYOFF = 93;

	private const int DLGID_INVEST_UNLOCK = 92;

	private const int DLGID_CHARA_LEVEL_UNLOCK = 91;

	private const int DLGID_RENEW = 90;

	private const int DLGID_RENEW_PAY = 89;

	private const int DLGID_HIGHSPEED_MODE_RENTAL = 88;

	private const int DLGID_24H_AD = 87;

	private const int DLGID_IOS_HIGHSPEED_MODE_BUY = 86;

	private DialogRenderMethod DialogRender;

	public const string ButtonHaiIIe = "いい";

	private const int DialogBoxWidth = 214;

	private const int DialogBoxHeight = 75;

	public int dialogType_;

	public string title_;

	public int dialogId_;

	public bool touchAnywhere_;

	public int charaId_;

	private const int DialogButtonW = 94;

	private const int DialogButtonH = 24;

	private int fontSize_;

	private int saveState_;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_UNHAPPY = 1;

	public const int EVENT_NEW_CUSTOMER = 2;

	public const int EVENT_PRESENT = 3;

	public const int EVENT_REMOVAL_REQUEST = 4;

	public const int EVENT_RESEARCH_COMPLETE = 5;

	public const int EVENT_OPENING = 6;

	public const int EVENT_BUILDING_LEVEL_UP = 7;

	public const int EVENT_RANKING_ACHIEVEMENT = 8;

	public const int EVENT_NEW_BUILDING = 9;

	public const int EVENT_NEW_TRAIN = 10;

	public const int EVENT_NEW_MAP = 11;

	public const int EVENT_GET = 12;

	public const int EVENT_RECRUIT = 13;

	public const int EVENT_USE_ITEM = 14;

	public const int EVENT_MOVE = 15;

	public const int EVENT_END = 16;

	private const int EventBgWidth = 230;

	private const int EventBgHeight = 130;

	private const int EventTextWipeLength = 40;

	private bool eventIsFullScreen_;

	private int eventType_;

	private string eventTitle_;

	private string eventText_;

	private int jingle_;

	private EventInitMethod EventInitializer;

	private EventUpdateMethod EventUpdater;

	private EventRenderMethod EventRender;

	private const int ResearchCompleteEventStepMain = 0;

	private const int ResearchCompleteEventStepGet = 1;

	private const int RESEVENT_SEB_CHARA_00 = 0;

	private const int RESEVENT_SEB_BG_HAPPY_00 = 1;

	private const int RESEVENT_SEB_BG_NORMAL_00 = 2;

	private const int RESEVENT_SEB_PAPER_STORM = 3;

	private const int RESEVENT_SEB_FRAME = 4;

	private const int RESEVENT_SEB_GET_L = 6;

	private const int RESEVENT_SEB_OPENING_EVENT_TAPE_CUT = 9;

	private const int RESEVENT_SEB_OPENING_EVENT_TEXT_BOX = 10;

	private const int RESEVENT_SEB_BG_OPENING_00 = 11;

	private ResourceManager resEvent_;

	public int arg1_;

	public int arg2_;

	public int wait_;

	public object arg_;

	private Image offscreen_;

	public long touchInvalidTime_;

	private Vector ary1_;

	private Vector ary2_;

	private Vector ary3_;

	private Vector ary4_;

	private Vector[] aryList_;

	private ScrollList scrollList_;

	private ScrollListElementRenderMethod ScrollListElementRender;

	private ScrollListElementRenderMethod ScrollListBgRedner;

	private int winType_;

	private int winW_;

	private int winH_;

	private const int BUILD_TAB_WIDTH = 44;

	private const int BUILD_TAB_HEIGHT = 19;

	private const int BUILD_BUTTON_WIDTH = 102;

	private const int BUILD_BUTTON_HEIGHT = 57;

	public const int EXPAND_TYPE_PLATFORM = 0;

	public const int EXPAND_TYPE_FLOOR = 1;

	public const int EXPAND_TYPE_END = 2;

	private static readonly string[] EXPAND_TYPE_NAMES;

	private static readonly string[] EXPAND_EXPLAINS;

	public const int ADD_FLOOR_MODE_NORMAL = 0;

	public const int ADD_FLOOR_MODE_USE_ITEM = 1;

	private static readonly int[][] AddFloorListBoxColors;

	private static readonly int[] AddFloorStrColors;

	private static readonly string[] ADD_FLOOR_TITLES;

	private static readonly string[] ADD_FLOOR_EXPLAINS;

	private const int CONFIG_QUALITY = 0;

	private const int CONFIG_ORIENTATION = 1;

	private const int CONFIG_RESOLUTION = 2;

	private const int CONFIG_DRAW_WALL = 3;

	private const int CONFIG_DRAW_FUKIDASHI_HUMAN = 4;

	private const int CONFIG_DRAW_FUKIDASHI_BUILD = 5;

	private const int CONFIG_INFO = 6;

	private const int CONFIG_HUMAN_DRAW_CUT_RATE = 7;

	private const int CONFIG_DRAW = 8;

	private const int CONFIG_AUTO_SAVE = 9;

	private const int CONFIG_EVENT_CUT = 10;

	private const int CONFIG_BGM = 11;

	private const int CONFIG_SE = 12;

	private const int CONFIG_END = 13;

	private static readonly string[] CONFIG_NAMES;

	private static readonly string[][] CONFIG_VALUE_NAMES;

	private static readonly int[] CONFIG_VALUES;

	private static readonly bool[] CONFIG_VALUE_REVERSE;

	private static readonly int[] CONFIG_VALUE_MAX;

	private const int NewsLines = 7;

	private string newsTitle_;

	private int page_;

	private int pagesNum_;

	private long RemovalRequestCost;

	private Vector<ItemData> itemList_;

	private const int ItemShopBoxWidth = 106;

	private const int ItemShopBoxHeight = 34;

	private const int CoinShopBoxWidth = 110;

	private const int CoinShopBoxHeight = 65;

	private long siteTouchBeginTime_;

	private string password_;

	private const int LevelLimitUpCoinCost = 23;

	private const int SelectButtonWidth = 80;

	private const int SelectButtonHeight = 80;

	public const int MapSelectMenuNewGame = 0;

	public const int MapSelectMenuContinue = 1;

	public const int MapSelectMenuRenew = 2;

	public const int MapSelectMenuRenewPay = 3;

	public const int MapSelectMenuNameEdit = 4;

	public const int MapSelectMenuNewMap = 5;

	private static readonly string[] MapSelectMenuStrs;

	private static readonly int[][] MapSelectMenuCharas;

	private int[] selectMenuList_;

	private const int InvestButtonW = 96;

	private const int InvestButtonH = 30;

	private const int ResearchMenuTrain = 0;

	private const int ResearchMenuBuild = 1;

	private const int ResearchMenuTown = 2;

	private const int ResearchMenuLevelUp = 3;

	private const int ResearchMenuChange = 4;

	private const int ResearchMenuLayoff = 5;

	private const int ResearcherLevelUpStepMain = 0;

	private const int ResearcherLevelUpStepSelectItem = 1;

	private const int ResearcherLevelUpStepDownEmptySlots = 2;

	private const int ResearcherLevelUpStepLaunchItem = 3;

	private const int ResearcherLevelUpStepThrowItem = 4;

	private const int ResearcherLevelUpStepAddExp = 5;

	private const int ResearcherLevelUpStepLevelUp = 6;

	private const int ResearcherLevelUpStepResetItemSlots = 7;

	private static readonly string[][][] RESEARCHER_LEVEL_UP_TEXTS;

	private const int RESEARCHER_LEVEL_UP_TEXT_MAIN = 0;

	private const int RESEARCHER_LEVEL_UP_TEXT_THROWING = 1;

	private const int RESEARCHER_LEVEL_UP_TEXT_LEVEL_UP = 2;

	private const int RESEARCHER_LEVEL_UP_TEXT_MAIN_NORMAL = 0;

	private const int RESEARCHER_LEVEL_UP_TEXT_MAIN_LEVEL_MAX = 1;

	private const int RESEARCHER_LEVEL_UP_TEXT_MAIN_NO_MORE_ITEM = 2;

	private static readonly string[] PERIOD_NAMES;

	private static readonly string[] BALANCE_RECORD_NAMES;

	private const int RECRUIT_MODE_ADDITIONAL = 0;

	private const int RECRUIT_MODE_CHANGE = 1;

	private const int ITEM_BUY_STEP_FADE_IN = 0;

	private const int ITEM_BUY_STEP_FADE_WAITING = 1;

	private const int ITEM_BUY_STEP_FADE_OUT = 2;

	private const int ITEM_EQUIP_STEP_FADE_IN = 0;

	private const int ITEM_EQUIP_STEP_FADE_WAITING = 1;

	private const int ITEM_EQIUP_STEP_FADE_OUT = 2;

	private const int CUSTOMER_LIST_MODE_READ_ONLY = 0;

	private const int CUSTOMER_LIST_MODE_TARGET_SELECT = 1;

	private const int CUSTOMER_LIST_MODE_LEVEL_UP_SELECT = 2;

	private const int CUSTOMER_INFO_MODE_VIEW = 0;

	private const int CUSTOMER_INFO_MODE_TARGET_SELECT = 1;

	private const int MAP_LOAD_STEP_SAVE = 0;

	private const int MAP_LOAD_STEP_FADE_OUT = 1;

	private const int MAP_LOAD_STEP_LOAD = 2;

	private const int MAP_LOAD_STEP_FADE_IN = 3;

	private const int HISTORY_SRC_MODEL = 0;

	private const int HISTORY_DST_MODEL = 1;

	private const int HISTORY_PRICE = 2;

	private const int HISTORY_CURRENCY = 3;

	private const int TRAIN_SET_APPLY_STEP_FADE_IN = 0;

	private const int TRAIN_SET_APPLY_STEP_WAITING = 1;

	private const int TRAIN_SET_APPLY_STEP_FADE_OUT = 2;

	private const int MESSAGE_BOX_STEP_FADE_IN = 0;

	private const int MESSAGE_BOX_STEP_WAITING = 1;

	private const int MESSAGE_BOX_STEP_FADE_OUT = 2;

	private const int ITEM_BOX_MODE_NORMAL = 0;

	private const int ITEM_BOX_MODE_EQUIP = 1;

	private const int ITEM_BOX_MODE_LEVEL_UP = 2;

	private const int SHOP_SELECT_TYPE_ITEM = 0;

	private const int SHOP_SELECT_TYPE_COIN = 1;

	private const int SHOP_SELECT_TYPE_END = 2;

	private const int SHOP_SELECT_MENU_SIZE = 100;

	private static readonly string[] SHOP_SELECT_MENU_NAMES;

	private static readonly int[][] SHOP_SELECT_GRADE_COLORS;

	private static readonly int[] SHOP_SELECT_CHARAS;

	private const string INVEST_CHECK_TIMING_TEXT = "毎月15:00に条件";

	private const string BUILD_DEVELOP_START_MESSAGE = "新しい施設\ufffd";

	private const string TRAIN_DEVELOP_START_MESSAGE = "新しい車両\ufffd";

	private const string TOWN_DEVELOP_START_MESSAGE = "周辺の開\ufffd";

	private const int RANKING_BONUS_SLIDE_INTERVAL = 5;

	private static readonly int[] RANKING_BONUS_ICON_SEBS;

	private const int CHECK_BOX_SLIDE_FRAME_LENGTH = 5;

	private const int SEASON_EVENT_STEP_CHARAS_COME_ON = 0;

	private const int SEASON_EVENT_STEP_SPECIAL_CHARA_COME_ON = 1;

	private CameraMovedMethod OnCameraMoved;

	private const int TARGET_CUSTOMER_STEP_NORMAL = 0;

	private const int TARGET_CUSTOMER_STEP_AUTO_CHANGE = 1;

	private const int AUTO_CHANGE_FRAME_LENGTH = 5;

	private PaidCostMethod OnPaidCost;

	private const int FACILITY_LIST_MODE_NORMAL = 0;

	private const int FACILITY_LIST_MODE_RENT = 1;

	private static readonly string[] FACILITY_LIST_TITLES;

	private int blurFrame_;

	private const int THTYPE_GIFT = 0;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private int threadType_;

	private long threadBeginTime_;

	private int threadFrame_;

	private string error_;

	private JThread th_;

	private string[] gift_;

	private const int WAIT = 0;

	private static Vector<string> tmpItemParamStrs_;

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public override string ToString()
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<int> MakeSubMenu(int mainMenu)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public static SubForm MakeDialog(string text, string buttons = "\ufffd", int defaultSelect = 0, string title = "メ\ufffd")
	{
		return null;
	}

	public static SubForm MakeDialog(int type, string text, string buttons = "\ufffd", int defaultSelect = 0, string title = "メ\ufffd", object arg = null)
	{
		return null;
	}

	public void InitDialog()
	{
	}

	public bool UpdateDialog()
	{
		return false;
	}

	public void DrawDialog(Graphics g)
	{
	}

	public static SubForm MakeTalkForm(int talkId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int talkId, int charaIndex, string arg = "")
	{
		return null;
	}

	public static SubForm MakeTalkForm(int charaIndex, string text, string arg)
	{
		return null;
	}

	private void InitTalk()
	{
	}

	private bool UpdateTalk()
	{
		return false;
	}

	private void DrawTalk(Graphics g)
	{
	}

	public static SubForm MakeEvent(int id, string arg = "", int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(int id, string title, string text, bool isFullScreen = false, string arg = "", int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(string eventData, string arg, int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeGetEvent(int type, int id, int num, bool save = false)
	{
		return null;
	}

	private void InitEvent()
	{
	}

	private bool UpdateEvent()
	{
		return false;
	}

	private void DrawEvent(Graphics g)
	{
	}

	private void InitConfig()
	{
	}

	private bool UpdateConfig()
	{
		return false;
	}

	private void DrawConfig(Graphics g)
	{
	}

	private void InitManual()
	{
	}

	private bool UpdateManual()
	{
		return false;
	}

	private void DrawManual(Graphics g)
	{
	}

	private void InitSave()
	{
	}

	private bool UpdateSave()
	{
		return false;
	}

	private void DrawSave(Graphics g)
	{
	}

	public static SubForm MakeNews(int id, string arg, Mail mail = null)
	{
		return null;
	}

	private void InitNews()
	{
	}

	private bool UpdateNews()
	{
		return false;
	}

	private void DrawNews(Graphics g)
	{
	}

	public static SubForm CreateWait(int wait)
	{
		return null;
	}

	private void InitWait()
	{
	}

	private bool UpdateWait()
	{
		return false;
	}

	private void DrawWait(Graphics g)
	{
	}

	private void AddMainMenu(int[] menus, bool clear = true)
	{
	}

	private void AddSubMenu(int[] menus, bool clear = true)
	{
	}

	private void AddMenu(ref int[] menus, int menuId)
	{
	}

	private void InitMainMenu()
	{
	}

	private bool UpdateMainMenu()
	{
		return false;
	}

	private void UpdateSoftLabel()
	{
	}

	private void DrawMainMenu(Graphics g)
	{
	}

	private void InitBuild()
	{
	}

	private bool UpdateBuild()
	{
		return false;
	}

	private void DrawBuild(Graphics g)
	{
	}

	public static SubForm CreateExpand(MapChip mapchip)
	{
		return null;
	}

	public static SubForm CreateExpand(int floor, int expandAreaId, bool addFloor)
	{
		return null;
	}

	private void InitExpand()
	{
	}

	private bool UpdateExpand()
	{
		return false;
	}

	private void DrawExpand(Graphics g)
	{
	}

	public static SubForm CreateAddFloor(int mode)
	{
		return null;
	}

	private void InitAddFloor()
	{
	}

	private bool UpdateAddFloor()
	{
		return false;
	}

	private void DrawAddFloor(Graphics g)
	{
	}

	private void InitItemShop()
	{
	}

	private bool UpdateItemShop()
	{
		return false;
	}

	private void DrawItemShop(Graphics g)
	{
	}

	private void InitCoinShop()
	{
	}

	private bool UpdateCoinShop()
	{
		return false;
	}

	private void DrawCoinShop(Graphics g)
	{
	}

	public static SubForm CreateBuildInfo(Building building)
	{
		return null;
	}

	public static SubForm CreateBuildInfo(MapChip chip)
	{
		return null;
	}

	public static SubForm CreateBuildInfo(ChipModel model)
	{
		return null;
	}

	private void InitBuildInfo()
	{
	}

	private bool UpdateBuildInfo()
	{
		return false;
	}

	private void DrawBuildInfo(Graphics g)
	{
	}

	public static SubForm CreateCustomerInfo(Character chara, int mode)
	{
		return null;
	}

	private void InitCustomerInfo()
	{
	}

	private bool UpdateCustomerInfo()
	{
		return false;
	}

	private void DrawCustomerInfo(Graphics g)
	{
	}

	public static SubForm CreateCustomerList(int mode)
	{
		return null;
	}

	private void InitCustomerList()
	{
	}

	private bool UpdateCustomerList()
	{
		return false;
	}

	private void DrawCustomerList(Graphics g)
	{
	}

	public static SubForm CreateMapSelect(bool save, bool firstGame)
	{
		return null;
	}

	private void InitMapSelect()
	{
	}

	private bool UpdateMapSelect()
	{
		return false;
	}

	private void DrawMapSelect(Graphics g)
	{
	}

	public static SubForm CreateMapSelectMenu(int mapDataId, int[] menus, bool save, bool firstGame)
	{
		return null;
	}

	private void InitMapSelectMenu()
	{
	}

	private bool UpdateMapSelectMenu()
	{
		return false;
	}

	private void DrawMapSelectMenu(Graphics g)
	{
	}

	private void InitTrainSetSelect()
	{
	}

	private bool UpdateTrainSetSelect()
	{
		return false;
	}

	private void DrawTrainSetSelect(Graphics g)
	{
	}

	public static SubForm CreateTrainSet(int depotIndex)
	{
		return null;
	}

	private void InitTrainSet()
	{
	}

	private bool UpdateTrainSet()
	{
		return false;
	}

	private void DrawTrainSet(Graphics g)
	{
	}

	public static SubForm CreateTrainSetConfirm(int beforeCarModelId, int afterCarModelId, int maxCarsNum, Vector cars, int changeIndex, TrainSet trainSet)
	{
		return null;
	}

	private void InitTrainSetConfirm()
	{
	}

	private bool UpdateTrainSetConfirm()
	{
		return false;
	}

	private void DrawTrainSetConfirm(Graphics g)
	{
	}

	public static SubForm CreateTrainPlace(TrainSet trainSet)
	{
		return null;
	}

	private void InitTrainPlace()
	{
	}

	private bool UpdateTrainPlace()
	{
		return false;
	}

	private void DrawTrainPlace(Graphics g)
	{
	}

	public static SubForm CreateRouteSelect(Platform platform)
	{
		return null;
	}

	private void InitRouteSelect()
	{
	}

	private bool UpdateRouteSelect()
	{
		return false;
	}

	private void DrawRouteSelect(Graphics g)
	{
	}

	private void InitResearch()
	{
	}

	private bool UpdateResearch()
	{
		return false;
	}

	private void DrawResearch(Graphics g)
	{
	}

	public static SubForm CreateResearchMenu(int slotIndex)
	{
		return null;
	}

	private void InitResearchMenu()
	{
	}

	private bool UpdateResearchMenu()
	{
		return false;
	}

	private void DrawResearchMenu(Graphics g)
	{
	}

	public static SubForm CreateBuildInvest(int researcherIndex)
	{
		return null;
	}

	private void InitBuildInvest()
	{
	}

	private bool UpdateBuildInvest()
	{
		return false;
	}

	private void DrawBuildInvest(Graphics g)
	{
	}

	private void InitMailBox()
	{
	}

	private bool UpdateMailBox()
	{
		return false;
	}

	private void DrawMailBox(Graphics g)
	{
	}

	public static SubForm CreateMail(Mail mail)
	{
		return null;
	}

	private void InitMail()
	{
	}

	private bool UpdateMail()
	{
		return false;
	}

	private void DrawMail(Graphics g)
	{
	}

	public static SubForm CreateResearcherLevelUp(Researcher researcher)
	{
		return null;
	}

	private void InitResearcherLevelUp()
	{
	}

	private bool UpdateResearcherLevelUp()
	{
		return false;
	}

	private void DrawResearcherLevelUp(Graphics g)
	{
	}

	public static SubForm CreateTrainDevelop(int researcherIndex)
	{
		return null;
	}

	private void InitTrainDevelop()
	{
	}

	private bool UpdateTrainDevelop()
	{
		return false;
	}

	private void DrawTrainDevelop(Graphics g)
	{
	}

	public static SubForm CreateTrainDevelopConfirm(int researcherIndex, ResearchData research)
	{
		return null;
	}

	private void InitTrainDevelopConfirm()
	{
	}

	private bool UpdateTrainDevelopConfirm()
	{
		return false;
	}

	private void DrawTrainDevelopConfirm(Graphics g)
	{
	}

	public static SubForm CreateTownDevelop(int researcherIndex)
	{
		return null;
	}

	private void InitTownDevelop()
	{
	}

	private bool UpdateTownDevelop()
	{
		return false;
	}

	private void DrawTownDevelop(Graphics g)
	{
	}

	public static SubForm CreateTownDevelopConfirm(int researcherIndex, ResearchData research)
	{
		return null;
	}

	private void InitTownDevelopConfirm()
	{
	}

	private bool UpdateTownDevelopConfirm()
	{
		return false;
	}

	private void DrawTownDevelopConfirm(Graphics g)
	{
	}

	private void InitTargetCustomerSelect()
	{
	}

	private bool UpdateTargetCustomerSelect()
	{
		return false;
	}

	private void DrawTargetCustomerSelect(Graphics g)
	{
	}

	public static SubForm CreateCameraMove(int[] cursorTargetPos, CameraMovedMethod cameraMovedMethod = null)
	{
		return null;
	}

	public static SubForm CreateCameraMove(int cursorTargetX, int cursorTargetY, CameraMovedMethod cameraMovedMethod = null)
	{
		return null;
	}

	private void InitCameraMove()
	{
	}

	private bool UpdateCameraMove()
	{
		return false;
	}

	private void DrawCameraMove(Graphics g)
	{
	}

	private void InitCarPictureBook()
	{
	}

	private bool UpdateCarPictureBook()
	{
		return false;
	}

	private void DrawCarPictureBook(Graphics g)
	{
	}

	private void InitBalanceReport()
	{
	}

	private bool UpdateBalanceReport()
	{
		return false;
	}

	private void DrawBalanceReport(Graphics g)
	{
	}

	public static SubForm CreateMapLevelUp(int mapDataId, int popEventId, int addChipModelNum)
	{
		return null;
	}

	private void InitMapLevelUp()
	{
	}

	private bool UpdateMapLevelUp()
	{
		return false;
	}

	private void DrawMapLevelUp(Graphics g)
	{
	}

	public static SubForm CreateYearlyReport(int[] results)
	{
		return null;
	}

	private void InitYearlyReport()
	{
	}

	private bool UpdateYearlyReport()
	{
		return false;
	}

	private void DrawYearlyReport(Graphics g)
	{
	}

	private void InitNationalRanking()
	{
	}

	private bool UpdateNationalRanking()
	{
		return false;
	}

	private void DrawNationalRanking(Graphics g)
	{
	}

	public static SubForm CreateRecruitSelect(int slotIndex)
	{
		return null;
	}

	private void InitRecruitSelect()
	{
	}

	private bool UpdateRecruitSelect()
	{
		return false;
	}

	private void DrawRecruitSelect(Graphics g)
	{
	}

	public static SubForm CreateItemBuy(ItemData item)
	{
		return null;
	}

	private void InitItemBuy()
	{
	}

	private bool UpdateItemBuy()
	{
		return false;
	}

	private void DrawItemBuy(Graphics g)
	{
	}

	public static SubForm CreateItemBox(int mode)
	{
		return null;
	}

	private void InitItemBox()
	{
	}

	private bool UpdateItemBox()
	{
		return false;
	}

	private void DrawItemBox(Graphics g)
	{
	}

	public static SubForm CreateItemEquip(ItemData item, Building building, int[] oldParams, int oldAttributeValue)
	{
		return null;
	}

	private void InitItemEquip()
	{
	}

	private bool UpdateItemEquip()
	{
		return false;
	}

	private void DrawItemEquip(Graphics g)
	{
	}

	private void InitHighscore()
	{
	}

	private bool UpdateHighscore()
	{
		return false;
	}

	private void DrawHighscore(Graphics g)
	{
	}

	public static SubForm CreateMapLoad(int mapDataId, bool save, bool newGame, bool firstGame)
	{
		return null;
	}

	private void InitMapLoad()
	{
	}

	private bool UpdateMapLoad()
	{
		return false;
	}

	private void DrawMapLoad(Graphics g)
	{
	}

	public static SubForm CreateTraderSelect(Building building)
	{
		return null;
	}

	private void InitTraderSelect()
	{
	}

	private bool UpdateTraderSelect()
	{
		return false;
	}

	private void DrawTraderSelect(Graphics g)
	{
	}

	public static SubForm CreateTrainSetApply(TrainSet trainSet)
	{
		return null;
	}

	private void InitTrainSetApply()
	{
	}

	private bool UpdateTrainSetApply()
	{
		return false;
	}

	private void DrawTrainSetApply(Graphics g)
	{
	}

	public static SubForm CreateMessageBox(string text)
	{
		return null;
	}

	private void InitMessageBox()
	{
	}

	private bool UpdateMessageBox()
	{
		return false;
	}

	private void DrawMessageBox(Graphics g)
	{
	}

	private void InitShopSelect()
	{
	}

	private bool UpdateShopSelect()
	{
		return false;
	}

	private void DrawShopSelect(Graphics g)
	{
	}

	private void InitPlatformSelect()
	{
	}

	private bool UpdatePlatformSelect()
	{
		return false;
	}

	private void DrawPlatformSelect(Graphics g)
	{
	}

	public static SubForm CreateRankingBonus(int rank, RankingData rankingData)
	{
		return null;
	}

	private void InitRankingBonus()
	{
	}

	private bool UpdateRankingBonus()
	{
		return false;
	}

	private void DrawRankingBonus(Graphics g)
	{
	}

	private void InitStationProfits()
	{
	}

	private bool UpdateStationProfits()
	{
		return false;
	}

	private void DrawStationProfits(Graphics g)
	{
	}

	private void InitSeasonEventSelect()
	{
	}

	private bool UpdateSeasonEventSelect()
	{
		return false;
	}

	private void DrawSeasonEventSelect(Graphics g)
	{
	}

	public static SubForm CreateSeasonEvent(int seasonEventId, int charaId, int num, int specialCharaId)
	{
		return null;
	}

	private void InitSeasonEvent()
	{
	}

	private bool UpdateSeasonEvent()
	{
		return false;
	}

	private bool _UpdateSeasonEvent()
	{
		return false;
	}

	private void DrawSeasonEvent(Graphics g)
	{
	}

	public static SubForm CreateLobi(int type, int number)
	{
		return null;
	}

	private void InitLobi()
	{
	}

	private bool UpdateLobi()
	{
		return false;
	}

	private void DrawLobi(Graphics g)
	{
	}

	public static SubForm CreateTownDevelopComplete(int propertyBonus, int populationBonus, int routePointBonus, int oldPopulation)
	{
		return null;
	}

	private void InitTownDevelopComplete()
	{
	}

	private bool UpdateTownDevelopComplete()
	{
		return false;
	}

	private void DrawTownDevelopComplete(Graphics g)
	{
	}

	public static SubForm CreatePayCost(int cost, int currency, PaidCostMethod paidCostMethod)
	{
		return null;
	}

	private void InitPayCost()
	{
	}

	private bool UpdatePayCost()
	{
		return false;
	}

	private void DrawPayCost(Graphics g)
	{
	}

	private void InitBackgroundLoad()
	{
	}

	private bool UpdateBackgroundLoad()
	{
		return false;
	}

	private void DrawBackgroundLoad(Graphics g)
	{
	}

	private void InitEntranceLoad()
	{
	}

	private bool UpdateEntranceLoad()
	{
		return false;
	}

	private void DrawEntranceLoad(Graphics g)
	{
	}

	public static SubForm CreateAffinityList(ChipModel model)
	{
		return null;
	}

	private void InitAffinityList()
	{
	}

	private bool UpdateAffinityList()
	{
		return false;
	}

	private void DrawAffinityList(Graphics g)
	{
	}

	public static SubForm CreateItemBuyNumSelect(ItemData item)
	{
		return null;
	}

	private void InitItemBuyNumSelect()
	{
	}

	private bool UpdateItemBuyNumSelect()
	{
		return false;
	}

	private void DrawItemBuyNumSelect(Graphics g)
	{
	}

	public static SubForm CreateItemUseNumSelect(ItemData item)
	{
		return null;
	}

	private void InitItemUseNumSelect()
	{
	}

	private bool UpdateItemUseNumSelect()
	{
		return false;
	}

	private void DrawItemUseNumSelect(Graphics g)
	{
	}

	private void InitFacilityList()
	{
	}

	private bool UpdateFacilityList()
	{
		return false;
	}

	private void DrawFacilityList(Graphics g)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	protected new bool Pop()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void BackTo(int subformType)
	{
	}

	public void ThreadStart(int type)
	{
	}

	public void Run()
	{
	}

	private void DialogTextRender(Graphics g, int x, int y)
	{
	}

	private void DialogSideCharasRender(Graphics g, int x, int y)
	{
	}

	private void DialogGetCoinRender(Graphics g, int x, int y)
	{
	}

	private void DialogTrainSetRender(Graphics g, int x, int y)
	{
	}

	private void DialogBuildInvestRender(Graphics g, int x, int y)
	{
	}

	private void DialogSpeedUpRender(Graphics g, int x, int y)
	{
	}

	private void DialogButtonsRender(Graphics g, int x, int y)
	{
	}

	private void DialogRankingBonusRender(Graphics g, int x, int y)
	{
	}

	private void DialogHighSpeedModeRender(Graphics g, int x, int y)
	{
	}

	private void InitEventNormal()
	{
	}

	private bool UpdateEventNormal()
	{
		return false;
	}

	private void DrawEventText(Graphics g, int x, int y)
	{
	}

	private void DrawEventHappy(Graphics g, int x, int y)
	{
	}

	private void DrawEventSad(Graphics g, int x, int y)
	{
	}

	private void InitEventNewCustomer()
	{
	}

	private void DrawEventNewCustomer(Graphics g, int x, int y)
	{
	}

	private void InitEventPresent()
	{
	}

	private void DrawEventPresent(Graphics g, int x, int y)
	{
	}

	private void InitEventRemovalRequest()
	{
	}

	private bool UpdateEventRemovalNormal()
	{
		return false;
	}

	private void DrawEventRemovalRequest(Graphics g, int x, int y)
	{
	}

	private bool UpdateEventResearchComplete()
	{
		return false;
	}

	private void DrawEventResearchCompelte(Graphics g, int x, int y)
	{
	}

	private void InitEventOpening()
	{
	}

	private bool UpdateEventOpening()
	{
		return false;
	}

	private void DrawEventOpening(Graphics g, int x, int y)
	{
	}

	private void InitEventBuildingLevelUp()
	{
	}

	private void DrawEventBuildingLevelUp(Graphics g, int x, int y)
	{
	}

	private void DrawEventBuildingLevelUpText(Graphics g, int x, int y)
	{
	}

	private void InitEventRankingAchievement()
	{
	}

	private bool UpdateEventRankingAchievement()
	{
		return false;
	}

	private void DrawEventRankingAchievement(Graphics g, int x, int y)
	{
	}

	private void InitEventNewBuilding()
	{
	}

	private bool UpdateEventNewBuilding()
	{
		return false;
	}

	private void DrawEventNewBuilding(Graphics g, int x, int y)
	{
	}

	private void InitEventNewTrain()
	{
	}

	private bool UpdateEventNewTrain()
	{
		return false;
	}

	private void DrawEventNewTrain(Graphics g, int x, int y)
	{
	}

	private bool UpdateEventGet()
	{
		return false;
	}

	private void DrawEventGet(Graphics g, int x, int y)
	{
	}

	private void DrawGetObj(Graphics g, int type, int value, int x, int y)
	{
	}

	private void DrawChipModel(Graphics g, int x, int y, ChipModel model)
	{
	}

	private void DrawChipModel(Graphics g, int x, int y, int w, int h, int clipY, ChipModel model)
	{
	}

	private void InitEventRecruit()
	{
	}

	private void DrawEventRecruit(Graphics g, int x, int y)
	{
	}

	private void InitEventUseItem()
	{
	}

	private bool UpdateEventUseItem()
	{
		return false;
	}

	private void DrawEventUseItemText(Graphics g, int x, int y)
	{
	}

	private void DrawEventUseItem(Graphics g, int x, int y)
	{
	}

	private void InitEventMove()
	{
	}

	private bool UpdateEventMove()
	{
		return false;
	}

	private void DrawEventMove(Graphics g, int x, int y)
	{
	}

	private void DrawEventMoveText(Graphics g, int x, int y)
	{
	}

	private void DrawConfigListRender(Graphics g, int i, int x, int y)
	{
	}

	private void DrawBuildTabs(Graphics g, int dx, int dy)
	{
	}

	private void DrawBuildListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawBuildBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemShopBox(Graphics g, ItemData item, int x, int y)
	{
	}

	private void DrawItemExpainBox(Graphics g, int x, int y, ItemData item)
	{
	}

	private void DrawCoinShopBox(Graphics g, ItemData item, int x, int y)
	{
	}

	private void DrawCoinOnStand(Graphics g, int x, int y)
	{
	}

	private void UpdateBuildInfoCombinationStrs()
	{
	}

	private void UpdateBuildInfoEquipmentParamStrs()
	{
	}

	private void UpdateItemParamStrs(ItemData item)
	{
	}

	private void DrawRankStars(Graphics g, int x, int y, int rank, int max, int padding = 0)
	{
	}

	private void DrawBuildInfoListBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemParamBox(Graphics g, ItemData item, int x, int y)
	{
	}

	private void DrawTenantWantedButton(Graphics g, int x, int y)
	{
	}

	private void DrawCustomerBox(Graphics g, int x, int y, Character chara, int index = 0)
	{
	}

	private void DrawCustomerBoxFooter(Graphics g, int x, int y, Character chara)
	{
	}

	private void DrawCustomerPlan(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCustomerListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCustomerListBox(Graphics g, int index, int x, int y, Character chara)
	{
	}

	private static SubForm MakeCharaLevelUnlockDialog(int charaId)
	{
		return null;
	}

	private void UnlockCharaLevel(int charaId, bool execEvent = true, Action unlockedMethod = null)
	{
	}

	private void DrawCharaLevelPackageUnlockButton(Graphics g, int x, int y, bool enabled)
	{
	}

	private void DrawTrainSetListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTrainSetBox(Graphics g, int index, int x, int y, int trainBgColor)
	{
	}

	private void DrawTrainSetBox(Graphics g, int x, int y, int index, TrainSet trainSet, int trainBgColor, bool dark = false)
	{
	}

	private void DrawCarParams(Graphics g, int x, int y, CarModel model, int groundUnderAffinity)
	{
	}

	private void DrawTrainParams(Graphics g, int x, int y, Vector cars, bool addsRouteAffinity, TrainSet trainSet)
	{
	}

	private void DrawTrainParams(Graphics g, int x, int y, TrainSet trainSet, bool addsRouteAffinity)
	{
	}

	private void DrawCarSetParams(Graphics g, int x, int y, int maxSpeed, int maxCapacity, int[][] affinities)
	{
	}

	private void DrawPlatformSetNumBox(Graphics g, int x, int y)
	{
	}

	private int[] MakeTrainSetUpperUnderAffinities(TrainSet[] trainSets)
	{
		return null;
	}

	private int GetSelectCarFrame(CarModel model)
	{
		return 0;
	}

	private void CarBoxListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCarBox(Graphics g, int x, int y, CarModel model, bool current, int frame = 2)
	{
	}

	private void DrawCarParamSwitchBox(Graphics g, int x, int y)
	{
	}

	private void DrawCarParamSwitchButton(Graphics g, string str, int x, int y, int w, int h, int index)
	{
	}

	private void DrawAffinityListBox(Graphics g, int x, int y, int generation, int gender, int affinity, int change)
	{
	}

	private void DrawTrainPlaceListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTrainPlaceBox(Graphics g, int index, int x, int y, Platform platform, int trainBgColor)
	{
	}

	private void DrawRouteSelectListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawRouteBox(Graphics g, int x, int y, RouteData route)
	{
	}

	private void DrawGenerationRate(Graphics g, int x, int y, int generation, int gender, int num, int line)
	{
	}

	private void DrawUnfindedRouteBox(Graphics g, int x, int y, RouteData route)
	{
	}

	private void DrawGenerationBox(Graphics g, int x, int y, int generation)
	{
	}

	private void DrawResearchTypeNumBox(Graphics g, int x, int y, int type)
	{
	}

	private void ResearchListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawResearchBox(Graphics g, int x, int y, int index)
	{
	}

	private void DrawTotalSalary(Graphics g, int x, int y)
	{
	}

	private string[][] CreateInvestTermStringTable(ResearchData research)
	{
		return null;
	}

	private void BuildInvestListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawBuildInvestBox(Graphics g, int x, int y, ResearchData research)
	{
	}

	private void DrawInvestTermBox(Graphics g, int index, int x, int y, ResearchData research)
	{
	}

	private SubForm MakeInvestUnlockDialog(ResearchData research)
	{
		return null;
	}

	private void UnlockResearch()
	{
	}

	private int[] GetMailsNumEachType()
	{
		return null;
	}

	private void DrawMailsNumBox(Graphics g, int x, int y, int mailType, int num)
	{
	}

	private void DrawMailsNumBoxList(Graphics g, int x, int y)
	{
	}

	private void MailBoxListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawMailListBox(Graphics g, int index, int x, int y)
	{
	}

	private void OnMailButtonClicked(Mail mail)
	{
	}

	private void DrawResearcherLevelUpItemIcon(Graphics g, int x, int y, int itemId, bool addable)
	{
	}

	private void ResearcherLevelUpItemListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void TrainDevelopListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTrainDevelopBox(Graphics g, int x, int y, ResearchData research)
	{
	}

	private void TownDevelopListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTownDevelopBox(Graphics g, int x, int y, ResearchData research, bool rect = true)
	{
	}

	private void DrawTownDevelopEffectBox(Graphics g, int x, int y, string effect)
	{
	}

	private void DrawTargetCustomerSelectListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTargetCustomerAutoSelectButton(Graphics g, int x, int y)
	{
	}

	private void CarPictureBookListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCarModelBox(Graphics g, int x, int y, CarModel model)
	{
	}

	private void DrawMapLevelUpBonusBox(Graphics g, string str, int x, int y, bool coin)
	{
	}

	private void CreateBgOffscreen()
	{
	}

	private void DrawRankingBg(Graphics g)
	{
	}

	private void DrawRankingTitleBox(Graphics g, string title, int x, int y)
	{
	}

	private void NationalRankingListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawRankingListFrame(Graphics g, int x, int y)
	{
	}

	private static string[] MakeItemParamStrs(ItemData item)
	{
		return null;
	}

	private void ItemBoxListRender(Graphics g, int index, int x, int y)
	{
	}

	private void ItemBoxListBgRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemBoxListBg(Graphics g, int x, int y)
	{
	}

	private int GetGetEventType(ItemData item)
	{
		return 0;
	}

	private void UseItem(ItemData item)
	{
	}

	private void DrawHighscoreButton(Graphics g, string str, int x, int y, int index)
	{
	}

	private void DrawMapSelectBox(Graphics g, int x, int y, int index)
	{
	}

	private void MakeTraderParamStrs()
	{
	}

	private void TraderSelectListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTraderBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawSkillBox(Graphics g, int x, int y, Researcher researcher)
	{
	}

	private void DrawMiniResearcherList(Graphics g, int x, int y)
	{
	}

	private void DrawMainMenuUnderBox(Graphics g, int x, int y)
	{
	}

	private void DrawRankingBonusBox(Graphics g, int x, int y, int type, int value)
	{
	}

	private void DrawRankingBonusIcon(Graphics g, int x, int y, int type, int value)
	{
	}

	private void DrawRankingBonusName(Graphics g, int x, int y, int type, int value)
	{
	}

	private void StationProfitsListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawSeasonEventSelectListBox(Graphics g, int x, int y, int index)
	{
	}

	private void DrawCheckBox(Graphics g, int x, int y, int index, int frame, bool isChecked)
	{
	}

	private void UpdateResearcherLevelUpTexts()
	{
	}

	private void AffinityListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawAffinityListBox(Graphics g, ChipModel model, string text, int x, int y)
	{
	}

	private void FacilityListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawFacilityBox(Graphics g, int x, int y, Building facility)
	{
	}

	private void DrawSideCharas(Graphics g, int x, int y, int padding, int sebId, int frame, int imgId)
	{
	}

	private static void DrawButtonBase(Graphics g, int x, int y, int w)
	{
	}

	public static void DrawButton(Graphics g, string str, int x, int y, int w, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawButton2(Graphics g, string str, int x, int y, int seb, int color, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawButtonWithChara(Graphics g, string str, int x, int y, int w, Character chara, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawCoinButton(Graphics g, string str, int coinNum, int x, int y, int touchId = 0, int touchValue = 0)
	{
	}

	private void DrawCancelButton(Graphics g, int x, int y, int key = 22)
	{
	}

	private void DrawInvestButton(Graphics g, string str, int x, int y, bool focus, int touchId = 0, int touchValue = 0)
	{
	}

	private void DrawScaledChipModel(Graphics g, ChipModel model, int x, int y, int scale)
	{
	}

	private void DrawAttributeIcon(Graphics g, int attribute, int x, int y)
	{
	}

	private void DrawItemIcon(Graphics g, ItemData item, int x, int y, bool drawsStock = false, bool darkNoStock = true, bool darkNoMoney = false, bool newMark = true)
	{
	}

	private void DrawScrollList(Graphics g, int x, int y)
	{
	}

	private void DrawArrowLR(Graphics g, int y, int w, int h, int touchAnchor, int leftKey = 16, int rightKey = 18, int touchFlag = 0)
	{
	}

	private void DrawAffinityBox(Graphics g, int x, int y, int generation, int gender, int affinity)
	{
	}

	private string MakeFloorStr(Map map, int floor, string prefix, string suffix)
	{
		return null;
	}

	private string MakeFloorStr2(int floor)
	{
		return null;
	}

	private void DrawStringArray(Graphics g, string[] strs, int x, int y, int step, int color, int anchor, int fontSize = 12)
	{
	}

	private void DrawStringArray(Graphics g, string[] strs, int x, int y, int step, int[] colors, int anchor, int fontSize = 12)
	{
	}

	private void DrawValueStrArray(Graphics g, long[] values, string str, int x, int y, int step, int plusColor, int minusColor, int anchor)
	{
	}

	private void DrawValueStrArray(Graphics g, int[] values, string[] formats, int x, int y, int step, int color, int anchor)
	{
	}

	private void DrawLines(Graphics g, int numLines, int x, int y, int width, int step, int color)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int anchor = 0)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int anchor, int color)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int w, int h, int anchor)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int w, int h, int anchor, int color)
	{
	}

	private void DrawStringBold(Graphics g, string str, int x, int y, int outlineColor, int anchor = 0)
	{
	}

	private void DrawStringBold(Graphics g, string str, int x, int y, int outlineColor, int anchor, int color)
	{
	}

	private void DrawStringBold(Graphics g, string str, int x, int y, int w, int h, int outlineColor, int anchor = 0)
	{
	}

	private void DrawStringBold(Graphics g, string str, int x, int y, int w, int h, int outlineColor, int anchor, int color)
	{
	}

	private void FillBox(Graphics g, int x, int y, int w, int h, params int[] colors)
	{
	}

	private void DrawWindow(Graphics g, string title, int flag = 0)
	{
	}

	private void DrawSeb(Graphics g, int x, int y, int res, int seb)
	{
	}

	private void DrawSeb(Graphics g, int x, int y, int res, int seb, int frame)
	{
	}

	private void DrawSebAnchor(Graphics g, int x, int y, int res, int seb, int anchor)
	{
	}

	private void DrawSebAnchor(Graphics g, int x, int y, int res, int seb, int frame, int anchor)
	{
	}

	private void DrawSaleBox(Graphics g, int x, int y)
	{
	}

	private void DrawSaleBox(Graphics g, string str, int x, int y)
	{
	}

	public static void DrawFukidashi(Graphics g, string str, int x, int y, int color)
	{
	}

	public static void DrawFukidashiOLD(Graphics g, string str, int x, int y, int color)
	{
	}

	private int GetPriceSeb(long price, int currency)
	{
		return 0;
	}

	private void DrawCursorRect(Graphics g, int x, int y, int w, int h)
	{
	}

	private void DrawCurrencyIcon(Graphics g, int currency, int x, int y, int anchor = 0)
	{
	}

	private void DrawAssistFukidashi(Graphics g, string text, int x, int y, int w, int h, int anchor, int assistOfy = 0)
	{
	}

	private void DrawNoInvestFukidashi(Graphics g, int x, int y)
	{
	}

	private void DrawCarIcon(Graphics g, int x, int y, int carId)
	{
	}

	private int DrawCostNumImage(Graphics g, int currency, int cost, int seb, int x, int y, int anchor = 17)
	{
		return 0;
	}

	private void DrawItemParamBox(Graphics g, int x, int y, ItemData item, string[] paramStrs)
	{
	}

	private bool OpenResearcherRecruitBox()
	{
		return false;
	}

	private void DrawTextButton(Graphics g, string text, int x, int y, int key)
	{
	}

	public static void DrawFacilityEquipmentSlots(Graphics g, Building facility, ChipModel model, int x, int y)
	{
	}
}
