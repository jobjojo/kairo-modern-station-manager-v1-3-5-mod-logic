using ext.util;

namespace data;

public class PopEventData : BaseData
{
	public const int FLAG_BACKGROUND_LEVEL_UP = 1;

	public const int FLAG_ENTRANCE_LEVEL_UP = 2;

	public int level_;

	public int[] population_;

	public override void Load(StringArrayStream sa)
	{
	}
}
