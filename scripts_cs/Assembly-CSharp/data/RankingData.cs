using ext.util;

namespace data;

public class RankingData : BaseData
{
	public const int BONUS_TYPE_MONEY = 0;

	public const int BONUS_TYPE_ITEM = 1;

	public const int BONUS_TYPE_COIN = 2;

	public const int BONUS_TYPE_POINT = 3;

	public string name_;

	private int rankPoint_;

	public int prize_;

	public int[] items_;

	public int coin_;

	public int point_;

	public override void Load(StringArrayStream sa)
	{
	}

	public int GetRankPoint(int rate)
	{
		return 0;
	}
}
