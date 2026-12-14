using ext.util;
using java.io;

namespace data;

public class MissionData : BaseData
{
	public const int TYPE_CUSTOMER_VISIT = 0;

	public const int TYPE_FACILITY_VISIT = 1;

	public const int TYPE_PROFITS = 2;

	public const int TYPE_POINT = 3;

	public static readonly string[] REWARD_TEXTS;

	public static readonly string[] TERM_TEXTS;

	public const int CUSTOMER_STUDENT_MALE = 0;

	public const int CUSTOMER_STUDENT_FEMALE = 1;

	public const int CUSTOMER_ADULT_MALE = 2;

	public const int CUSTOMER_ADULT_FEMALE = 3;

	public const int CUSTOMER_ELDERLY_MALE = 4;

	public const int CUSTOMER_ELDERLY_FEMALE = 5;

	public static readonly string[] TARGET_CUSTOMER_NAMES;

	public const int STATE_UNCHALLENGED = 0;

	public const int STATE_CHALLENGING = 1;

	public const int STATE_COMPLETED = 2;

	public int day_;

	public int type_;

	public int target_;

	private int valueMin_;

	private int valueMax_;

	public int rewardType_;

	private int rewardMin_;

	private int rewardMax_;

	public int state_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public int GetValue()
	{
		return 0;
	}

	public int GetReward()
	{
		return 0;
	}

	private int TownLevelEasing(int min, int max)
	{
		return 0;
	}

	public override void SerializeShare(OutputStream stream)
	{
	}

	public override void DeserializeShare(InputStream stream)
	{
	}
}
