using ext.util;

namespace data;

public class MapGroup : BaseData
{
	public const int TYPE_ENTRANCE = 0;

	public const int TYPE_BACKGROUND = 1;

	public const int FRONT = 0;

	public const int BACK = 1;

	public int type_;

	public int anchor_;

	public int[] maps_;

	public override void Load(StringArrayStream sa)
	{
	}
}
