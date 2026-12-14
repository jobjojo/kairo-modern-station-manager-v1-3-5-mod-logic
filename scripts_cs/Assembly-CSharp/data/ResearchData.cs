using ext.util;
using java.io;

namespace data;

public class ResearchData : BaseData
{
	public const int TYPE_CAR = 0;

	public const int TYPE_BUILDING = 1;

	public const int TYPE_TOWN = 2;

	public const int TYPE_END = 3;

	public static readonly string[] TYPE_NAMES;

	public const int BONUS_VALUE_PROPERTY = 0;

	public const int BONUS_VALUE_POPULER = 1;

	public const int BONUS_VALUE_CHARA = 2;

	public const int BONUS_VALUE_ROUTE_POINT = 3;

	public const int BONUS_VALUE_SPECIALITY = 4;

	public const int BONUS_VALUE_TOWN_EXP = 5;

	public const int BONUS_VALUE_POPULATION = 6;

	public const int BONUS_VALUE_RESERVED = 7;

	public const int FLAG_NO_ENTRY = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_RUNNING = 2;

	public const int STATE_DONE = 3;

	public string name_;

	public int type_;

	public int dataId_;

	public int num_;

	public string text_;

	public int charaImg_;

	public int chara_;

	public int currency_;

	public int cost_;

	public int periodHour_;

	public int[][] termScript_;

	public string unlockId_;

	public int unlockCost_;

	public int delaydMail_;

	public int bigSuccessMail_;

	public int successMail_;

	public int bigSuccessRatio_;

	public int delayRatio_;

	public int delayPeriodHour_;

	public int[] bonusValues_;

	public byte reinforcesEntrance_;

	public string[] results_;

	public int state_;

	public int number_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetNumAdditionalCoin()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
