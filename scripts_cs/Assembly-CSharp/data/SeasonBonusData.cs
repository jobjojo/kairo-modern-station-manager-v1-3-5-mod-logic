using ext.util;

namespace data;

public class SeasonBonusData : BaseData
{
	public const int TYPE_COLLECT_RENT_UP = 0;

	public const int TYPE_COLLECT_POINT_UP = 1;

	public const int TYPE_COLLECT_POPULATION_UP = 2;

	public const int TYPE_COLLECT_CHARGE_UP = 3;

	public int season_;

	public int type_;

	public int value_;

	public int effectLimit_;

	public override void Load(StringArrayStream sa)
	{
	}
}
