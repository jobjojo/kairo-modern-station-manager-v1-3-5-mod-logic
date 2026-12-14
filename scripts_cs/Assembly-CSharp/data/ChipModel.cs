using ext.util;
using game;
using java.io;
using java.util;

namespace data;

public class ChipModel : BaseData
{
	public const int TYPE_GROUND = 0;

	public const int TYPE_RAIL = 1;

	public const int TYPE_PLATFORM = 2;

	public const int TYPE_BRIDGE = 3;

	public const int TYPE_BILLBOARD = 4;

	public const int TYPE_FACILITY = 5;

	public const int TYPE_STAIR = 6;

	public const int TYPE_FLOOR = 7;

	public const int TYPE_ELEVATOR = 8;

	public const int TYPE_CARPET = 9;

	public const int TYPE_WICKET = 10;

	public const int TYPE_EXTENTION = 11;

	public const int TYPE_SIDEWALK = 12;

	public const int TYPE_TICKET_MACHINE = 13;

	public const int TYPE_BACK_BUILDING = 14;

	public const int TYPE_HELP_STAIR = 15;

	public const int CATEGORY_ENVIRONMENT = 0;

	public const int CATEGORY_FACILITY = 1;

	public const int CATEGORY_SHOP = 2;

	public const int CATEGORY_SPECIAL = 3;

	public const int CATEGORY_END = 4;

	public static readonly string[] CATEGORY_STR;

	public const int VISIT_SCR_BALLOON = 0;

	public const int VISIT_SCR_ACTION = 1;

	public const int VISIT_SCR_STAY = 2;

	public const int VISIT_SCR_WAIT = 3;

	public const int VISIT_SCR_END = 4;

	public const int VISIT_SCR_GOTO = 5;

	private const int VISIT_ACTION_SIT = 0;

	private const int VISIT_ACTION_WICKET_ENTER = 1;

	private const int VISIT_ACTION_WICKET_EXIT = 2;

	private const int VISIT_ACTION_BUY_TICKET = 3;

	private const int VISIT_ACTION_BUY = 4;

	public const int PARAM_QUALITY = 0;

	public const int PARAM_STOCK_MAX = 1;

	public const int PARAM_CHARGE = 2;

	public const int PARAM_FARE = 3;

	public const int PARAM_EQUIP_MAX = 4;

	public const int PARAM_RENT = 5;

	public const int PARAM_END = 6;

	public const int PARAM_TURNOVER = 6;

	public static readonly string[] PARAM_NAMES;

	public static readonly string[] PARAM_UNITS;

	public static readonly string[] PARAM_FORMATS;

	public static readonly string[] PARAM_RATE_FORMATS;

	public static readonly string[] PARAM_PREFIXES;

	public const int BUILD_STOCK_INFINITY = -1;

	public const int LOCATION_PLATFORM = 0;

	public const int LOCATION_FLOOR = 1;

	public const int LOCATION_BOTH = 2;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_LOWEST = 2;

	public const int FLAG_GROUND = 4;

	public const int FLAG_BUILDING = 8;

	public const int FLAG_VISIT = 16;

	public const int FLAG_ENTRANCE = 32;

	public const int FLAG_WILD = 64;

	public const int FLAG_EXPANDABLE = 128;

	public const int FLAG_RAIL_SPACE = 256;

	public const int FLAG_SELECT = 512;

	public const int FLAG_ANIME = 1024;

	public const int FLAG_BUILD_ENABLE = 2048;

	public const int FLAG_BUILD_FLOOR = 4096;

	public const int FLAG_ROTATE_NO = 8192;

	public const int FLAG_ATRIUM = 16384;

	public const int FLAG_DESTRUCT = 32768;

	public const int FLAG_TIME_ZONE_COLOR = 65536;

	public const int FLAG_INDOOR = 131072;

	public const int FLAG_ESCALATOR = 262144;

	public const int FLAG_SPRING = 524288;

	public const int FLAG_AUTUMN = 1048576;

	public const int FLAG_WINTER = 2097152;

	public const int FLAG_TWO_DIR = 4194304;

	public const int FLAG_REPLACE_NO = 8388608;

	public const int FLAG_DESTRUCT_NO = 16777216;

	public const int FLAG_SATISFACTION_NO = 33554432;

	public const int FLAG_FARE_ALL_UP = 67108864;

	public const int FLAG_CLEANING = 134217728;

