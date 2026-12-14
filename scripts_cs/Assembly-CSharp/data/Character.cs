using ext.util;
using java.io;

namespace data;

public class Character : BaseData
{
	public const int GENERATION_STUDENT = 0;

	public const int GENERATION_ADULT = 1;

	public const int GENERATION_ELDERLY = 2;

	public const int GENERATION_SPECIAL = 3;

	public const int GENERATION_END = 4;

	public static readonly string[] GENERATION_STRS;

	public const int TypeSpecial = 0;

	public const int TypeCustomer = 1;

	public const int TypeStaff = 2;

	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int GENDER_END = 2;

	public static readonly string[] GENDER_STRS;

	public const int LevelTermSatisfaction = 0;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_INIT_RECRUIT = 2;

	public const int FLAG_INIT_RESIDENTS = 4;

	public const int FLAG_CHARA_EVENT_NO = 8;

	public const int FLAG_EVENT_CORNER = 16;

	public const int LEVEL_MAX = 99;

	public const int APPEAR_NUM_UP_LEVEL_MAX = 50;

	public const int APPEAR_NUM_MIN = 2;

	public const int APPEAR_NUM_MAX = 50;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_EMPLOY = 2;

	public const int STATE_DEBUT = 3;

	public const int SEASON_BONUS_MOVE_SPEED = 0;

	public const int SEASON_BONUS_MOENY = 1;

	public const int SEASON_BONUS_HP = 2;

	public const int SEASON_BONUS_SATISFACTION = 3;

	public const int SEASON_BONUS_FARE = 4;

	public const int SEASON_BONUS_END = 5;

	public static readonly int[] SEASON_BONUS_RATES;

	public const int TALK_FIND = 0;

	public const int TALK_HIRE = 1;

	public const int TALK_LAYOFF = 2;

	public const int TALK_RECRUIT = 3;

	public const int LEVEL_LOCK_STEP = 10;

	public string name_;

	public int generation_;

	public int gender_;

	public int type_;

	public int attribute_;

	public int season_;

	public int weather_;

	private int skill_;

	public int researcherCharaId_;

	public int charaEvent_;

	public int[] talks_;

	public string text_;

	public int img_;

	public int imgId_;

	public int expRate_;

	private int satisfactionMin_;

	private int satisfactionMax_;

	private int minHp_;

	private int maxHp_;

	private long propertyMin_;

	private long propertyMax_;

	private long moneyMin_;

	private long moneyMax_;

	private int salaryMin_;

	private int salaryMax_;

	public int recruitCost_;

	public int[] findTerm_;

	public int actionStartTime_;

	public int actionEndTime_;

	public int[][] priorityTime_;

	public int[] movePriority_;

	public int[] findRate_;

	public int state_;

	public int levelMax_;

	public int exp_;

	public int satisfaction_;

	private bool recruits_;

	public bool newEmploy_;

	public bool isResidents_;

	private int extraProperty_;

	public int getDownNumYearly_;

	public int enterNumYearly_;

	private bool isLevelLocked_;

	public int level_;

	public int moveSpeed_;

	public int satisfactionRate_;

	public int hpRate_;

	public int moneyRate_;

	public int fareRate_;

	public int currentNum_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void FindResearcher()
	{
	}

	public bool IsRecruit()
	{
		return false;
	}

	public bool IsMaxLevel()
	{
		return false;
	}

	public SkillData GetSkill()
	{
		return null;
	}

	public int GetSatisfactionToExp()
	{
		return 0;
	}

	public int GetLevelExp()
	{
		return 0;
	}

	private static int GetLevelExp(int level, int expRate)
	{
		return 0;
	}

	public bool AddExp(int exp)
	{
		return false;
	}

	public bool LevelUp(bool exp, bool popup)
	{
		return false;
	}

	public int GetNextLockLevel()
	{
		return 0;
	}

	public int GetExpRate()
	{
		return 0;
	}

	public int GetProperty()
	{
		return 0;
	}

	public void AddExtraProperty(int property)
	{
	}

	public int GetMoney()
	{
		return 0;
	}

	public int GetHp()
	{
		return 0;
	}

	public int GetSalary(int level, int levelMax)
	{
		return 0;
	}

	public int GetSalaryMin()
	{
		return 0;
	}

	public int GetAppearNumMax()
	{
		return 0;
	}

	public static int GetAppearNumMax(int level, int generation)
	{
		return 0;
	}

	public int GetMoveSpeed()
	{
		return 0;
	}

	public int GetFareRate()
	{
		return 0;
	}

	public int GetSatisfactionRate()
	{
		return 0;
	}

	public bool IsLevelLocked()
	{
		return false;
	}

	public void UnlockLevel()
	{
	}

	public static int GetLevelUnlockCost(int level)
	{
		return 0;
	}

	public void AddCurrentNum()
	{
	}

	public void SubCurrentNum()
	{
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
