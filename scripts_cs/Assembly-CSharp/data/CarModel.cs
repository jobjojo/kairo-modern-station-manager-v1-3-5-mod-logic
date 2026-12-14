using ext.util;
using java.io;

namespace data;

public class CarModel : BaseData
{
	public const int TYPE_LOCAL = 0;

	public const int TYPE_REGULAR = 1;

	public const int TYPE_METRO = 2;

	public const int TYPE_SEMI_EXPRESS = 3;

	public const int TYPE_TOURIST = 4;

	public const int TYPE_EXPRESS = 5;

	public const int TYPE_LIMITED_EXPRESS = 6;

	public const int TYPE_SUPER_EXPRESS = 7;

	public const int TYPE_END = 8;

	public static readonly string[] TYPE_NAMES;

	public const int FLAG_DUMMY = 1;

	public const int FLAG_INIT_FIND = 2;

	public const int FLAG_PULL = 4;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int AFFINITY_GOOD = 0;

	public const int AFFINITY_GROUND_BAD = 1;

	public const int AFFINITY_UNDER_BAD = 2;

	public static int IdDummy;

	public string name_;

	public int type_;

	public int seb_;

	public int imgBody_;

	public int imgLight_;

	public int intervalFrame_;

	private int speedMin_;

	private int speedMax_;

	private int capacityMin_;

	private int capacityMax_;

	public int levelMin_;

	public int levelMax_;

	private int farePointMin_;

	private int farePointMax_;

	private int[][] customerAffinity_;

	private long price_;

	public int firstStock_;

	public int overwriteImg_;

	public int[][][] doorOffsets_;

	public int iconU_;

	public int iconV_;

	private int stock_;

	public int state_;

	public int level_;

	public int speedRate_;

	public int capacityRate_;

	public int[][] customerAffinityMinus1_;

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

	public int GetPrice()
	{
		return 0;
	}

	public int GetStock()
	{
		return 0;
	}

	public void AddStock(int num)
	{
	}

	public void SubStock(int num)
	{
	}

	public int GetCapacity(bool hasDoor, int groundUnderAffinity)
	{
		return 0;
	}

	public int GetSpeed(int groundUnderAffinity)
	{
		return 0;
	}

	public int GetFarePoint()
	{
		return 0;
	}

	public int[][] GetCustomerAffinity(int groundUnderAffinity)
	{
		return null;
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