	public const int FLAG_PASSAGE_NO = 268435456;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public static int PLATFORM_HEIGHT;

	public string name_;

	public int type_;

	public int category_;

	public int seb_;

	public int sebLight_;

	public int[][] visitMotion_;

	public int sizeWidth_;

	public int sizeHeight_;

	public int height_;

	public int attribute_;

	public int attributeValue_;

	public int levelMax_;

	public int levelTermChara_;

	public int levelTermRate_;

	public string explain_;

	public int cost_;

	public int useCost_;

	public int hpRecovery_;

	public int moneyRecovery_;

	private int[] price_;

	private int[][] params_;

	private int farePointMin_;

	private int farePointMax_;

	public int[] seasonBonus_;

	public int buildWait_;

	public int capacity_;

	public int maxQueue_;

	private int minStayWait_;

	private int maxStayWait_;

	private int speedRate_;

	public int firstStock_;

	public int buildMax_;

	public int addNumLevelInterval_;

	public int rewardType_;

	public int rewardMax_;

	public int rewardItemRank_;

	public int traderType_;

	public int goodLocation_;

	public int[] aroundParams_;

	public int remainingUseCountToLevelUp_;

	public int buildCount_;

	private int buildNum_;

	public int itemChanceCount_;

	public int state_;

	public int level_;

	private int buildStock_;

	public int extraSpeedRate_;

	public int[] skillParams_;

	public int skillTurnover_;

	public int animSpeedRate_;

	private static Vector<int[]> visits_tmp;

	private static Vector<int[]> nodes_tmp;

	private int[][][] visitPoint_;

	public int[][][] nodePoint_;

	static ChipModel()
	{
	}

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public override void Share()
	{
	}

	public void ChangeState(int state)
	{
	}

	public bool IsEmptyChip()
	{
		return false;
	}

	public static int GetVisitMotionSeb(int motionId, int dir)
	{
		return 0;
	}

	public int GetNumVisitPoints()
	{
		return 0;
	}

	public int[] GetVisitPoint(int index, int frame)
	{
		return null;
	}

	public int GetVisitPointDir(int index, int frame)
	{
		return 0;
	}

	public int GetVisitPointNum(int frame)
	{
		return 0;
	}

	public int[] GetNodePoint(int index, int frame)
	{
		return null;
	}

	public int GetNodePointDir(int index, int frame)
	{
		return 0;
	}

	public int GetNodePointNum(int frame)
	{
		return 0;
	}

	public static int GetLevelUpTermCount(int level, int rate)
	{
		return 0;
	}

	public int GetParam(int type)
	{
		return 0;
	}

	public int GetParam(int type, int level)
	{
		return 0;
	}

	public int GetQuality()
	{
		return 0;
	}

	public int GetStockMax()
	{
		return 0;
	}

	public int GetCharge()
	{
		return 0;
	}

	public int GetFare()
	{
		return 0;
	}

	public int GetFarePoint()
	{
		return 0;
	}

	public int GetEquipmentMax()
	{
		return 0;
	}

	public int GetRent()
	{
		return 0;
	}

	public void InitSkillParams()
	{
	}

	public int GetSkillParam(int paramType)
	{
		return 0;
	}

	public void Visit(Human human)
	{
	}

	public void LevelUp()
	{
	}

	public int GetBuildStock()
	{
		return 0;
	}

	public bool IsInifinity()
	{
		return false;
	}

	public int AddBuildStock(int num)
	{
		return 0;
	}

	public int SubBuildStock(int num)
	{
		return 0;
	}

	public void AddBuildNum(int num)
	{
	}

	public void SubBuildNum(int num)
	{
	}

	public bool IsStockLimitIfAdd(int num)
	{
		return false;
	}

	public bool IsStockLimit()
	{
		return false;
	}

	public int GetBuildNum()
	{
		return 0;
	}

	public int GetSpeedRate()
	{
		return 0;
	}

	private int GetPrice(int num)
	{
		return 0;
	}

	public int GetPrice()
	{
		return 0;
	}

	public int GetPriceSum(int num)
	{
		return 0;
	}

	public int GetSeasonBonus()
	{
		return 0;
	}

	public int GetStayWait()
	{
		return 0;
	}

	public bool IsAroundParamUp()
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public override void SerializeShare(OutputStream stream)
	{
	}

	public override void DeserializeShare(InputStream stream)
	{
	}
}
